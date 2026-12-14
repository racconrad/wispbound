using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Snow;

namespace Wispbound.Content.NPCs.Snow;

public class FrostWight : ModNPC
{
	private const int BreathCooldown = 180;
	private int breathTimer;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.ZombieEskimo];

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.ZombieEskimo);
		AIType = AnimationType = NPCID.ZombieEskimo;
		NPC.lifeMax = 70;
		NPC.defense = 6;
		NPC.damage = 18;
		NPC.value = Item.buyPrice(silver: 1, copper: 50);
		NPC.knockBackResist = 0.45f;
		NPC.coldDamage = true;
	}

	public override void PostAI() {
		if (NPC.GetGlobalNPC<FrostStacks>().Frozen)
			return;

		if (!Main.dayTime) {
			Vector2 extra = new(NPC.velocity.X * 0.35f, 0f);
			NPC.position += Collision.TileCollision(NPC.position, extra, NPC.width, NPC.height);
		}

		if (Main.netMode == NetmodeID.MultiplayerClient || ++breathTimer < BreathCooldown || !NPC.HasValidTarget)
			return;

		Player player = Main.player[NPC.target];
		if (!NPC.WithinRange(player.Center, 176f) || !Collision.CanHitLine(NPC.position, NPC.width, NPC.height,
			player.position, player.width, player.height))
			return;

		breathTimer = 0;
		Vector2 mouth = NPC.Center + new Vector2(NPC.direction * 8f, -10f);
		Vector2 aim = (player.Center - mouth).SafeNormalize(Vector2.UnitX) * 5f;
		for (int i = -1; i <= 1; i++) {
			Projectile.NewProjectile(NPC.GetSource_FromAI(), mouth, aim.RotatedBy(i * 0.22f),
				ModContent.ProjectileType<FrostBreath>(), 7, 0f, Main.myPlayer);
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) {
		Player player = spawnInfo.Player;
		if (spawnInfo.PlayerSafe || spawnInfo.Water || spawnInfo.Invasion || !player.ZoneSnow)
			return 0f;

		// Surface only at night: the zombie AI walks away from the player under daylight.
		bool surface = player.ZoneOverworldHeight && !Main.dayTime;
		return surface || player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight ? 0.1f : 0f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundSnow,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.FrostWight"),
		});
	}
}
