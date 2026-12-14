namespace Wispbound.Common.Systems.Sky.Islands;

internal enum Furnishing : byte { Chest, Lantern, Banner, Statue, Lamp, Chandelier, Candle, Table, Chair, Bookcase, Clock }

// A multi-tile object; X and Y are its top left cell and Style picks the look on the vanilla sheet.
internal readonly record struct Piece(Furnishing Kind, int X, int Y, int Style)
{
	public (int W, int H) Size => Kind switch {
		Furnishing.Chest => (2, 2),
		Furnishing.Lantern => (1, 2),
		Furnishing.Banner or Furnishing.Lamp => (1, 3),
		Furnishing.Statue => (2, 3),
		Furnishing.Chandelier => (3, 3),
		Furnishing.Table => (3, 2),
		Furnishing.Chair => (1, 2),
		Furnishing.Bookcase => (3, 4),
		Furnishing.Clock => (2, 5),
		_ => (1, 1),
	};

	public bool Hangs => Kind is Furnishing.Lantern or Furnishing.Banner or Furnishing.Chandelier;

	/// <summary>Where the cell at (dx, dy) of this piece sits on its tile sheet.</summary>
	public (int X, int Y) Frame(int dx, int dy) => Kind switch {
		Furnishing.Lantern => (0, Style * 36 + dy * 18),
		Furnishing.Banner => (Style * 18, dy * 18),
		Furnishing.Lamp => (dx * 18, Style * 54 + dy * 18),
		// Their sheet starts a second column after 37 styles.
		Furnishing.Chandelier => (Style / 37 * 108 + dx * 18, Style % 37 * 54 + dy * 18),
		Furnishing.Candle => (0, Style * 22),
		Furnishing.Chair => (0, Style * 40 + dy * 18),
		Furnishing.Table or Furnishing.Bookcase => (Style * 54 + dx * 18, dy * 18),
		_ => (Style * 36 + dx * 18, dy * 18),
	};
}
