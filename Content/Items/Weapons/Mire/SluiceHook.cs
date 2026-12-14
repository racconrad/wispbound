using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Mire;

namespace Wispbound.Content.Items.Weapons.Mire;

public class SluiceHook : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Item.width = Item.height = 46;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 21;
		Item.knockBack = 4f;
		Item.useTime = Item.useAnimation = 24;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.noUseGraphic = Item.noMelee = Item.channel = true;
		Item.shoot = ModContent.ProjectileType<SluiceHookHead>();
		Item.shootSpeed = 13f;
		Item.rare = ItemRarityID.Green;
		Item.value = Item.sellPrice(silver: 80);
	}

	public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;
}
