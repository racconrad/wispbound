using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

// The arrows the elemental quiver makes: wooden-arrow flight with the element's effect.
public abstract class ElementalArrow : ModProjectile, IPaintedShot
{
	private protected abstract ShotElement Shot { get; }

	public override void SetDefaults() {
		Projectile.CloneDefaults(ProjectileID.WoodenArrowFriendly);
		AIType = ProjectileID.WoodenArrowFriendly;
		if (Shot == ShotElement.Ocean) ElementShots.Pierce(Projectile);
	}

	public override void AI() => Lighting.AddLight(Projectile.Center, ElementShots.Of(Shot).Mid.ToVector3() * 0.4f);

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => ElementShots.Afflict(Shot, target);

	public override void OnKill(int timeLeft) => GuardianFx.Impact(Projectile.Center, ElementShots.Of(Shot), 0.45f);

	public override bool PreDraw(ref Color lightColor) {
		Texture2D texture = TextureAssets.Projectile[Type].Value;
		// The sprite is painted tip down.
		Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White,
			Projectile.velocity.ToRotation() - MathHelper.PiOver2, texture.Size() * 0.5f, 1f, SpriteEffects.None);
		return false;
	}
}

public class ForestArrow : ElementalArrow
{
	private protected override ShotElement Shot => ShotElement.Forest;
}

public class OceanArrow : ElementalArrow
{
	private protected override ShotElement Shot => ShotElement.Ocean;
}

public class DesertArrow : ElementalArrow
{
	private protected override ShotElement Shot => ShotElement.Desert;
}
