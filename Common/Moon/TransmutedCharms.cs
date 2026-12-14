using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Buffs;
using Wispbound.Content.Projectiles.Transmuted;

namespace Wispbound.Common.Moon;

// What the transmuted accessories do beyond their stats.
public class TransmutedCharms : ModPlayer
{
	private const float Running = 4f, Aura = 220f;

	internal bool Gale, Glimmer, Frost, Band;
	private int gust, spark, mend;

	public override void ResetEffects() => Gale = Glimmer = Frost = Band = false;

	public override void PostUpdate() {
		if (mend > 0) mend--;
		if (Frost && Main.rand.NextBool(4))
			FlakeParticle.Spawn(Flake.Snow, Player.Center + Main.rand.NextVector2CircularEdge(Aura * 0.5f, Aura * 0.3f),
				new Vector2(0f, 0.6f), new Color(190, 240, 255), 34, 0f);
		if (Glimmer && !Main.dayTime && Main.rand.NextBool(12))
			new TwinkleParticle(Player.Center + Main.rand.NextVector2CircularEdge(40f, 40f), new Color(200, 225, 255), 7f, 30).Emit();
		if (Player.whoAmI != Main.myPlayer) return;
		bool running = Math.Abs(Player.velocity.X) > Running;
		if (Gale && running && ++gust >= 20) Trail(ref gust, 0f, 30);
		if (Glimmer && running && ++spark >= 14) Trail(ref spark, 1f, 35);
		if (!Frost || Main.GameUpdateCount % 30 != 0) return;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && npc.Distance(Player.Center) < Aura) {
				if (!npc.HasBuff(ModContent.BuffType<MoonChill>()))
					FlakeParticle.Spray(Flake.Snow, npc.Center, new Color(210, 245, 255), 8, 3f, 0.05f);
				npc.AddBuff(ModContent.BuffType<MoonChill>(), 60);
			}
	}

	private void Trail(ref int timer, float style, int damage) {
		timer = 0;
		Projectile.NewProjectile(Player.GetSource_Accessory(null), Player.Center, Vector2.Zero,
			ModContent.ProjectileType<CharmProj>(), (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(damage), 2f, Player.whoAmI, style);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (!Band || Main.dayTime || mend > 0 || target.life > 0 || target.SpawnedFromStatue || target.lifeMax <= 5) return;
		mend = 60;
		Player.Heal(5);
		for (int i = 0; i < 5; i++)
			new HomingMoteParticle(target.Center, Player.whoAmI, new Color(225, 30, 55), 30 + i * 5).Emit();
	}
}
