using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Mushroom;

namespace Wispbound.Content.NPCs.Mushroom;

public class RingStrider : ModNPC
{
	private const int RingCooldown = 270;
	private const int WindupTicks = 36;
	private int ringTimer;
	private int windup;
	private Vector2 castPos;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.AnomuraFungus];

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.AnomuraFungus);
		AIType = AnimationType = NPCID.AnomuraFungus;
		NPC.lifeMax = 115;
		NPC.damage = 30;
		NPC.defense = 12;
		NPC.knockBackResist = 0.45f;
		NPC.value = Item.buyPrice(silver: 2);
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write(ringTimer);
		writer.Write(windup);
		writer.WriteVector2(castPos);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		ringTimer = reader.ReadInt32();
		windup = reader.ReadInt32();
		castPos = reader.ReadVector2();
	}

	public override void PostAI() {
		Lighting.AddLight(NPC.Center, 0.15f, 0.35f, 0.65f);
		if (windup > 0) {
			windup--;
			NPC.velocity.X *= 0.85f;
			if (Main.netMode != NetmodeID.Server && windup % 3 == 0) {
				Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.MushroomTorch);
				d.noGravity = true;
				d.velocity = new Vector2(0f, -1.8f);
			}
			if (windup == 0) {
				if (!Main.dedServ)
					SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.2f }, castPos);
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Projectile.NewProjectile(NPC.GetSource_FromAI(), castPos, Vector2.Zero,
						ModContent.ProjectileType<HostileFairyRing>(), 13, 0f, Main.myPlayer);
				}
			}
			return;
		}

		if (Main.netMode == NetmodeID.MultiplayerClient || ++ringTimer < RingCooldown || !NPC.HasValidTarget)
			return;
		Player target = Main.player[NPC.target];
		if (!NPC.WithinRange(target.Center, 360f))
			return;

		ringTimer = 0;
		windup = WindupTicks;
		castPos = target.Center;
		NPC.netUpdate = true;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) {
		if (spawnInfo.PlayerSafe || spawnInfo.Water || spawnInfo.Invasion)
			return 0f;
		return spawnInfo.Player.ZoneGlowshroom ? 0.11f : 0f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundMushroom,
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.SurfaceMushroom,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.RingStrider"),
		});
	}
}
