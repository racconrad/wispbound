using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	public class DeepSong : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Void;

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 52;
			Item.damage = 38;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 11;
			Item.knockBack = 3f;
			Item.useTime = Item.useAnimation = 28;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item20;
			Item.shoot = ModContent.ProjectileType<DeepNote>();
			Item.shootSpeed = 7f;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 4);
		}
	}
}
