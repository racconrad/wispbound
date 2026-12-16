using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Vfx.Bosses;
using Wispbound.Common.Vfx.Weapons;
using Wispbound.Content.Projectiles;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Common.Vfx;

public sealed partial class ProjectileVfx : GlobalProjectile
{
	private VfxTrail trail;
	private Color? palette;
	private VfxStyle? style;
	private ulong lastSample = ulong.MaxValue;
	private ulong lastImpact = ulong.MaxValue;
	private bool seen;

	public override bool InstancePerEntity => true;

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
		lateInstantiation && entity.ModProjectile?.Mod == Mod && entity.ModProjectile is not (ReactionBolt or FormStrike or IPaintedShot or global::Wispbound.Content.Projectiles.Caverns.KnockerRock);

	public override void PostAI(Projectile projectile) {
		ulong tick = Main.GameUpdateCount;
		if (lastSample == tick) return;
		lastSample = tick;
		if (BossProjectileVfx.Handles(projectile)) {
			if (VfxArt.Visible(projectile.Center, 160f)) trail.Record(projectile.Center);
			else trail.Reset();
			BossProjectileVfx.Tick(projectile);
			return;
		}
		if (Look(projectile) != null) {
			TickWeapon(projectile);
			return;
		}
		if (VfxProfile.ShouldSuppress(projectile)) {
			trail.Reset();
			return;
		}
		float radius = Radius(projectile);
		if (!VfxArt.Visible(projectile.Center, radius + 140f)) {
			trail.Reset();
			return;
		}
		trail.Record(projectile.Center);
		VfxStyle profile = Style(projectile);
		Color color = Tint(projectile);
		if (!seen) {
			seen = true;
			if (profile != VfxStyle.Neutral && radius >= 18f)
				VfxSystem.Play(projectile.Center, color, radius * 0.78f, VfxBeat.Spawn, profile);
		}
		if (projectile.Opacity > 0.1f)
			VfxProfile.EmitAmbient(profile, projectile, color, radius, tick);
	}

	public override bool PreDraw(Projectile projectile, ref Color lightColor) {
		if (BossProjectileVfx.Handles(projectile)) {
			BossProjectileVfx.Draw(projectile, trail);
			return true;
		}
		if (Look(projectile) != null) {
			DrawWeapon(projectile);
			if (!Ghosted(projectile)) DrawSmear(projectile);
			return true;
		}
		if (VfxProfile.ShouldSuppress(projectile)) return true;
		float radius = Radius(projectile);
		if (!VfxArt.Visible(projectile.Center, radius * 2f + 120f)) return true;
		VfxStyle profile = Style(projectile);
		Color color = Tint(projectile);
		float opacity = projectile.Opacity * (projectile.hostile ? 0.92f : 0.85f);
		if (ShouldRenderPixelTrail(projectile, profile, radius))
			QueuePixelTrail(projectile, profile, color, radius, opacity);
		VfxProfile.Draw(profile, Main.spriteBatch, projectile, trail, color, radius, opacity);
		DrawSmear(projectile);
		return true;
	}

	public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
		// Walkers and settled projectiles "collide" every tick under gravity; only real hits burst.
		if (Vector2.DistanceSquared(projectile.velocity, oldVelocity) > 4f)
			Impact(projectile, projectile.Center);
		return true;
	}

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) =>
		Impact(projectile, Contact(projectile.Center, target.Hitbox));

	public override void OnHitPlayer(Projectile projectile, Player target, Player.HurtInfo info) =>
		Impact(projectile, Contact(projectile.Center, target.Hitbox));

	public override void OnKill(Projectile projectile, int timeLeft) {
		if (BossProjectileVfx.Handles(projectile)) {
			if (!RecentlyImpacted()) BossProjectileVfx.End(projectile, projectile.Center);
			return;
		}
		// Weapon projectiles already show their impact on hit; minions despawning must stay quiet.
		if (Look(projectile) is { } bespoke) {
			if (!RecentlyImpacted() && !projectile.minion && !projectile.sentry && VfxArt.Visible(projectile.Center, 150f))
				WeaponVfx.Impact(bespoke, projectile.Center);
			return;
		}
		if (VfxProfile.ShouldSuppress(projectile) || RecentlyImpacted()) return;
		VfxStyle profile = Style(projectile);
		if (profile == VfxStyle.Neutral) return;
		VfxSystem.Play(projectile.Center, Tint(projectile), Radius(projectile) * 1.15f, VfxBeat.Death, profile);
	}

	internal void DrawThunderTrail(Projectile projectile) {
		if (Main.dedServ || !VfxArt.Visible(projectile.Center, 160f)) return;
		VfxTrails.RenderPixelated(projectile.Center, trail, new Color(160, 210, 240), new Color(80, 130, 180),
			1.8f, 0.38f, VfxTrails.TrailShape.Bolt);
	}

	private void Impact(Projectile projectile, Vector2 contact) {
		if (RecentlyImpacted() || !VfxArt.Visible(contact, 150f)) return;
		if (BossProjectileVfx.Handles(projectile)) {
			lastImpact = Main.GameUpdateCount;
			BossProjectileVfx.End(projectile, contact);
			return;
		}
		if (Look(projectile) is { } bespoke) {
			lastImpact = Main.GameUpdateCount;
			WeaponVfx.Impact(bespoke, contact);
			return;
		}
		if (VfxProfile.ShouldSuppress(projectile)) return;
		lastImpact = Main.GameUpdateCount;
		VfxSystem.Play(contact, Tint(projectile), Radius(projectile) * 1.3f, VfxBeat.Impact, Style(projectile));
	}

	private bool RecentlyImpacted() => lastImpact != ulong.MaxValue && Main.GameUpdateCount - lastImpact < 5;
	private Color Tint(Projectile projectile) => palette ??= VfxPalette.For(projectile.ModProjectile);
	private VfxStyle Style(Projectile projectile) => style ??= VfxProfile.Resolve(projectile);
	// Tightly scaled so small arrows/pellets stay crisp and never get buried under overlays.
	private static float Radius(Projectile projectile) =>
		Math.Clamp(Math.Max(projectile.width, projectile.height) * 0.62f, 11f, 44f);
	private static Vector2 Contact(Vector2 center, Rectangle box) =>
		Vector2.Clamp(center, new Vector2(box.Left, box.Top), new Vector2(box.Right, box.Bottom));
}
