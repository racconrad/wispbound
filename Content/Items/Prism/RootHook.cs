using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Prism;

// Letting go mid-air leaves a root under your feet for three seconds.
public class RootHook : PlaceholderItem
{
	protected override int Look => ItemID.IvyWhip;

	public override void SetDefaults() {
		Item.CloneDefaults(ItemID.AmethystHook);
		Item.shoot = ModContent.ProjectileType<RootHookHead>();
		Item.shootSpeed = 18f;
		Item.rare = ItemRarityID.Lime;
		Item.value = Item.sellPrice(gold: 6);
	}
}

public class RootHookHead : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.GemHookAmethyst;

	public override void SetStaticDefaults() => ProjectileID.Sets.SingleGrappleHook[Type] = true;

	public override void SetDefaults() => Projectile.CloneDefaults(ProjectileID.GemHookAmethyst);

	public override float GrappleRange() => 560f;

	public override void NumGrappleHooks(Player player, ref int numHooks) => numHooks = 1;

	public override void GrappleRetreatSpeed(Player player, ref float speed) => speed = 20f;

	public override void GrapplePullSpeed(Player player, ref float speed) => speed = 14f;

	public override void PostAI() => Main.player[Projectile.owner].GetModPlayer<RootPlayer>().Using = true;

	public override bool PreDrawExtras() {
		VfxArt.Line(Main.spriteBatch, Main.player[Projectile.owner].MountedCenter - Main.screenPosition, Projectile.Center - Main.screenPosition, new Color(50, 160, 60), 6f, 0.9f);
		return false;
	}
}

public class RootPlayer : ModPlayer
{
	public bool Using;
	private bool was;

	public override void PostUpdate() {
		bool now = Using && Player.grapCount > 0;
		Using = false;
		if (was && !now && !Player.dead && Player.whoAmI == Main.myPlayer && Player.velocity.Y != 0f)
			Projectile.NewProjectile(Player.GetSource_Misc("RootHook"), Player.Bottom + new Vector2(0f, 4f), Vector2.Zero, ModContent.ProjectileType<RootPlatform>(), 0, 0f, Player.whoAmI);
		was = now;
	}
}

// A platform the owner can stand on: it holds them up while their feet are on it.
public class RootPlatform : ModProjectile
{
	private const int Wide = 64;
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Wide;
		Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 180;
		Projectile.penetrate = -1;
	}

	public override void AI() {
		Player player = Main.player[Projectile.owner];
		if (Projectile.owner != Main.myPlayer || player.velocity.Y < 0f || player.controlDown) return;
		float feet = player.Bottom.Y;
		if (feet < Projectile.Top.Y - 6f || feet > Projectile.Top.Y + 14f || System.Math.Abs(player.Center.X - Projectile.Center.X) > Wide / 2f + 8f) return;
		player.position.Y = Projectile.Top.Y - player.height;
		player.velocity.Y = 0f;
		player.fallStart = (int)(player.position.Y / 16f);
	}

	public override bool PreDraw(ref Color lightColor) {
		Vector2 at = Projectile.Center - Main.screenPosition;
		VfxArt.Line(Main.spriteBatch, at - new Vector2(Wide / 2f, 0f), at + new Vector2(Wide / 2f, 0f), new Color(60, 170, 70), 7f, 0.95f * System.Math.Min(1f, Projectile.timeLeft / 30f));
		return false;
	}
}
