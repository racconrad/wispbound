using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Lost;

// A whip drawn from its own strip: grip, three links, tip. The sprites hang point down.
public abstract class RelicWhip : ModProjectile
{
	protected abstract Color Cord { get; }
	protected virtual bool Shines => true;
	protected virtual int Segments => 18;
	protected virtual float Reach => 1f;

	public override void SetStaticDefaults() {
		ProjectileID.Sets.IsAWhip[Type] = true;
		Main.projFrames[Type] = 5;
	}

	public override void SetDefaults() {
		Projectile.DefaultToWhip();
		Projectile.WhipSettings.Segments = Segments;
		Projectile.WhipSettings.RangeMultiplier = Reach;
	}

	// The instant the whip is fully stretched.
	protected virtual void Crack(Vector2 tip) { }

	public override void PostAI() {
		Projectile.GetWhipSettings(Projectile, out float flight, out _, out _);
		if (Projectile.localAI[1] != 0f || Projectile.ai[0] < flight * 0.5f) return;
		Projectile.localAI[1] = 1f;
		if (Projectile.owner != Main.myPlayer) return;
		List<Vector2> points = Points();
		Crack(points[^1]);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
		Projectile.damage = (int)(Projectile.damage * 0.75f);
	}

	private List<Vector2> Points() {
		List<Vector2> points = new();
		Projectile.FillWhipControlPoints(Projectile, points);
		return points;
	}

	public override bool PreDraw(ref Color lightColor) {
		List<Vector2> points = Points();
		for (int i = 0; i < points.Count - 1; i++)
			MoonPixels.Line(Main.spriteBatch, points[i], points[i + 1], Cord);
		for (int i = 2; i < points.Count - 3; i += 2)
			Part(points, i, 1 + i / 2 % 3);
		Part(points, points.Count - 2, 4);
		Part(points, 0, 0);
		return false;
	}

	private void Part(List<Vector2> points, int i, int frame) {
		Texture2D art = TextureAssets.Projectile[Type].Value;
		Rectangle source = art.Frame(1, 5, 0, frame);
		Vector2 origin = new(source.Width / 2f, frame == 0 ? 8f : source.Height / 2f);
		float turn = (points[i + 1] - points[i]).ToRotation() - MathHelper.PiOver2;
		Color color = Shines ? Color.White : Lighting.GetColor(points[i].ToTileCoordinates());
		Main.EntitySpriteDraw(art, points[i] - Main.screenPosition, source, color, turn, origin, 1f,
			Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
	}
}

public class RustedWhip : RelicWhip
{
	protected override Color Cord => new(90, 70, 55);
	protected override bool Shines => false;
	protected override int Segments => 14;
}

public class EnchantedWhip : RelicWhip
{
	protected override Color Cord => Light.Blue;
	protected override float Reach => 1.15f;

	protected override void Crack(Vector2 tip) => Light.Spawn<LightBurstProj>(Projectile.GetSource_FromThis(), tip, Vector2.Zero,
		Projectile.damage * 3 / 5, 2f, Projectile.owner, DamageClass.Summon);
}

public class TrueWhip : RelicWhip
{
	protected override Color Cord => Light.Gold;
	protected override int Segments => 24;
	protected override float Reach => 1.35f;

	protected override void Crack(Vector2 tip) {
		var source = Projectile.GetSource_FromThis();
		Light.Spawn<LightBurstProj>(source, tip, Vector2.Zero, Projectile.damage * 3 / 5, 3f, Projectile.owner, DamageClass.Summon, 1f);
		for (int i = 0; i < 3; i++)
			Light.Spawn<LightShardProj>(source, tip, Main.rand.NextVector2CircularEdge(10f, 10f), Projectile.damage / 3, 1f,
				Projectile.owner, DamageClass.Summon);
	}
}
