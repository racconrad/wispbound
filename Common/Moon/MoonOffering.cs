using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Moon;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Common.Moon;

public static class MoonOffering
{
	private const int Price = 25;

	// Tonight's phase takes half.
	public static int Cost(Blessing kind) => !Main.dayTime && (int)kind == Main.moonPhase + 1 ? (Price + 1) / 2 : Price;

	// Why the moon would not answer, as a text key; null when the rite can start.
	public static string Refusal(Player player, Item item, Blessing kind) {
		if (item.IsAir || !item.TryGetGlobalItem(out MoonBlessing blessing)) return "NoWeapon";
		if (kind == Blessing.None) return "Choose";
		if (blessing.Kind == kind) return "Already";
		if (Main.dayTime) return "NightOnly";
		return player.CountItem(ModContent.ItemType<LunarTribute>(), Cost(kind)) < Cost(kind) ? "TooPoor" : null;
	}

	public static bool CanBless(Player player, Item item, Blessing kind) => Refusal(player, item, kind) == null;

	// Takes the price, marks the weapon and starts the rite over the priestess.
	public static bool Bless(Player player, Item item, Blessing kind, NPC priestess) {
		if (!CanBless(player, item, kind)) return false;
		int cost = Cost(kind);
		for (int i = 0; i < cost; i++) player.ConsumeItem(ModContent.ItemType<LunarTribute>());
		MoonBlessing blessed = item.GetGlobalItem<MoonBlessing>();
		blessed.Kind = kind;
		blessed.Tide = 0f;
		Projectile.NewProjectile(player.GetSource_Misc("MoonRite"), priestess.Center, Microsoft.Xna.Framework.Vector2.Zero,
			ModContent.ProjectileType<MoonRiteProj>(), 0, 0f, player.whoAmI, priestess.whoAmI, item.type, (int)kind - 1);
		return true;
	}
}
