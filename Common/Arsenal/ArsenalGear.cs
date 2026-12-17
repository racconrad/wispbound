using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Arsenal;

// Vanilla accessories that tune the arsenal. Read from the worn slots because the game's own flags are reset around the controls.
internal static class ArsenalGear
{
	internal struct Worn
	{
		public bool Flower, Quiver, Warmer, Cuffs;
	}

	public static Worn Scan(Player player) {
		Worn worn = default;
		for (int i = 3; i < 8 + player.extraAccessorySlots; i++) {
			switch (player.armor[i].type) {
				case ItemID.ManaFlower or ItemID.MagnetFlower or ItemID.ArcaneFlower or ItemID.ManaCloak: worn.Flower = true; break;
				case ItemID.MagicQuiver or ItemID.MoltenQuiver or ItemID.StalkersQuiver: worn.Quiver = true; break;
				case ItemID.HandWarmer: worn.Warmer = true; break;
				case ItemID.MagicCuffs or ItemID.CelestialCuffs: worn.Cuffs = true; break;
			}
		}
		return worn;
	}
}
