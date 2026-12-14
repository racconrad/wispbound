using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Fae.Unseelie;

namespace Wispbound.Content.NPCs.Fae.Unseelie;

public class BloodFae : UnseelieFaeBase
{
	protected override Color GlowColor => new(235, 55, 75);
	protected override int AccessoryDropType => ModContent.ItemType<SanguineLocket>();
	// Melee: three fast lunges in a row.
	protected override float ChargeSpeed => 10f;
	protected override int Lunges => 3;

	public override void SetDefaults() {
		base.SetDefaults();
		NPC.lifeMax = 70;
		NPC.damage = 26;
		NPC.defense = 6;
		NPC.knockBackResist = 0.5f;
		NPC.value = Item.buyPrice(silver: 1, copper: 80);
	}

	public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers) =>
		modifiers.SourceDamage.Flat += 3f;

	public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) {
		if (Main.netMode == NetmodeID.Server)
			return;
		for (int i = 0; i < 8; i++) {
			Vector2 pos = Vector2.Lerp(target.Center, NPC.Center, i / 8f);
			Dust d = Dust.NewDustPerfect(pos, DustID.Blood, (NPC.Center - target.Center).SafeNormalize(Vector2.Zero) * 2.5f, 40, default, 1.1f);
			d.noGravity = true;
		}
	}

	// Server-authoritative drain heal avoids desync without adding custom network packets.
	protected override void PostUnseelieAI(Player target) {
		if (NPC.ai[3] > 0f)
			NPC.ai[3]--;
		if (Main.netMode == NetmodeID.MultiplayerClient || NPC.ai[3] > 0f || NPC.life >= NPC.lifeMax)
			return;
		foreach (Player p in Main.ActivePlayers) {
			if (p.dead || !NPC.Hitbox.Intersects(p.Hitbox))
				continue;
			int heal = Math.Min(3, NPC.lifeMax - NPC.life);
			if (heal > 0) {
				NPC.life += heal;
				NPC.HealEffect(heal);
				NPC.ai[3] = 40f;
				NPC.netUpdate = true;
			}
			break;
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) {
		Player p = spawnInfo.Player;
		if (spawnInfo.PlayerSafe || spawnInfo.Water || spawnInfo.Invasion || !p.ZoneCrimson)
			return 0f;
		bool nightOrUnder = !Main.dayTime || p.ZoneDirtLayerHeight || p.ZoneRockLayerHeight;
		return nightOrUnder ? 0.07f : 0f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheCrimson,
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundCrimson,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.BloodFae"),
		});
	}

	// heavy red drops that fall off her wings
	protected override void ElementMote(Vector2 at) {
		Dust drop = Dust.NewDustPerfect(at, DustID.Blood, new Vector2(0f, 1f), 0, default, 1.1f);
		drop.noGravity = false;
	}
}
