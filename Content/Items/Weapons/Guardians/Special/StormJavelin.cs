using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Prism;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons.Guardians.Special;

// Stays where it lands and calls three strikes of lightning down on that spot.
public class StormJavelin : PlaceholderItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 40;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 78;
		Item.knockBack = 4f;
		Item.useTime = Item.useAnimation = 36;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.noMelee = true;
		Item.noUseGraphic = true;
		Item.UseSound = SoundID.Item1;
		Item.shoot = ModContent.ProjectileType<JavelinProj>();
		Item.shootSpeed = 16f;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 8);
	}

	public override void AddRecipes() => Core.Forge<StormCore>(this, ItemID.SoulofFlight).Register();
}

public class JavelinProj : ModProjectile
{
	private static readonly int[] Strikes = [40, 55, 70];
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ThunderSpear;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 200;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	// ai0: ticks since it stuck; ai1: the enemy it stuck in, plus one.
	public override void AI() {
		if (Projectile.ai[0] == 0f && Projectile.ai[1] == 0f) {
			Projectile.velocity.Y += 0.25f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			return;
		}
		Projectile.velocity = Vector2.Zero;
		if (Projectile.ai[1] > 0f && Main.npc[(int)Projectile.ai[1] - 1] is { active: true } host) Projectile.Center = host.Center;
		Projectile.ai[0]++;
		if (System.Array.IndexOf(Strikes, (int)Projectile.ai[0]) < 0) return;
		if (Projectile.owner == Main.myPlayer)
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<AreaBlast>(), Projectile.damage, 2f, Projectile.owner);
		Terraria.Audio.SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
		Bolt();
	}

	// A jagged bolt of dust from the clouds down to the spot, a dust every few pixels.
	private void Bolt() {
		float x = 0f;
		for (float y = 0f; y < 560f; y += 8f) {
			x = MathHelper.Clamp(x + Main.rand.NextFloat(-6f, 6f), -18f, 18f);
			Vector2 at = Projectile.Center + new Vector2(x, -y);
			Common.Vfx.VfxArt.SpawnDust(at, Vector2.Zero, DustID.Electric, Color.White, 1.3f, false);
			if (y % 24f == 0f) Common.Vfx.PixelFx.Spark(at, new Color(190, 220, 255), 1f);
		}
		Common.Vfx.PixelFx.Pop(Projectile.Center, new Color(190, 220, 255), 1.2f, 10);
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.ai[0] = 1f;
		Projectile.tileCollide = false;
		return false;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Projectile.ai[0] > 0f || Projectile.ai[1] > 0f) return;
		Projectile.ai[1] = target.whoAmI + 1;
		Projectile.tileCollide = false;
	}
}
