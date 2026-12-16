using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Common.Flails;

// Each mace's own colours and matter.
internal static class FlailLooks
{
	public static (Color Main, Color Edge, int Dust) For(int projectile) => projectile switch {
		ProjectileID.Mace => (new(200, 205, 215), Color.White, DustID.Stone),
		ProjectileID.FlamingMace => (new(255, 130, 40), new(255, 220, 120), DustID.Torch),
		ProjectileID.BallOHurt => (new(130, 70, 200), new(190, 130, 255), DustID.Shadowflame),
		ProjectileID.TheMeatball => (new(200, 40, 50), new(255, 110, 100), DustID.Blood),
		ProjectileID.BlueMoon => (new(70, 130, 255), new(190, 225, 255), DustID.IceTorch),
		ProjectileID.Sunfury => (new(255, 170, 30), new(255, 240, 150), DustID.SolarFlare),
		ProjectileID.TheDaoofPow => (new(150, 90, 255), Color.White, DustID.PurpleTorch),
		ProjectileID.FlowerPow => (new(255, 120, 190), new(150, 235, 110), DustID.PinkFairy),
		_ => (new(150, 15, 30), new(230, 60, 60), DustID.Blood),
	};
}
