using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Materials.Guardians;

namespace Wispbound.Content.Items.Tools;

public class BlessedPickaxe : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 34;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 14;
		Item.knockBack = 3f;
		Item.pick = 80;
		Item.tileBoost = 1;
		Item.useTime = 11;
		Item.useAnimation = 19;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTurn = true;
		Item.autoReuse = true;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 2);
		Item.UseSound = SoundID.Item1;
	}

	public override void HoldItem(Player player) => Lighting.AddLight(player.Center, 0.9f, 0.75f, 0.4f);

	public override void MeleeEffects(Player player, Rectangle hitbox) {
		if (Main.rand.NextBool(2))
			new GlowParticle(Main.rand.NextVector2FromRectangle(hitbox), -Vector2.UnitY * 0.4f, new Color(255, 220, 130), 0.4f, 16).Emit();
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<BlessedLight>(25)
		.AddRecipeGroup("Wispbound:GoldOrPlatinumBar", 20).AddTile(TileID.Anvils).Register();
}
