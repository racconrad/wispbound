using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Vfx.Kit;

// Vanilla sprites that are white or grey on transparency, so any colour can be put on them.
// Effects built from these have no painted glow to cut.
public static class VanillaVfx
{
	public const string Ring = "Extra_174", ThinRing = "Projectile_950", Flare = "Extra_98", Sparkle = "Projectile_79",
		Star = "Projectile_723", Crescent = "Projectile_684", Slash = "Projectile_972", Claw = "Projectile_964",
		Wisp = "Extra_75", Flame_ = "Extra_91", Wing = "Extra_185", Orb = "Extra_33", Snowflake = "Extra_200", Swirl = "Projectile_969";

	// Extra_* sheets have no frame table in the game.
	private static readonly Dictionary<string, int> ExtraFrames = new() { ["Extra_185"] = 7 };

	public static Texture2D Texture(string name) => ModContent.Request<Texture2D>("Terraria/Images/" + name).Value;

	public static int Frames(string name, Texture2D texture) {
		int frames = name.StartsWith("Projectile_") ? Main.projFrames[int.Parse(name[11..])]
			: name.StartsWith("NPC_") ? Main.npcFrameCount[int.Parse(name[4..])]
			: ExtraFrames.GetValueOrDefault(name, 1);
		// a tall strip whose frame count is not registered is still a strip
		return frames > 1 || texture.Height < texture.Width * 2 || name.StartsWith("Extra_") && !ExtraFrames.ContainsKey(name)
			? System.Math.Max(1, frames) : texture.Height / texture.Width;
	}
}
