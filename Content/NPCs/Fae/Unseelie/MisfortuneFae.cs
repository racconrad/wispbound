using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Fae;
using Wispbound.Content.Items.Fae.Unseelie;

namespace Wispbound.Content.NPCs.Fae.Unseelie;

public class MisfortuneFae : UnseelieFaeBase
{
	protected override Color GlowColor => new(165, 110, 215);
	protected override int AccessoryDropType => ModContent.ItemType<HexedThimble>();
	// Ranged: keeps its distance and throws a fan of hexes.
	protected override float HoverDistance => 260f;
	protected override bool Charges => false;

	protected override void Strike(Player target) {
		SoundEngine.PlaySound(SoundID.Item28 with { Pitch = -0.3f }, NPC.Center);
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(target.Center).RotatedBy(i * 0.28f) * 6.5f,
				ModContent.ProjectileType<MisfortuneHex>(), 14, 0f, Main.myPlayer);
	}

	public override void SetDefaults() {
		base.SetDefaults();
		NPC.lifeMax = 65;
		NPC.damage = 24;
		NPC.defense = 6;
		NPC.knockBackResist = 0.5f;
		NPC.value = Item.buyPrice(silver: 1, copper: 80);
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) =>
		target.AddBuff(ModContent.BuffType<MisfortuneDebuff>(), 360);

	public override float SpawnChance(NPCSpawnInfo spawnInfo) {
		Player p = spawnInfo.Player;
		if (spawnInfo.PlayerSafe || spawnInfo.Water || spawnInfo.Invasion || !p.ZoneCorrupt)
			return 0f;
		bool nightOrUnder = !Main.dayTime || p.ZoneDirtLayerHeight || p.ZoneRockLayerHeight;
		return nightOrUnder ? 0.07f : 0f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheCorruption,
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundCorruption,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.MisfortuneFae"),
		});
	}

	// little violet hex rings that spin off and fade
	protected override void ElementMote(Vector2 at) =>
		new Common.Vfx.Kit.RingParticle(at, GlowColor, 2f, 10f, 22).Emit();
}
