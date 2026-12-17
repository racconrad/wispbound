namespace Wispbound.Common.Secrets;

// Floor plans in the legend of StructureStyle, plus: ',' open air, '~' water, 'h' half block, 'g' glass wall, 'Y' torch.
internal static class SecretPlans
{
	// The old well: a roofed shrine whose court sinks four tiles under the grass. Ground level is row 7.
	public const int Ground = 7;

	public static readonly string[] Well = [
		",,,,,,,,,,aa,,,,,,,,,,",
		",,,,,,,,,,##,,,,,,,,,,",
		",,,,,,,,##AA##,,,,,,,,",
		",,,,,,##########,,,,,,",
		",,,,##AA######AA##,,,,",
		",,,,,,IBHggggHBI,,,,,,",
		",,,,,,I.gggggg.I,,,,,,",
		"##....I.gggggg.I....##",
		"##...YI.gggggg.IY...##",
		"##....I..gggg..I....##",
		"##.F..I.#~~~~#.I..F.##",
		"####AA###~~~~###AA####",
		"#########~~~~#########",
		"#########~~~~#########",
		"########A~~~~A########",
		"######################",
	];

	// The gate above the infernal barrier: doorways to the caves, and a well that still grants wishes.
	public static readonly string[] Gate = [
		"######################",
		"########AAAAAA########",
		"######..H....H..######",
		"####.K..gggggg..K.####",
		"###..K..gggggg..K..###",
		"##...K..gggggg..K...##",
		"....YI..gggggg..IY....",
		".....I..........I.....",
		"..F..I..#~~~~#..I.F...",
		"###AA####~~~~####AA###",
		"#########~~~~#########",
		"########A~~~~A########",
		"######################",
	];

	// The passage, the falling water over the doorway and the hall behind it. Sign and chest are set afterwards.
	public static readonly string[] Falls = [
		"######################",
		"######.h~#############",
		"######.###############",
		"#.V.V.....I.B.H.B.I..#",
		"#.........I.......I..#",
		"#.........I.......I.Y#",
		"#.........I.......I..#",
		"#.......Y.I.......I..#",
		"#.........I.......I..#",
		"#.........IF......I..#",
		"##########AA####AA####",
	];
}
