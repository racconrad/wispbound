using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon;
using Wispbound.Common.VanillaEvents;

namespace Wispbound.Content.Items.Moon;

// Call a night event instead of waiting for the odds. Only on a free night sky.
public abstract class MoonCall : MoonCurio
{
	private protected abstract EventRequest Night { get; }

	public override void SetDefaults() {
		base.SetDefaults();
		Item.consumable = true;
		Item.maxStack = Item.CommonMaxStack;
	}

	public override bool CanUseItem(Player player) => BlueMoon.SkyFree;

	public override bool? UseItem(Player player) {
		if (player.whoAmI == Main.myPlayer) EventRequests.Send(Night);
		return true;
	}
}

public class BlueMoonLantern : MoonCall
{
	private protected override EventRequest Night => EventRequest.BlueMoon;
}

public class StarNightChime : MoonCall
{
	private protected override EventRequest Night => EventRequest.StarNight;
}
