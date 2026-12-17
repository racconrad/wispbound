using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Wispbound.Content.Projectiles.Boss.Mire;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// A ring that tightens around the player until it matches the iron collar drawn at its centre; the gap is the way out.
public class Shackle : ContractingRing
{
	protected override float From => 190f;
	protected override float To => 60f;
	protected override float Gap => 0.6f;
	protected override Color Glow => new(150, 170, 220);

	public override bool PreDraw(ref Color lightColor) {
		base.PreDraw(ref lightColor);
		Texture2D collar = TextureAssets.Projectile[Type].Value;
		float closed = MathHelper.Clamp(Age / (float)(Warn + 60), 0f, 1f);
		Main.EntitySpriteDraw(collar, Projectile.Center - Main.screenPosition, null, Color.White * (0.35f + 0.6f * closed), 0f, collar.Size() / 2f, 1f, SpriteEffects.None);
		return false;
	}
}
