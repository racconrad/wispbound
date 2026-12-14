using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Underworld;
using Wispbound.Content.NPCs.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items;

public class ImpureCoin : ModItem
{
	public override void SetStaticDefaults() {
		Item.ResearchUnlockCount = 3;
		ItemID.Sets.SortingPriorityBossSpawns[Type] = 4;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 32;
		Item.maxStack = Item.CommonMaxStack;
		Item.rare = ItemRarityID.Orange;
		Item.useTime = Item.useAnimation = 40;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.consumable = true;
	}

	public override bool CanUseItem(Player player) => InfernalSeal.AtBarrier(player)
		&& !NPC.AnyNPCs(ModContent.NPCType<ThresholdGuardian>())
		&& player.ownedProjectileCounts[ModContent.ProjectileType<ImpureCoinRite>()] == 0;

	public override bool? UseItem(Player player) {
		if (player.whoAmI == Main.myPlayer)
			Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, -Microsoft.Xna.Framework.Vector2.UnitY,
				ModContent.ProjectileType<ImpureCoinRite>(), 0, 0f, player.whoAmI);
		return true;
	}

	public override void AddRecipes() {
		foreach (int taint in new[] { ItemID.RottenChunk, ItemID.Vertebrae })
			CreateRecipe().AddIngredient(taint, 8).AddIngredient(ItemID.Daybloom, 3).AddIngredient(ItemID.FallenStar, 3)
				.AddIngredient(ItemID.Feather, 5).AddIngredient<StormShard>(4).AddTile(TileID.DemonAltar).Register();
	}
}
