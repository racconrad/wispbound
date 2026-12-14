using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Common.Systems.Events;

/// <summary>Sparks in the air around the player while the storm holds.</summary>
public class SkyStormPlayer : ModPlayer
{
	public override void PostUpdate() {
		if (Player.whoAmI != Main.myPlayer || !SkyStormNPC.InStorm(Player.Center))
			return;
		for (int i = 0; i < 2; i++) {
			Vector2 at = Main.screenPosition + new Vector2(Main.rand.Next(Main.screenWidth), Main.rand.Next(Main.screenHeight));
			VfxArt.SpawnDust(at, new Vector2(Main.windSpeedCurrent * 6f, 3f), DustID.Electric, default, 0.6f);
		}
	}
}
