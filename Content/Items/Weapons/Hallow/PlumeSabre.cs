using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Hallow;

namespace Wispbound.Content.Items.Weapons.Hallow;

public class PlumeSabre : ModItem, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Item.width = Item.height = 48;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 44;
		Item.knockBack = 5.5f;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<PlumeSlash>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 2, silver: 50);
	}

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
		FallenFeather.DropFromPlayer(player, target.Center, FallenFeather.StyleMelee, player.GetWeaponDamage(Item), Item.knockBack);

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.SoulofLight, 8)
		.AddIngredient(ItemID.CrystalShard, 10)
		.AddIngredient(ItemID.PixieDust, 8)
		.AddTile(TileID.Anvils)
		.Register();
}
