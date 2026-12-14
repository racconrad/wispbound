using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Desert;

public class SheafWight : ModNPC
{
	private const float NoonMaxSpeed = 4.8f;

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.DesertGhoul];
	}

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.DesertGhoul);
		AIType = NPCID.DesertGhoul;
		AnimationType = NPCID.DesertGhoul;
		NPC.width = 24;
		NPC.height = 44;
		NPC.lifeMax = 95;
		NPC.damage = 24;
		NPC.defense = 8;
		NPC.knockBackResist = 0.45f;
		NPC.value = 250f;
		NPC.HitSound = SoundID.NPCHit11;
		NPC.DeathSound = SoundID.NPCDeath6;
	}

	public override void PostAI() {
		if (!DesertSun.IsNoonWindow())
			return;

		// Noon frenzy: faster pursuit speed while Fighter AI keeps normal jumping and door behavior.
		if (Math.Abs(NPC.velocity.X) > 0.5f && Math.Abs(NPC.velocity.X) < NoonMaxSpeed)
			NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X * 1.045f, -NoonMaxSpeed, NoonMaxSpeed);

		if (Main.dedServ)
			return;

		Lighting.AddLight(NPC.Center, 0.42f, 0.32f, 0.10f);
		if (Main.rand.NextBool(8)) {
			Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Sand, -NPC.velocity.X * 0.2f, -0.8f, 110, default, 0.9f);
			dust.noGravity = true;
		}
	}

	public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers) {
		if (DesertSun.IsNoonWindow())
			modifiers.SourceDamage *= 1.25f;
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		if (DesertSun.IsNoonWindow())
			modifiers.SourceDamage *= 1.25f;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) {
		if (spawnInfo.PlayerSafe || spawnInfo.Water || spawnInfo.Invasion)
			return 0f;
		if (spawnInfo.Player.ZoneSkyHeight || spawnInfo.Player.ZoneUnderworldHeight)
			return 0f;
		return spawnInfo.Player.ZoneDesert || spawnInfo.Player.ZoneUndergroundDesert ? 0.12f : 0f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange([
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Desert,
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundDesert,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.SheafWight"),
		]);
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
	}

	public override void HitEffect(NPC.HitInfo hit) {
		if (Main.dedServ)
			return;
		int count = NPC.life <= 0 ? 18 : 5;
		for (int i = 0; i < count; i++)
			Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Hay, hit.HitDirection * 2f, -1f);
	}
}
