using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Dungeon;
using Wispbound.Content.Projectiles.Dungeon;

namespace Wispbound.Content.Items.Weapons.Dungeon;

public class OssuaryCleaver : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Item.width = Item.height = 48;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 27;
		Item.knockBack = 6f;
		Item.useTime = Item.useAnimation = 23;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<MarrowSlash>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(silver: 85);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		// Release a marrow shockwave whenever reassembled bone allies fight alongside you.
		if (Main.myPlayer == player.whoAmI && player.ownedProjectileCounts[ModContent.ProjectileType<ReassembledBoneAlly>()] > 0)
			Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 0.6f), knockback, player.whoAmI);
		return false;
	}

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
		BoneReassembly.Tag(target, player, ReassembledBoneAlly.StyleMelee, player.GetWeaponDamage(Item));

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.Bone, 40)
		.AddTile(TileID.Anvils)
		.Register();
}
