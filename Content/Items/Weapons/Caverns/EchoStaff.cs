using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Caverns;

namespace Wispbound.Content.Items.Weapons.Caverns;

public class EchoStaff : ModItem, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetStaticDefaults() => Item.staff[Type] = true;

	public override void SetDefaults() {
		Item.width = Item.height = 58;
		Item.damage = 19;
		Item.DamageType = DamageClass.Magic;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.useTime = Item.useAnimation = 30;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.mana = 9;
		Item.knockBack = 2.5f;
		Item.UseSound = SoundID.Item28;
		Item.shoot = ModContent.ProjectileType<EchoRing>();
		Item.shootSpeed = 1f; // The ring never moves; a zero speed would leave the staff unaimed.
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 80);
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.SilverBar, ItemID.TungstenBar })
			CreateRecipe().AddIngredient<SpiritEssence>(7)
				.AddIngredient(bar, 6).AddIngredient(ItemID.Amethyst, 2).AddTile(TileID.Anvils).Register();
	}
}
