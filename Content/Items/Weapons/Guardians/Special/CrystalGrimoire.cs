using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Prism;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons.Guardians.Special;

// Hold to gather shards around you, one for every quarter second; let go and they fly at the cursor.
public class CrystalGrimoire : PlaceholderItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 30;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 44;
		Item.mana = 6;
		Item.knockBack = 2f;
		Item.useTime = Item.useAnimation = 20;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.channel = true;
		Item.noMelee = true;
		Item.noUseGraphic = true;
		Item.shoot = ModContent.ProjectileType<GrimoireFocus>();
		Item.shootSpeed = 0f;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 8);
	}

	public override void AddRecipes() => Core.Forge<CrystalCore>(this, ItemID.SoulofSight).Register();
}

public class GrimoireFocus : ModProjectile
{
	private const int Per = 15, Most = 8;
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 2;
	}

	// The gathered shards turn round the owner, points outward.
	public override bool PreDraw(ref Color lightColor) {
		int shards = System.Math.Min((int)(Projectile.ai[0] / Per), Most);
		Texture2D tex = PixelFx.Proj(ProjectileID.CrystalShard);
		Rectangle frame = PixelFx.ProjFrame(ProjectileID.CrystalShard, tex, 0);
		for (int i = 0; i < shards; i++) {
			float angle = Projectile.ai[0] * 0.06f + i * MathHelper.TwoPi / Most;
			Vector2 at = Projectile.Center - Main.screenPosition + angle.ToRotationVector2() * 52f;
			PixelFx.Underglow(Main.spriteBatch, at, new Color(255, 150, 230), 7f, 0.3f);
			Main.EntitySpriteDraw(tex, at, frame, Color.White, angle + MathHelper.PiOver2, frame.Size() / 2f, 1f, SpriteEffects.None);
		}
		return false;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		Projectile.Center = owner.Center;
		int shards = System.Math.Min((int)(Projectile.ai[0]++ / Per), Most);
		if (Projectile.ai[0] % 8 == 0 && shards > 0)
			PixelFx.Spark(owner.Center + (Projectile.ai[0] * 0.06f + Main.rand.Next(shards) * MathHelper.TwoPi / Most).ToRotationVector2() * 52f, new Color(255, 150, 230), 0.9f);
		if (owner.channel && !owner.dead) {
			Projectile.timeLeft = 2;
			owner.itemTime = owner.itemAnimation = 2;
			return;
		}
		if (Projectile.owner == Main.myPlayer)
			for (int i = 0; i < shards; i++)
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.Center, (Main.MouseWorld - owner.Center).SafeNormalize(Vector2.UnitX).RotatedBy((i - (shards - 1) / 2f) * 0.1f) * 14f,
					ModContent.ProjectileType<SeekerBolt>(), Projectile.damage, 2f, Projectile.owner, 2f, 0f);
		Projectile.Kill();
	}
}
