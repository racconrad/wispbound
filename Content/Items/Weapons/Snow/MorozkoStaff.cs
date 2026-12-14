using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Snow;

namespace Wispbound.Content.Items.Weapons.Snow;

public class MorozkoStaff : ModItem, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Item.width = Item.height = 44;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 20;
		Item.knockBack = 5f;
		Item.useTime = Item.useAnimation = 26;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 40);
	}

	public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) =>
		FrostStacks.ModifyHit(target, player.whoAmI, ref modifiers);

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
		FrostStacks.Hit(target, player.whoAmI);

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.IceBlock, 30)
		.AddIngredient(ItemID.BorealWood, 20).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
}
