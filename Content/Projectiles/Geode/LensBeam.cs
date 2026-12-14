using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Weapons.Geode;

namespace Wispbound.Content.Projectiles.Geode;

public class LensBeam : ModProjectile, IMarkSource
{
	internal const int HitInterval = 24;
	private const float Range = 344f;
	private readonly float[] samples = new float[3];
	private ref float ManaTimer => ref Projectile.ai[0];
	private ref float Length => ref Projectile.ai[1];
	private ref float Target => ref Projectile.ai[2];
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 120;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = HitInterval;
	}

	public override bool ShouldUpdatePosition() => false;
	public override bool? CanCutTiles() => false;
	public override bool? CanDamage() => Target > 0f ? null : false;
	public override bool? CanHitNPC(NPC target) => target.whoAmI + 1 == Target ? null : false;
	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

	public override void AI() {
		Player player = Main.player[Projectile.owner];
		if (!player.active || player.dead) {
			Projectile.Kill();
			return;
		}

		if (Main.myPlayer == Projectile.owner && !UpdateAim(player)) {
			Projectile.Kill();
			return;
		}

		Projectile.timeLeft = 2;
		Vector2 muzzle = player.MountedCenter + Projectile.velocity * 18f;
		Projectile.Center = Collision.CanHitLine(player.MountedCenter, 1, 1, muzzle, 1, 1) ? muzzle : player.MountedCenter;
		player.heldProj = Projectile.whoAmI;
		player.ChangeDir(Projectile.velocity.X < 0f ? -1 : 1);
		player.itemRotation = (Projectile.velocity * player.direction).ToRotation();
		player.SetDummyItemTime(2);
		if (Main.myPlayer == Projectile.owner)
			TraceTarget();
	}

	private bool UpdateAim(Player player) {
		Item lens = player.HeldItem;
		if (!player.channel || player.noItems || player.CCed || lens.type != ModContent.ItemType<PolishingLens>())
			return false;

		if (++ManaTimer >= HitInterval) {
			if (!player.CheckMana(lens, -1, true))
				return false;
			ManaTimer = 0f;
		}

		Vector2 direction = (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);
		if (Vector2.DistanceSquared(direction, Projectile.velocity) > 0.00012f) {
			Projectile.velocity = direction;
			Projectile.netUpdate = true;
		}
		return true;
	}

	private void TraceTarget() {
		float length = LensOptics.Trace(Projectile.Center, Projectile.velocity, Range, samples);
		float target = 0f;
		Vector2 end = Projectile.Center + Projectile.velocity * length;
		foreach (NPC npc in Main.ActiveNPCs) {
			float entry = 0f;
			if (!npc.CanBeChasedBy(Projectile) || !LensOptics.Intersects(Projectile.Center, end, npc.Hitbox, ref entry) || entry > length)
				continue;
			length = entry;
			target = npc.whoAmI + 1;
		}
		if (target != Target || System.Math.Abs(length - Length) > 2f) {
			Length = length;
			Target = target;
			Projectile.netUpdate = true;
		}
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Main.myPlayer != Projectile.owner)
			return;

		Vector2 split = Projectile.Center + Projectile.velocity * Length;
		for (int i = -1; i <= 1; i++) {
			Vector2 direction = Projectile.velocity.RotatedBy(LensSpectrum.AngleStep * i);
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), split, direction, ModContent.ProjectileType<LensSpectrum>(),
				System.Math.Max(1, Projectile.damage / 2), 0.8f, Projectile.owner, target.whoAmI);
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		LensOptics.DrawBeam(Type, Projectile.Center, Projectile.velocity, Length, Color.White * 0.85f);
		if (Target <= 0f)
			return false;

		int spectrumType = ModContent.ProjectileType<LensSpectrum>();
		Main.instance.LoadProjectile(spectrumType);
		Vector2 split = Projectile.Center + Projectile.velocity * Length;
		for (int i = -1; i <= 1; i++) {
			Vector2 direction = Projectile.velocity.RotatedBy(LensSpectrum.AngleStep * i);
			float length = LensOptics.Trace(split, direction, LensSpectrum.Range, samples);
			LensOptics.DrawBeam(spectrumType, split, direction, length, LensSpectrum.Colors[i + 1] * 0.77f);
		}
		return false;
	}
}
