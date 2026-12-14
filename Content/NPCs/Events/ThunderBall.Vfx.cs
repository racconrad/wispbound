using Luminance.Core.Graphics;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

public partial class ThunderBall : IPixelatedPrimitiveRenderer
{
	public PixelationPrimitiveLayer LayerToRenderTo => PixelationPrimitiveLayer.BeforeProjectiles;

	public void RenderPixelatedPrimitives(SpriteBatch spriteBatch) {
		if (!Main.dedServ && Projectile.TryGetGlobalProjectile<ProjectileVfx>(out var effects))
			effects.DrawThunderTrail(Projectile);
	}
}
