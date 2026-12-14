using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Guardians;

public enum MoteShape { Leaf, Bubble, Ember }

// Neutral protectors of a place. ai[0] state; ai[1] timer; ai[2] attacks cast; ai[3] purify beam ticks.
public abstract partial class GuardianBase : ModNPC, IGuardianCaster
{
	protected const int Serene = 0, Screaming = 1, Fighting = 2, Small = 24;
	private Vector2 home;
	public Vector2 Home => home;
	private bool harmed, gifted;
	private int favour;

	public abstract GuardianElement Element { get; }
	protected abstract int EssenceType { get; }
	protected virtual int PetType => 0;
	protected abstract void Cast(int attack, Player target);
	protected abstract bool InHome(NPCSpawnInfo info);

	public int State => (int)NPC.ai[0];
	public bool IsFighting => State == Fighting;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 8;

	public override void Load() => Mod.AddBossHeadTexture(Texture + "_Core");

	// Mini-bosses: once she fights, her core marks the map, and the game gives any NPC with a head icon the boss health bar.
	public override void BossHeadSlot(ref int index) => index = IsFighting ? ModContent.GetModBossHeadSlot(Texture + "_Core") : -1;

	public override void SetDefaults() {
		NPC.width = NPC.height = Small;
		NPC.lifeMax = 580;
		NPC.defense = 8;
		NPC.damage = 0;
		NPC.knockBackResist = 0f;
		NPC.aiStyle = -1;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.lavaImmune = true;
		NPC.npcSlots = 3f;
		NPC.rarity = 3;
		NPC.value = Item.buyPrice(gold: 1);
		NPC.HitSound = SoundID.NPCHit5;
		NPC.DeathSound = SoundID.NPCDeath7;
	}

	// Spawn floating above the ground the game picked.
	public override int SpawnNPC(int tileX, int tileY) {
		int index = base.SpawnNPC(tileX, tileY);
		if (index < Main.maxNPCs) Main.npc[index].position.Y -= 96f;
		return index;
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

	public override float SpawnChance(NPCSpawnInfo info) {
		if (info.Invasion || info.PlayerInTown || NPC.AnyNPCs(Type) || !InHome(info)) return 0f;
		// Full and new moon draw them out.
		return Main.moonPhase is 0 or 4 ? 0.03f : 0.01f;
	}

	protected static bool Nearby(NPCSpawnInfo info, Func<Tile, bool> match) {
		for (int x = info.SpawnTileX - 45; x <= info.SpawnTileX + 45; x += 3)
			for (int y = info.SpawnTileY - 35; y <= info.SpawnTileY + 10; y++)
				if (WorldGen.InWorld(x, y, 2) && match(Main.tile[x, y])) return true;
		return false;
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.WriteVector2(home);
		writer.Write(harmed);
		writer.Write(gifted);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		home = reader.ReadVector2();
		harmed = reader.ReadBoolean();
		gifted = reader.ReadBoolean();
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
		bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement($"Mods.Wispbound.Bestiary.{Name}"));

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.Common(EssenceType));
		if (PetType > 0) npcLoot.Add(ItemDropRule.Common(PetType, 5));
	}

	public override void FindFrame(int frameHeight) {
		NPC.frameCounter++;
		// Frames 4-7 are her furious look.
		int frame = (int)(NPC.frameCounter / 6) % 4 + (IsFighting ? 4 : 0);
		NPC.frame.Y = frame * frameHeight;
	}
}
