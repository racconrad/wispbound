using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.GlobalNPCs.VanillaBosses;
using Wispbound.Content.Buffs;
using Wispbound.Content.Items.Moon;
using Wispbound.Content.NPCs.Sky;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Moon;

// Bosses are the only source of lunar tribute. Under a lunar challenge they come out stronger and pay more.
public class LunarBountyNPC : GlobalNPC
{
	private const int RingEvery = 240, RingDarts = 8;

	private bool lunar;
	private int ringTimer;

	public override bool InstancePerEntity => true;

	// Bosses made of several NPCs share one key, so they are challenged and paid once.
	private static int Group(NPC npc) {
		if (npc.type is NPCID.EaterofWorldsHead or NPCID.EaterofWorldsBody or NPCID.EaterofWorldsTail) return NPCID.EaterofWorldsHead;
		if (npc.type == NPCID.Spazmatism) return NPCID.Retinazer;
		if (npc.type == ModContent.NPCType<Sirin>()) return ModContent.NPCType<Alkonost>();
		return npc.boss || npc.type == NPCID.Retinazer ? npc.type : 0;
	}

	private static bool AnyOther(int group, NPC npc) {
		foreach (NPC other in Main.ActiveNPCs)
			if (other.whoAmI != npc.whoAmI && Group(other) == group) return true;
		return false;
	}

	private static bool Challenged() {
		foreach (Player player in Main.ActivePlayers)
			if (player.HasBuff<LunarChallengeBuff>()) return true;
		return false;
	}

	// True on the client once the challenge has been taken up, so the buff can go.
	internal static bool LunarBossActive() {
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.GetGlobalNPC<LunarBountyNPC>().lunar) return true;
		return false;
	}

	public override void OnSpawn(NPC npc, IEntitySource source) {
		int group = Group(npc);
		if (group == 0) return;
		string key = NPCID.Search.GetName(group);
		if (!AnyOther(group, npc)) {
			if (Challenged()) LunarBountySystem.Lunar.Add(key);
			else LunarBountySystem.Lunar.Remove(key);
		}
		if (!LunarBountySystem.Lunar.Contains(key)) return;
		Empower(npc);
		npc.life = npc.lifeMax;
		npc.netUpdate = true;
	}

	private void Empower(NPC npc) {
		lunar = true;
		npc.lifeMax *= 2;
		npc.damage = (int)(npc.damage * 1.3f);
		npc.defense += 8;
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => bitWriter.WriteBit(lunar);

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) {
		if (!bitReader.ReadBit() || lunar) return;
		bool full = npc.life >= npc.lifeMax;
		Empower(npc);
		if (full) npc.life = npc.lifeMax;
	}

	public override void PostAI(NPC npc) {
		if (!lunar) return;
		Lighting.AddLight(npc.Center, 0.35f, 0.45f, 0.75f);
		if (!npc.boss || Main.netMode == NetmodeID.MultiplayerClient || ++ringTimer % RingEvery != 0) return;
		for (int i = 0; i < RingDarts; i++) {
			Vector2 dir = (i * MathHelper.TwoPi / RingDarts).ToRotationVector2();
			BossPatternNPC.Dart(npc, BossStyles.Curse, npc.Center + dir * 40f, dir * 5f, 45, Main.hardMode ? 55 : 22);
		}
	}

	public override void DrawEffects(NPC npc, ref Color drawColor) {
		if (lunar) drawColor = Color.Lerp(drawColor, new Color(150, 180, 255), 0.45f);
	}

	public override void OnKill(NPC npc) {
		int group = Group(npc);
		if (group == 0 || AnyOther(group, npc)) return;
		string key = NPCID.Search.GetName(group);
		int tributes;
		bool challenged = LunarBountySystem.Lunar.Remove(key);
		// The Wall itself counts: hardmode is switched on a moment after it dies.
		if (!Main.hardMode && npc.type != NPCID.WallofFlesh) return;
		if (challenged) tributes = LunarReward.Lunar;
		else {
			LunarBountySystem.Kills.TryGetValue(key, out int kills);
			tributes = LunarReward.Normal(kills);
			LunarBountySystem.Kills[key] = kills + 1;
		}
		if (MoonPurchases.LanternAround()) tributes += tributes / 4;
		Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, ModContent.ItemType<LunarTribute>(), tributes);
	}
}
