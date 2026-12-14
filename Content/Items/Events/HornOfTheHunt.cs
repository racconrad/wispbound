using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Events;

public class HornOfTheHunt : ModItem, IMarkSource
{
	private const float Lead = 520f;

	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Item.width = Item.height = 36;
		Item.DamageType = DamageClass.Magic;
		Item.mana = 14;
		Item.damage = 54;
		Item.knockBack = 5f;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.UseSound = SoundID.Item35;
		Item.autoReuse = true;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<PhantomRider>();
		Item.shootSpeed = 16f;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 5);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		int direction = velocity.X >= 0f ? 1 : -1;
		var from = new Vector2(player.Center.X - direction * Lead, Main.MouseWorld.Y);
		Projectile.NewProjectile(source, from, new Vector2(direction * Item.shootSpeed, 0f), type, damage, knockback,
			player.whoAmI);
		return false;
	}
}
