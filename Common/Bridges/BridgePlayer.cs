using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Bridges;

// The first click of a portable bridge waits here for the second.
public class BridgePlayer : ModPlayer
{
	public bool Active, Built;
	public Point Start;
	public int ItemType;

	public void Begin(int itemType, Point start) {
		Active = true;
		ItemType = itemType;
		Start = start;
	}

	public override void PreUpdate() {
		if (!Active || Player.whoAmI != Main.myPlayer) return;
		if (Player.dead || Player.HeldItem.type != ItemType || (Main.mouseRight && Main.mouseRightRelease)) Active = false;
	}
}
