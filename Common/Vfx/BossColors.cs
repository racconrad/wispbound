using Microsoft.Xna.Framework;

namespace Wispbound.Common.Vfx;

// One colour per boss family; effects and projectiles of the same boss use these instead of their own literals.
internal static class BossColors
{
	public static readonly Color Sirin = new(142, 152, 255);
	public static readonly Color Alkonost = new(255, 214, 118);
	public static readonly Color Storm = new(255, 225, 118);
	public static readonly Color Mire = new(139, 231, 103);
	public static readonly Color ElderTeal = new(110, 240, 225);
	public static readonly Color ElderViolet = new(170, 110, 255);
	public static readonly Color Sovereign = new(70, 225, 255);
}
