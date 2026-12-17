using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Prism;

// Every arrow is a vine arrow: the enemies it strikes are joined and share part of each later hit.
public class VineBow : PlaceholderItem
{
	public override void SetDefaults() {
		Item.DefaultToBow(20, 12f, true);
		Item.width = 24;
		Item.height = 40;
		Item.SetWeaponValues(62, 3f);
		Item.rare = ItemRarityID.Lime;
		Item.value = Item.sellPrice(gold: 10);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) =>
		type = ModContent.ProjectileType<VineArrow>();
}

public class VineArrow : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowFriendly;

	public override void SetDefaults() {
		Projectile.CloneDefaults(ProjectileID.WoodenArrowFriendly);
		AIType = ProjectileID.WoodenArrowFriendly;
	}

	public override void PostAI() {
		if (Projectile.timeLeft % 3 == 0) Common.Vfx.PixelFx.Spark(Projectile.Center, new Color(110, 220, 80), 0.8f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		PrismNPC vines = target.GetGlobalNPC<PrismNPC>();
		vines.Vined = PrismNPC.VineTicks;
		vines.Sync(target);
		Common.Vfx.VfxArt.DustBurst(target.Center, new Color(120, 255, 90), 6, 20f, 3f, 1f);
	}
}
