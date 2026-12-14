using System;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs;
using Wispbound.Content.NPCs.Abyss;
using Wispbound.Content.NPCs.Events;
using Wispbound.Content.NPCs.Sky;
using Wispbound.Content.Projectiles;
using Wispbound.Content.Projectiles.Abyss;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Common.Vfx;

internal static class VfxPalette
{
	private static readonly Color Spirit = Common.Resonance.Resonance.ColorFor(Mark.Haunt);
	private static readonly Color Mire = Common.Resonance.Resonance.ColorFor(Mark.Spore);
	private static readonly Color Geode = Common.Resonance.Resonance.ColorFor(Mark.Shard);
	private static readonly Color Storm = Common.Resonance.Resonance.ColorFor(Mark.Static);
	private static readonly Color Hollow = Common.Resonance.Resonance.ColorFor(Mark.Void);
	private static readonly Color Veil = new(154, 147, 255);

	public static Color For(ModType content) {
		// Its namespace is Abyss, which would otherwise give the boss the purple of the other Abyss content.
		if (content is HollowSovereign or SovereignPiece or SovereignAttackProjectile) return BossColors.Sovereign;
		string space = content.GetType().Namespace ?? "";
		switch (space.AsSpan(space.LastIndexOf('.') + 1)) {
			case "Forest": return Spirit;
			case "Mire": return Mire;
			case "Desert": return new Color(240, 196, 106);
			case "Geode": return Geode;
			case "Storm": return Storm;
			case "Abyss":
			case "Hollow": return Hollow;
			case "Veil": return Veil;
			case "Snow": return new Color(149, 218, 255);
			case "Underworld": return new Color(255, 126, 66);
			case "Caverns": return new Color(236, 182, 115);
		}

		return content switch {
			Alkonost or AlkonostAcolyte or JoyNoteProj or DawnChordProj or JoyGlissandoProj => BossColors.Alkonost,
			Sirin or SirinAcolyte or SirinCantor or SorrowTearProj or SorrowDirgeProj or SorrowBellProj => BossColors.Sirin,
			Poludnitsa or NoonSickle or MirageFlare => BossColors.Alkonost,
			RaijuBeast or ThunderBall or SparkAftershock => Storm,
			ReedBailiff or BailiffMillstone => Mire,
			HuntMaster or HuntHound => Spirit,
			HollowShade or VoidOrb or SpiritRift => Hollow,
			VeilWanderer => Veil,
			SerpentCoil => Storm,
			SporeCloud or SporePod => Mire,
			IMarkSource source => source.Mark switch {
				Mark.Spore => Mire,
				Mark.Shard => Geode,
				Mark.Static => Storm,
				Mark.Void => Hollow,
				_ => Spirit,
			},
			_ => Spirit,
		};
	}
}
