using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using Wispbound.Content.Projectiles.Underworld;

namespace Wispbound.Content.NPCs.Underworld;

public class ZmeyHatchling : ModNPC
{
	private const int Windup = 36;
	private int breath;
	private float aimAngle;

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write((byte)breath);
		writer.Write(aimAngle);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		breath = reader.ReadByte();
		aimAngle = reader.ReadSingle();
	}

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 4;

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.Hellbat);
		AIType = NPCID.Hellbat;
		AnimationType = NPCID.Lavabat;
		NPC.width = 34;
		NPC.height = 26;
		NPC.lifeMax = 68;
		NPC.defense = 8;
		NPC.damage = 28;
		NPC.value = Item.buyPrice(silver: 2);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
		spawnInfo.Player.ZoneUnderworldHeight && !spawnInfo.PlayerSafe && !spawnInfo.Water ? SpawnCondition.Underworld.Chance * 0.1f : 0f;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
		entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld);
		entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.ZmeyHatchling"));
	}

	public override void PostAI() {
		if (breath < 150f) {
			if (breath < 149f) breath++;
			else if (Main.netMode != NetmodeID.MultiplayerClient && NPC.HasValidTarget) {
				Player player = Main.player[NPC.target];
				if (NPC.DistanceSQ(player.Center) < 205f * 205f && Collision.CanHitLine(NPC.Center, 1, 1, player.Center, 1, 1)) {
					aimAngle = NPC.DirectionTo(player.Center).ToRotation();
					breath++;
					NPC.netUpdate = true;
				}
			}
			return;
		}

		NPC.velocity *= 0.82f;
		Vector2 aim = aimAngle.ToRotationVector2();
		NPC.spriteDirection = aim.X < 0f ? -1 : 1;
		if (Main.netMode != NetmodeID.Server) {
			for (int i = -1; i <= 1; i++) {
				Vector2 mouth = Mouth(aim, i);
				Lighting.AddLight(mouth, 0.85f, 0.31f, 0.06f);
				if ((int)breath % 4 == 0) {
					Dust dust = Dust.NewDustPerfect(mouth, DustID.Torch, aim * 0.4f, Scale: 0.8f);
					dust.noGravity = true;
				}
			}
		}
		if (++breath < 150f + Windup) return;
		if (Main.netMode != NetmodeID.MultiplayerClient) {
			for (int i = -1; i <= 1; i++)
				Projectile.NewProjectile(NPC.GetSource_FromAI(), Mouth(aim, i), aim.RotatedBy(i * 0.23f) * 8f,
					ModContent.ProjectileType<HatchlingJet>(), 14, 0f, Main.myPlayer);
			NPC.netUpdate = true;
		}
		if (Main.netMode != NetmodeID.Server) SoundEngine.PlaySound(SoundID.Item34, NPC.Center);
		breath = 0;
	}

	private Vector2 Mouth(Vector2 aim, int head) => NPC.Center + new Vector2((aim.X < 0 ? -1 : 1) * (head == 0 ? 14 : 8), head * 6 - 7);
}
