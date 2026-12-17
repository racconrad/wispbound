using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Lost;
using Wispbound.Content.Items.Tools;
using Wispbound.Content.Items.Weapons.Guardians.Blessed;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Prism;

internal static class Verdant
{
	public static void Empower(Item item) {
		item.damage = (int)(item.damage * 1.3f);
		item.rare = ItemRarityID.Lime;
		item.value *= 2;
	}

	// The sap is what stops these from arriving the moment Plantera falls.
	public static Recipe Recipe<TBase>(ModItem result) where TBase : ModItem =>
		result.CreateRecipe().AddIngredient<TBase>().AddIngredient<MireSap>(12).AddIngredient(ItemID.ChlorophyteBar, 10).AddTile(TileID.MythrilAnvil);

	public static string Art<T>() => typeof(T).FullName.Replace('.', '/');
}

public class VerdantBlade : TrueBlade
{
	public override string Texture => Verdant.Art<TrueBlade>();
	public override void SetDefaults() { base.SetDefaults(); Verdant.Empower(Item); }
	public override void AddRecipes() => Verdant.Recipe<TrueBlade>(this).Register();
}

public class VerdantBow : TrueBow
{
	public override string Texture => Verdant.Art<TrueBow>();
	public override void SetDefaults() { base.SetDefaults(); Verdant.Empower(Item); }
	public override void AddRecipes() => Verdant.Recipe<TrueBow>(this).Register();
}

public class VerdantStaff : TrueStaff
{
	public override string Texture => Verdant.Art<TrueStaff>();
	public override void SetDefaults() { base.SetDefaults(); Verdant.Empower(Item); }
	public override void AddRecipes() => Verdant.Recipe<TrueStaff>(this).Register();
}

public class VerdantLash : TrueLash
{
	public override string Texture => Verdant.Art<TrueLash>();
	public override void SetDefaults() { base.SetDefaults(); Verdant.Empower(Item); }
	public override void AddRecipes() => Verdant.Recipe<TrueLash>(this).Register();
}

public class VerdantTrinityStaff : BlessedTrinityStaff
{
	public override string Texture => Verdant.Art<BlessedTrinityStaff>();
	public override void SetDefaults() { base.SetDefaults(); Verdant.Empower(Item); }
	public override void AddRecipes() => Verdant.Recipe<BlessedTrinityStaff>(this).Register();
}

public class VerdantPickaxe : BlessedPickaxe
{
	public override string Texture => Verdant.Art<BlessedPickaxe>();

	public override void SetDefaults() {
		base.SetDefaults();
		Item.pick = 150;
		Verdant.Empower(Item);
	}

	public override void AddRecipes() => Verdant.Recipe<BlessedPickaxe>(this).Register();
}

public class VerdantHook : BlessedHook
{
	public override string Texture => Verdant.Art<BlessedHook>();

	public override void SetDefaults() {
		base.SetDefaults();
		Item.shoot = ModContent.ProjectileType<VerdantHookHead>();
		Item.rare = ItemRarityID.Lime;
	}

	public override void AddRecipes() => Verdant.Recipe<BlessedHook>(this).Register();
}

public class VerdantHookHead : BlessedHookHead
{
	public override string Texture => Verdant.Art<BlessedHookHead>();
	public override float GrappleRange() => 680f;
	public override void GrapplePullSpeed(Player player, ref float speed) => speed = 18f;
}
