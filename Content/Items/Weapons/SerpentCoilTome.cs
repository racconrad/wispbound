using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	// Spell tome: a weaving serpent that pierces whole lines of enemies and poisons them.
	public class SerpentCoilTome : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;
		public override void SetDefaults() {
			Item.DamageType = DamageClass.Magic;
			Item.damage = 22;
			Item.knockBack = 3f;
			Item.mana = 9;
			Item.width = 30;
			Item.height = 34;
			Item.useTime = 32;
			Item.useAnimation = 32;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item20;
			Item.shoot = ModContent.ProjectileType<SerpentCoil>();
			Item.shootSpeed = 6f;
			Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 80));
		}
	}
}
