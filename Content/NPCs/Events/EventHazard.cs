using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Raiju's grounded lightning current: marks a 960 px strip along the floor, then discharges.</summary>
public class EventHazard : ModProjectile
{
	private const int Width = 960;
	private const int Height = 16;
	private const int Warning = 60;
	private const int Active = 12;

	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowFriendly;

	private Rectangle Area => new((int)Projectile.Center.X - Width / 2, (int)Projectile.Center.Y - Height, Width, Height);

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1200;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 2;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 180;
		Projectile.aiStyle = -1;
	}

	public override void AI() {
		if (Projectile.ai[0] > 0f) {
			Projectile.ai[0]--;
			return;
		}
		if (++Projectile.localAI[0] > Active) {
			Projectile.Kill();
			return;
		}
		if (!Main.dedServ) {
			Rectangle area = Area;
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(area), new Vector2(0f, -3f) + Main.rand.NextVector2Circular(2f, 2f),
				DustID.TintableDustLighted, BossColors.Storm, 1f, noGravity: false);
		}
	}

	public override bool CanHitPlayer(Player target) => Projectile.ai[0] <= 0f;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Area.Intersects(targetHitbox);

	public override bool PreDraw(ref Color lightColor) {
		if (Projectile.ai[0] > Warning)
			return false;
		Rectangle area = Area;
		var color = BossColors.Storm;
		float strength = Projectile.ai[0] > 0f ? 0.1f + 0.28f * (1f - Projectile.ai[0] / Warning) : 0.7f;
		Telegraph.Box(area, color * strength);
		Telegraph.Box(new Rectangle(area.X, area.Bottom - 3, area.Width, 3), color);
		return false;
	}
}
