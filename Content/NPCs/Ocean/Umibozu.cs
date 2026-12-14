using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Ocean;

namespace Wispbound.Content.NPCs.Ocean;

public class Umibozu : ModNPC
{
	private int swellTimer;
	private int cooldown = 100;
	private Vector2 surgeSpot;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.BlueJellyfish];

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.BlueJellyfish);
		AIType = NPCID.BlueJellyfish;
		AnimationType = NPCID.BlueJellyfish;
		NPC.width = 40;
		NPC.height = 38;
		NPC.lifeMax = 88;
		NPC.defense = 8;
		NPC.damage = 22;
		NPC.value = Item.buyPrice(silver: 2);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) => NPC.downedBoss1
		&& !spawnInfo.PlayerSafe && !spawnInfo.Invasion && spawnInfo.Player.ZoneBeach ? 0.12f : 0f;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
		entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean);
		entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.Umibozu"));
	}

	public override bool PreAI() {
		if (swellTimer > 0)
			return false;
		if (Main.netMode != NetmodeID.MultiplayerClient)
			TryStartSwell();
		return swellTimer == 0;
	}

	public override void PostAI() {
		if (swellTimer == 0)
			return;
		NPC.velocity *= 0.85f;
		if (!Main.dedServ && swellTimer % 6 == 1) {
			if (swellTimer == 1)
				SoundEngine.PlaySound(SoundID.Splash, NPC.Center);
			for (int i = 0; i < 4; i++) {
				Dust.NewDustPerfect(NPC.Center, DustID.Water, Main.rand.NextVector2Circular(2.5f, 2.5f));
				Dust.NewDustPerfect(surgeSpot, DustID.Water, Main.rand.NextVector2Circular(2.5f, 1.2f));
			}
		}
		if (++swellTimer <= 40)
			return;
		if (Main.netMode != NetmodeID.MultiplayerClient) {
			Projectile.NewProjectile(NPC.GetSource_FromAI(), surgeSpot, Vector2.Zero,
				ModContent.ProjectileType<UmibozuWhirlpool>(), 14, 1f, Main.myPlayer);
			cooldown = 210;
			NPC.netUpdate = true;
		}
		swellTimer = 0;
	}

	private void TryStartSwell() {
		if (cooldown > 0) {
			cooldown--;
			return;
		}
		NPC.TargetClosest();
		if (!NPC.HasValidTarget)
			return;
		Player p = Main.player[NPC.target];
		if (NPC.DistanceSQ(p.Center) > 360f * 360f)
			return;
		surgeSpot = p.Bottom + new Vector2(0f, 8f);
		swellTimer = 1;
		NPC.netUpdate = true;
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write((byte)swellTimer);
		writer.WriteVector2(surgeSpot);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		swellTimer = reader.ReadByte();
		surgeSpot = reader.ReadVector2();
	}
}
