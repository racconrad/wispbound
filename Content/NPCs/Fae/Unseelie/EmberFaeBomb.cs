using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Fae.Unseelie;

// A lobbed ember; where it lands a flame lingers.
public class EmberFaeBomb : ModProjectile
{
	private const float Gravity = 0.2f;
	private const int FlightTicks = 45;
	private const float MaxSpeed = 14f;

	public override string Texture => "Wispbound/Content/NPCs/Fae/Unseelie/EmberFaeTrail";

	public static Vector2 Lob(Vector2 from, Vector2 to) {
		Vector2 velocity = (to - from) / FlightTicks;
		velocity.Y -= Gravity * (FlightTicks + 1) / 2f;
		return velocity.Length() > MaxSpeed ? Vector2.Normalize(velocity) * MaxSpeed : velocity;
	}

	public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.hostile = true;
		Projectile.timeLeft = 180;
	}

	public override void AI() {
		Projectile.velocity.Y += Gravity;
		Lighting.AddLight(Projectile.Center, 0.7f, 0.32f, 0.08f);
		if (!Main.dedServ && Main.rand.NextBool(2))
			Dust.NewDustPerfect(Projectile.Center, DustID.Torch, -Projectile.velocity * 0.2f, 60, default, 1.2f).noGravity = true;
		if (++Projectile.frameCounter >= 5) {
			Projectile.frameCounter = 0;
			Projectile.frame = (Projectile.frame + 1) % 4;
		}
	}

	public override void OnKill(int timeLeft) {
		if (Projectile.owner == Main.myPlayer)
			Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero,
				ModContent.ProjectileType<EmberFaeTrail>(), Projectile.damage, 0f, Main.myPlayer);
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 120);

	public override Color? GetAlpha(Color lightColor) => Color.White;
}
