using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.NPCs.Fae.Seelie;

public enum SeelieKind : byte
{
	Firefly = 0,
	Frost = 1,
	Mirage = 2,
	Kodama = 3,
	Foam = 4,
	Prism = 5,
	Spore = 6,
	Cloud = 7,
	Quartz = 8,
}

public readonly record struct SeelieSpec(
	SeelieKind Kind,
	string NpcName,
	Color GlowColor,
	int BaitPower,
	int Rarity,
	bool IsKodama = false);

public static class SeelieCatalog
{
	public const int Count = 9;

	public static readonly SeelieSpec[] All = {
		new(SeelieKind.Firefly, "FireflyFae", new Color(235, 230, 105), 15, ItemRarityID.Blue),
		new(SeelieKind.Frost, "FrostFae", new Color(135, 225, 255), 18, ItemRarityID.Blue),
		new(SeelieKind.Mirage, "MirageFae", new Color(245, 195, 105), 20, ItemRarityID.Blue),
		new(SeelieKind.Kodama, "Kodama", new Color(185, 245, 195), 22, ItemRarityID.Green, true),
		new(SeelieKind.Foam, "FoamFae", new Color(110, 235, 225), 22, ItemRarityID.Green),
		new(SeelieKind.Prism, "PrismFae", new Color(255, 145, 235), 30, ItemRarityID.LightRed),
		new(SeelieKind.Spore, "SporeFae", new Color(255, 95, 125), 20, ItemRarityID.Green),
		new(SeelieKind.Cloud, "CloudFae", new Color(215, 235, 255), 24, ItemRarityID.Green),
		new(SeelieKind.Quartz, "QuartzFae", new Color(255, 125, 210), 25, ItemRarityID.Orange),
	};

	public static SeelieSpec Get(SeelieKind kind) => All[(int)kind];
}
