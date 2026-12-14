namespace Wispbound.Common.Systems.Structures;

public enum RoomKind : byte
{
	// Dungeon.
	Traps, Greenhouse, Punishment, Library, Arena, Crypt, Laboratory, Cistern, Armory, Chapel, Treasury,
	// Jungle temple.
	SunShrine, Offering, Vault, Workshop, Prison, Garden, SunKeyHoard, MoonKeyHoard, Sanctum,
	// Ice biome.
	SnowRuin,
	// The dungeon's biome chest vaults.
	JungleVault, EvilVault, HallowVault, FrozenVault, DesertVault,
}
