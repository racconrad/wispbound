using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Geode;

// The thrown rock, or with ai0 set one of its shards; ai1 is the enemy it broke on, plus one.
public class PrismPebble : ModProjectile, IMarkSource
{
	private const int ShardTicks = 30;
	private static readonly Color[] Facets = [new(249, 101, 189), new(48, 253, 255), new(164, 109, 224)];

	public Mark Mark => Mark.Shard;
	private bool IsShard => Projectile.ai[0] != 0f;
	private Color Facet => Facets[Projectile.identity % Facets.Length];

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.friendly = true;
		Projectile.timeLeft = 100;
	}

	public override bool? CanHitNPC(NPC target) => IsShard && target.whoAmI == (int)Projectile.ai[1] - 1 ? false : null;

	public override void AI() {
		if (IsShard) {
			Projectile.scale = 0.75f;
			if (Projectile.timeLeft > ShardTicks) Projectile.timeLeft = ShardTicks;
		}
		Projectile.velocity.Y += IsShard ? 0.2f : 0.14f;
		Projectile.rotation += Projectile.velocity.X * (IsShard ? 0.05f : 0.03f);
		if (!Main.dedServ && Projectile.timeLeft % 3 == 0)
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center, -Projectile.velocity * 0.1f, Facet, 16, 0f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (IsShard || Projectile.owner != Main.myPlayer) return;
		Vector2 ahead = Projectile.velocity.SafeNormalize(Vector2.UnitX) * 8f;
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(Projectile.GetSource_OnHit(target), target.Center, ahead.RotatedBy(i * 0.55f),
				Type, (int)(Projectile.damage * 0.35f), 1f, Projectile.owner, 1f, target.whoAmI + 1);
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ) return;
		if (!IsShard) SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
		FlakeParticle.Spray(Flake.Grain, Projectile.Center, Facet, IsShard ? 3 : 8, 2.5f, 0.15f);
	}

	// The rock is as big as its item; shards stay small.
	public override void ModifyDamageHitbox(ref Rectangle hitbox) {
		if (!IsShard) hitbox.Inflate(7, 7);
	}

	public override Color? GetAlpha(Color lightColor) => IsShard ? Facet : null;

	public override bool PreDraw(ref Color lightColor) {
		if (IsShard) return true;
		Texture2D rock = ModContent.Request<Texture2D>("Wispbound/Content/Items/Weapons/Geode/PrismRock").Value;
		Main.EntitySpriteDraw(rock, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation,
			rock.Size() / 2f, 1f, SpriteEffects.None);
		return false;
	}
}
