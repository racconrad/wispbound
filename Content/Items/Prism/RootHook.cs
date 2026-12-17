using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Prism;

// Letting go mid-air leaves a root under your feet for three seconds.
public class RootHook : PlaceholderItem
{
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
		Vector2 from = Main.player[Projectile.owner].MountedCenter - Main.screenPosition, to = Projectile.Center - Main.screenPosition;
		PixelFx.Line(Main.spriteBatch, from, to, new Color(90, 60, 35), new Color(60, 150, 55), 1, 0f, new Color(120, 220, 80));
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

	// A root laid flat with leaf sprouts, thinning out as it fades.
	public override bool PreDraw(ref Color lightColor) {
		Vector2 at = Projectile.Center - Main.screenPosition;
		float fade = System.Math.Min(1f, Projectile.timeLeft / 30f);
		PixelFx.Line(Main.spriteBatch, at - new Vector2(Wide / 2f, 0f), at + new Vector2(Wide / 2f, 0f), new Color(90, 60, 35) * fade, new Color(60, 150, 55) * fade, 1, 0f, new Color(120, 220, 80) * fade);
		return false;
	}
}
