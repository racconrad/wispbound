using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.Hallow;

namespace Wispbound.Content.NPCs.Hallow;

public class ZharPtitsa : ModNPC
{
	private const int MoltCooldown = 230;
	private const int WindupDuration = 36;
	private int moltTimer;
	private int windup;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.Vulture];

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.Vulture);
		AIType = AnimationType = NPCID.Vulture;
		NPC.lifeMax = 260;
		NPC.damage = 50;
		NPC.defense = 16;
		NPC.knockBackResist = 0.4f;
		NPC.value = Item.buyPrice(silver: 8);
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write(moltTimer);
		writer.Write(windup);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		moltTimer = reader.ReadInt32();
		windup = reader.ReadInt32();
	}

	public override void PostAI() {
		Lighting.AddLight(NPC.Center, 0.7f, 0.45f, 0.25f);
		if (!NPC.HasValidTarget)
			return;

		Player target = Main.player[NPC.target];
		if (NPC.ai[0] == 0f && NPC.WithinRange(target.Center, 420f)) {
			NPC.ai[0] = 1f;
			if (Main.netMode != NetmodeID.MultiplayerClient)
				NPC.netUpdate = true;
		}
		if (NPC.ai[0] == 0f)
			return;

		if (windup > 0) {
			windup--;
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Vector2 at = Main.rand.NextVector2FromRectangle(NPC.Hitbox);
				VfxArt.SpawnDust(at, (NPC.Center - at) * 0.1f, DustID.TintableDustLighted, FallenFeather.Gold, 1f);
			}
			if (windup == 0) {
				if (!Main.dedServ)
					SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.35f }, NPC.Center);
				if (Main.netMode != NetmodeID.MultiplayerClient)
					ShedRecallPlumes(target);
			}
			return;
		}

		if (Main.netMode == NetmodeID.MultiplayerClient || ++moltTimer < MoltCooldown)
			return;
		if (!NPC.WithinRange(target.Center, 520f))
			return;

		moltTimer = 0;
		windup = WindupDuration;
		NPC.netUpdate = true;
	}

	private void ShedRecallPlumes(Player target) {
		Vector2 away = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
		for (int i = 0; i < 4; i++) {
			float angle = (i - 1.5f) * 0.48f;
			Vector2 vel = away.RotatedBy(angle) * 10.5f;
			Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
				ModContent.ProjectileType<MoltedPlume>(), 24, 1f, Main.myPlayer, NPC.whoAmI, i * 6);
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) {
		if (!Main.hardMode || spawnInfo.PlayerSafe || spawnInfo.Water || spawnInfo.Invasion)
			return 0f;
		return spawnInfo.Player.ZoneHallow ? 0.1f : 0f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheHallow,
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundHallow,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.ZharPtitsa"),
		});
	}
}
