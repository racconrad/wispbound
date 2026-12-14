using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	public class VoidReaver : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Void;

		public override void SetDefaults() {
			Item.width = 48;
			Item.height = 42;
			Item.damage = 40;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 5f;
			Item.useTime = Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item1;
			Item.shoot = ModContent.ProjectileType<VoidReaverProj>();
			Item.shootSpeed = 12f;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 4);
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;
	}
}
