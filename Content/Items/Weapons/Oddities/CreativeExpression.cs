using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Weapons.Oddities;

// Hold and draw on the world; let go and what you drew happens: a loop bursts, a line is a spear, a zigzag is a storm, a scribble is a blot.
public class CreativeExpression : OddityStaff
{
	public override void SetDefaults() {
		Cast(74, 24, 30, 10, SoundID.Item8);
		Item.channel = true;
		Item.noUseGraphic = true;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.shoot = ModContent.ProjectileType<ExpressionHeld>();
		Item.shootSpeed = 0f;
	}

	public override void AddRecipes() => Forge(ItemID.SoulofSight, ItemID.BlackInk, 6).AddIngredient(ItemID.Silk, 15).Register();
}
