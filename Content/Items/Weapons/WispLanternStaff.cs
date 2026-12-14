using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	public class WispLanternStaff : MinionStaff
	{
		public override Mark Mark => Mark.Haunt;
		protected override int BuffType => ModContent.BuffType<WispMinionBuff>();
		protected override int MinionType => ModContent.ProjectileType<WispMinion>();

		public override void SetDefaults() {
			base.SetDefaults();
			Item.damage = 16;
			Item.knockBack = 3f;
			Item.width = 42;
			Item.height = 42;
			Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(gold: 3));
		}
	}
}
