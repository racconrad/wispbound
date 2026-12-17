namespace Wispbound.Common.Gems;

// The sockets of a gem staff (up to five) packed in one int: three bits a socket, 0 for empty and gem index plus one otherwise.
public static class GemPack
{
	public const int Slots = 5;

	public static int Get(int packed, int slot) => ((packed >> (slot * 3)) & 7) - 1;

	public static int Put(int packed, int slot, int gem) => (packed & ~(7 << (slot * 3))) | ((gem + 1) << (slot * 3));

	public static int Count(int packed, int gem) {
		int n = 0;
		for (int i = 0; i < Slots; i++)
			if (Get(packed, i) == gem) n++;
		return n;
	}

	public static int Distinct(int packed) {
		int n = 0;
		for (int gem = 0; gem < 6; gem++)
			if (Count(packed, gem) > 0) n++;
		return n;
	}

	// The gem there is most of; the first one socketed wins a tie. -1 for an empty staff.
	public static int Dominant(int packed) {
		int best = -1, most = 0;
		for (int i = 0; i < Slots; i++) {
			int gem = Get(packed, i);
			if (gem >= 0 && Count(packed, gem) > most) (best, most) = (gem, Count(packed, gem));
		}
		return best;
	}
}
