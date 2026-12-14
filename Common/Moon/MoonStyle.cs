using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Moon;

// How a released moon behaves. Weapons of other mods only ever get damage, so none of their tricks can clash.
internal enum MoonStyle : byte { Melee, Ranged, Magic, Summon, Foreign }

internal static class MoonStyles
{
	internal static MoonStyle Of(Item weapon) =>
		weapon.ModItem is { } made && made.Mod.Name != nameof(Wispbound) ? MoonStyle.Foreign : Of(weapon.DamageType);

	// Summon goes first: whips count as melee too.
	internal static MoonStyle Of(DamageClass damage) =>
		damage.CountsAsClass(DamageClass.Summon) ? MoonStyle.Summon
		: damage.CountsAsClass(DamageClass.Melee) ? MoonStyle.Melee
		: damage.CountsAsClass(DamageClass.Ranged) ? MoonStyle.Ranged
		: damage.CountsAsClass(DamageClass.Magic) ? MoonStyle.Magic
		: MoonStyle.Foreign;
}
