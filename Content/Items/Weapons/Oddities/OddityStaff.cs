using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Prism;

namespace Wispbound.Content.Items.Weapons.Oddities;

// The Hard Mode mage weapons with a joke or a trick of their own.
public abstract class OddityStaff : PlaceholderItem
{
	protected void Cast(int damage, int mana, int time, int gold, SoundStyle sound, int rare = ItemRarityID.Pink) {
		Item.width = Item.height = 36;
		Item.DamageType = DamageClass.Magic;
		Item.damage = damage;
		Item.mana = mana;
		Item.knockBack = 3f;
		Item.useTime = Item.useAnimation = time;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = sound;
		Item.noMelee = true;
		Item.rare = rare;
		Item.value = Item.sellPrice(gold: gold);
	}

	// Hallowed bars, ten souls of one kind and what the weapon is about.
	protected Recipe Forge(int soul, int ingredient, int amount) => CreateRecipe().AddIngredient(ItemID.HallowedBar, 12).AddIngredient(soul, 10)
		.AddIngredient(ingredient, amount).AddTile(TileID.MythrilAnvil);
}
