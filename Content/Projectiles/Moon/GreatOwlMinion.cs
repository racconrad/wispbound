using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.Projectiles.Moon;

// The golden owl: two shards a volley, and every fourth volley it dives through its prey.
public class GreatOwlMinion : MoonOwlMinion
{
	public override string Texture => "Wispbound/Content/Projectiles/Moon/MoonOwlMinion";

	protected override int Shots => 2;
	protected override int DiveEvery => 4;

	public override Color? GetAlpha(Color lightColor) => lightColor.MultiplyRGB(new Color(255, 215, 140));
}
