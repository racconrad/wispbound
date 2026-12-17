using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Prism;

namespace Wispbound.Content.Items.Weapons.Guardians.Special;

// A key-blade: its swing throws a slash that passes through walls.
public class RiftKey : PlaceholderItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 44;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 96;
		Item.knockBack = 5f;
		Item.useTime = Item.useAnimation = 26;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<RiftSlash>();
		Item.shootSpeed = 12f;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 10);
	}

	public override void AddRecipes() => Core.Forge<ThresholdCore>(this, ItemID.SoulofLight, 14).Register();
}

public class RiftSlash : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.LightsBane;

	public override void SetStaticDefaults() {
		ProjectileID.Sets.TrailCacheLength[Type] = 8;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 40;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = 40;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		PixelFx.Spark(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), new Color(200, 160, 255), 1.1f);
	}

	// The arc trails fading copies of itself through the walls.
	public override bool PreDraw(ref Color lightColor) {
		Texture2D tex = PixelFx.Proj(ProjectileID.LightsBane);
		Rectangle frame = PixelFx.ProjFrame(ProjectileID.LightsBane, tex, 0);
		PixelFx.Ghosts(Projectile, tex, frame, new Color(190, 140, 255), 0.7f);
		Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
		return false;
	}
}
