using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Weapons;
using Wispbound.Content.Items.Weapons.Mire;
using Wispbound.Content.Projectiles.Transmuted;

namespace Wispbound.Content.Items.Transmuted;

// Transmutations of the mod's own gear. They are never crafted, so the originals' recipes are dropped.
public class PrismYoyo : FacetYoyo
{
	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 52;
		Item.shoot = ModContent.ProjectileType<PrismYoyoProj>();
		Item.rare = ItemRarityID.Pink;
	}

	public override void AddRecipes() { }
}

public class FloodHook : SluiceHook
{
	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 62;
		Item.shoot = ModContent.ProjectileType<FloodHookHead>();
		Item.rare = ItemRarityID.Pink;
	}

	public override void AddRecipes() { }
}
