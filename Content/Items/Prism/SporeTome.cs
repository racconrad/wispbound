using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Prism;

// Hold to swell a spore lantern beside you; let go and it bursts into a cloud that lingers.
public class SporeTome : PlaceholderItem
{
	protected override int Look => ItemID.SpellTome;

	public override void SetDefaults() {
		Item.width = Item.height = 32;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 70;
		Item.mana = 14;
		Item.knockBack = 2f;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.channel = true;
		Item.noMelee = true;
		Item.noUseGraphic = true;
		Item.shoot = ModContent.ProjectileType<SporeLantern>();
		Item.shootSpeed = 0f;
		Item.rare = ItemRarityID.Lime;
		Item.value = Item.sellPrice(gold: 10);
	}
}

public class SporeLantern : ModProjectile
{
	private const int Full = 150;
	private static readonly Color Cloud = new(60, 230, 210);
	public override string Texture => "Terraria/Images/Item_" + ItemID.SporeSac;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.friendly = false;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 2;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		Projectile.Center = owner.Center + new Vector2(owner.direction * 34f, -34f);
		Projectile.rotation = System.MathF.Sin(Projectile.ai[0] * 0.1f) * 0.2f;
		float charge = MathHelper.Min(Projectile.ai[0]++ / Full, 1f);
		if (Projectile.ai[0] % 6 == 0) VfxArt.SpawnDust(Projectile.Center + Main.rand.NextVector2CircularEdge(10f + 26f * charge, 10f + 26f * charge), Vector2.Zero, DustID.TintableDustLighted, Cloud, 1f);
		if (owner.channel && !owner.dead && charge < 1f) {
			Projectile.timeLeft = 2;
			owner.itemTime = owner.itemAnimation = 2;
			return;
		}
		if (Projectile.owner == Main.myPlayer) {
			Projectile cloud = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<SporeCloud>(),
				(int)(Projectile.damage * (1f + 2f * charge)), 1f, Projectile.owner);
			cloud.DamageType = DamageClass.Magic;
		}
		Projectile.Kill();
	}
}

public class SporeCloud : ModProjectile
{
	private static readonly Color Cloud = new(60, 230, 210);
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 150;
		Projectile.friendly = true;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = 240;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 20;
	}

	public override bool PreDraw(ref Color lightColor) {
		VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, Cloud, 75f, 0.7f * System.Math.Min(1f, Projectile.timeLeft / 40f));
		return false;
	}
}
