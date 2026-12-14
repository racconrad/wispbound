using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Content.Items.Moon;

// The priestess's own weapon: every swing lets a crescent fly.
public class MoonCrescentBlade : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 34;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 46;
		Item.knockBack = 5f;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTime = Item.useAnimation = 24;
		Item.autoReuse = true;
		Item.UseSound = SoundID.Item71;
		Item.shoot = ModContent.ProjectileType<MoonSlashProj>();
		Item.shootSpeed = 12f;
		Item.rare = ItemRarityID.LightPurple;
		Item.value = Item.sellPrice(gold: 5);
	}
}
