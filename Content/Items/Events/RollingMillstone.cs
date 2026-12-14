using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Events;

public class RollingMillstone : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Item.width = Item.height = 32;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 22;
		Item.knockBack = 6f;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.noMelee = true;
		Item.noUseGraphic = true;
		Item.shoot = ModContent.ProjectileType<RollingMillstoneProj>();
		Item.shootSpeed = 7f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 2;
}
