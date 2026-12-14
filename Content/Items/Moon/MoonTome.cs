using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Content.Items.Moon;

// Sends out a full moon that grows as it drifts, then bursts.
public class MoonTome : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 30;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 70;
		Item.mana = 14;
		Item.knockBack = 4f;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.useTime = Item.useAnimation = 30;
		Item.autoReuse = true;
		Item.noMelee = true;
		Item.UseSound = SoundID.Item8;
		Item.shoot = ModContent.ProjectileType<MoonOrbProj>();
		Item.shootSpeed = 9f;
		Item.rare = ItemRarityID.LightPurple;
		Item.value = Item.sellPrice(gold: 5);
	}
}
