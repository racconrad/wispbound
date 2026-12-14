namespace Wispbound.Common.Systems.Cave;

// Ruin blueprints, one character per tile. Last two rows are the floor and its base.
//   . air      # marble brick   G gold brick   C marble column   ~ water   T torch   x fallen block (half brick)
// Objects are marked on their bottom-left tile: H fae chest, S angel statue, R armor statue, P pot, k lamp.
// Hanging objects are marked on their top-left tile: F banner. MarbleRuinBuilder erodes every ruin further at build time.
internal static partial class MarbleRuinLayout
{
    // What is left of a forum: a run of columns, most snapped, a scrap of architrave and the chest under it.
    public static readonly string[] Forum = {
        "..GGGGGG...............",
        "..######.......G.......",
        "..C....C.......C.......",
        "..C....C.......C.......",
        "..C....C...C...C...C...",
        "..C.H..C.x.C...C.x.C.x.",
        "GGGGGGGGGGGGGGGGGGGGGGG",
        "#######################",
    };

    // A temple front whose roof fell in: half a pediment, a statue knocked over, the chest in the rubble.
    public static readonly string[] FallenTemple = {
        "....GGG..............",
        "..GG###G.............",
        "GG######G............",
        ".C...C...C...........",
        ".C...C...C...C.......",
        ".C...C...C...C...x...",
        ".C.R.C.H.C.xxC.xxx.P.",
        "GGGGGGGGGGGGGGGGGGGGG",
        "#####################",
    };

    // A stoa: a back wall with one standing bay, a banner rotting on it, the rest open to the cave.
    public static readonly string[] Stoa = {
        "#########..........",
        "#GGGGGGG#..........",
        "#..F....#..........",
        "#.......C....C.....",
        "#.......C....C.....",
        "#..k..H.C..x.C..x..",
        "GGGGGGGGGGGGGGGGGGG",
        "###################",
    };

    // A broken colonnade around a reflecting pool.
    public static readonly string[] Colonnade = {
        ".G.................",
        ".C......G..........",
        ".C......C.....G....",
        ".C......C.....C....",
        ".C......C.....C....",
        ".C......C.S.P.C.H..",
        "GGG~~~~GGGGGGGGGGGG",
        "###################",
    };

    // A property: fields declared in the other file may not exist yet while this class initializes.
    public static string[][] All => new[] { Forum, FallenTemple, Stoa, Colonnade, Shrine, Baths };
}
