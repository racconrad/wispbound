namespace Wispbound.Common.Secrets;

internal enum Wish { Change, Potions, Cake, Crate, Coins, Heart, Golden, Treasure, Shoe, Bunny, Burp, Confused, Dark, Slimes }

internal static class SecretRules
{
	public const int Humbled = 10, Stars = 5, Torches = 2;

	public static bool Offering(int stars, int torches) => stars >= Stars && torches >= Torches;

	// Chances out of a hundred, in the order of Wish: the better the prize, the rarer; then jokes and punishments.
	public static readonly int[] Chances = [18, 16, 8, 12, 8, 5, 3, 1, 7, 7, 6, 3, 3, 3];

	public static Wish Draw(int roll) {
		for (int i = 0; i < Chances.Length; i++)
			if ((roll -= Chances[i]) < 0) return (Wish)i;
		return Wish.Burp;
	}

	// A shaft of water at most four wide: left and right are the tiles to the first wall on each side, zero if none.
	public static bool Well(int left, int right) => left > 0 && right > 0 && left + right <= 5;

	// The boss speaks on the tenth straight death, then every fifth.
	public static bool Speaks(int deaths) => deaths >= Humbled && (deaths - Humbled) % 5 == 0;
}
