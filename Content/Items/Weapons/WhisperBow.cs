using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	// Bow that turns plain wooden arrows into homing spirit arrows.
	public class WhisperBow : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;
		public override void SetDefaults() {
			Item.DefaultToBow(22, 14f, true);
			Item.width = 26;
			Item.height = 46;
			Item.damage = 26;
			Item.knockBack = 2.5f;
			Item.UseSound = SoundID.Item5;
			Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(gold: 3));
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (type == ProjectileID.WoodenArrowFriendly) {
				type = ModContent.ProjectileType<SpiritArrow>();
			}
		}
	}
}
