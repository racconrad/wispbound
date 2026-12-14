using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Moon;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Common.Moon;

// Lunar transmutation: what is laid in the blessing circle turns into something greater.
internal static class MoonTransmutation
{
	// What an item turns into and at what price, once the world has come far enough.
	internal static bool Offers(Item item, out int result, out int price) {
		(result, price) = (ItemID.None, 0);
		if (item.IsAir || !Transmutations.Table.TryGetValue(item.type, out var rite) || !rite.Open()) return false;
		(result, price) = (rite.Result, rite.Price);
		return true;
	}

	internal static bool CanPay(Player player, int price) => player.CountItem(ModContent.ItemType<LunarTribute>(), price) >= price;

	// Takes the price, turns the item (its reforge and its moon stay with it) and plays the rite over the priestess.
	internal static Item Transmute(Player player, Item old, int result, int price, NPC priestess) {
		for (int i = 0; i < price; i++) player.ConsumeItem(ModContent.ItemType<LunarTribute>());
		Item made = new(result);
		if (old.prefix > 0) made.Prefix(old.prefix);
		if (made.TryGetGlobalItem(out MoonOrigin origin)) origin.Remember(old.type);
		if (old.TryGetGlobalItem(out MoonBlessing moon) && made.TryGetGlobalItem(out MoonBlessing kept))
			(kept.Kind, kept.Tide) = (moon.Kind, moon.Tide);
		Projectile.NewProjectile(player.GetSource_Misc("MoonRite"), priestess.Center, Vector2.Zero,
			ModContent.ProjectileType<MoonRiteProj>(), 0, 0f, player.whoAmI, priestess.whoAmI, result, 0f);
		return made;
	}
}
