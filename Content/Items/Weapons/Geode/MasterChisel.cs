using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Geode;

namespace Wispbound.Content.Items.Weapons.Geode;

public class MasterChisel : ModItem, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Item.width = Item.height = 44;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 32;
		Item.knockBack = 4f;
		Item.useTime = Item.useAnimation = 24;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		if (player.whoAmI != Main.myPlayer)
			return;

		foreach (Projectile shot in Main.ActiveProjectiles) {
			if (shot.owner == player.whoAmI && shot.ModProjectile is ChiselFacets facets && facets.IsCarving(target)) {
				facets.Carve(player.GetWeaponDamage(Item));
				return;
			}
		}

		if (!target.active || target.life <= 0)
			return;

		Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, Vector2.Zero, ModContent.ProjectileType<ChiselFacets>(),
			0, 0f, player.whoAmI, target.whoAmI, target.netID, 1f);
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<PrismShard>(12)
		.AddIngredient(ItemID.BeeWax, 5).AddTile(TileID.Anvils).Register();
}
