using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Common.VanillaEvents.Eternia;

// The turret upgrades as the crystal shows them: an item for what each touches, how many are taken and what one gives.
internal static class EterniaUpgrades
{
	internal static readonly (EventRequest Request, int Icon, Color Tint)[] All = {
		(EventRequest.Damage, ItemID.AvengerEmblem, new Color(255, 100, 90)),
		(EventRequest.Pierce, ItemID.SharkToothNecklace, new Color(210, 210, 220)),
		(EventRequest.Flame, ItemID.FlaskofFire, new Color(255, 150, 50)),
		(EventRequest.Ichor, ItemID.FlaskofIchor, new Color(255, 225, 80)),
	};

	internal static int Taken(EventRequest request) => request switch {
		EventRequest.Damage => EterniaPower.Damage,
		EventRequest.Pierce => EterniaPower.Pierce,
		EventRequest.Flame => EterniaPower.Flame,
		_ => EterniaPower.Ichor,
	};

	internal static string Describe(EventRequest request) {
		int count = Taken(request);
		return EventHud.Text(request.ToString(), count, request switch {
			EventRequest.Damage => EterniaLevel.DamagePercent,
			EventRequest.Pierce => EterniaLevel.Pierce,
			EventRequest.Flame => EterniaLevel.FlameTicks / 60f,
			_ => EterniaLevel.IchorTicks / 60f,
		}, EterniaLevel.Tier);
	}
}
