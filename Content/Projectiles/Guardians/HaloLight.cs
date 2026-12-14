using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.Guardians;

// One colour of the threshold halo and the harms it can leave.
public sealed record HaloLight(Color Color, params int[] Harms)
{
	public static readonly HaloLight[] All = {
		new(new Color(255, 136, 40), BuffID.OnFire, BuffID.OnFire3),
		new(new Color(90, 180, 255), BuffID.Frostburn),
		new(new Color(110, 232, 90), BuffID.Poisoned),
		new(new Color(190, 100, 255), BuffID.ShadowFlame, BuffID.Confused),
		new(new Color(255, 246, 205), BuffID.Midas, BuffID.Confused)
	};
}
