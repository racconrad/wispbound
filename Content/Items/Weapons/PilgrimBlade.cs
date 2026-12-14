using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Armor.Wispite;

namespace Wispbound.Content.Items.Weapons
{
	public class PilgrimBlade : ModItem, IMarkSource
	{
		private int swings;

		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Item.width = 50;
			Item.height = 64;
			Item.damage = 36;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 5.5f;
			Item.useTime = Item.useAnimation = 21;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item1;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Orange;
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer || ++swings % 3 != 0) return null;
			Vector2 aim = player.DirectionTo(Main.MouseWorld);
			Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, aim * 9f,
				ModContent.ProjectileType<WispiteFlame>(), player.GetWeaponDamage(Item) * 2 / 3, 2f, player.whoAmI, -1);
			return null;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispiteSword>().AddIngredient<WispiteBar>(5).AddIngredient(ItemID.MeteoriteBar, 10)
				.AddTile(TileID.Anvils).Register();
			foreach (int evil in new[] { ItemID.LightsBane, ItemID.BloodButcherer })
				Recipe.Create(ItemID.NightsEdge).AddIngredient(evil).AddIngredient(ItemID.Muramasa)
					.AddIngredient(Type).AddIngredient(ItemID.FieryGreatsword)
					.AddTile(TileID.DemonAltar).Register();
		}
	}
}
