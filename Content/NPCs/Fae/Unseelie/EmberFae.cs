using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using Wispbound.Content.Items.Fae.Unseelie;

namespace Wispbound.Content.NPCs.Fae.Unseelie;

public class EmberFae : UnseelieFaeBase
{
	protected override Color GlowColor => new(255, 130, 45);
	protected override int AccessoryDropType => ModContent.ItemType<CinderRibbon>();
	protected override float HoverSpeed => 4.2f;
	// Ranged: hovers back and lobs embers that leave flames where they land.
	protected override float HoverDistance => 220f;
	protected override bool Charges => false;

	protected override void Strike(Player target) {
		SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.2f }, NPC.Center);
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, EmberFaeBomb.Lob(NPC.Center, target.Center + new Vector2(i * 80f, 0f)),
				ModContent.ProjectileType<EmberFaeBomb>(), 16, 0f, Main.myPlayer);
	}

	public override void SetDefaults() {
		base.SetDefaults();
		NPC.lifeMax = 90;
		NPC.damage = 34;
		NPC.defense = 10;
		NPC.knockBackResist = 0.45f;
		NPC.lavaImmune = true;
		NPC.buffImmune[BuffID.OnFire] = true;
		NPC.buffImmune[BuffID.OnFire3] = true;
		NPC.value = Item.buyPrice(silver: 3);
	}

	protected override void PostUnseelieAI(Player target) {
		if (Main.netMode == NetmodeID.MultiplayerClient)
			return;
		if ((int)NPC.ai[0] % 22 != 0 || NPC.velocity.LengthSquared() < 4f)
			return;
		Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, -NPC.velocity * 0.1f,
			ModContent.ProjectileType<EmberFaeTrail>(), 14, 0f, Main.myPlayer);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
		spawnInfo.Player.ZoneUnderworldHeight && !spawnInfo.PlayerSafe && !spawnInfo.Water
			? SpawnCondition.Underworld.Chance * 0.09f : 0f;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.EmberFae"),
		});
	}

	// rising embers that cool from orange to ash
	protected override void ElementMote(Vector2 at) =>
		new Common.Vfx.Kit.SparkParticle(at, new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -Main.rand.NextFloat(1f, 2.5f)), GlowColor, 0.6f, 30, 0.97f, -0.02f).Emit();
}
