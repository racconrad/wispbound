using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Audio;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Raiju's bouncing ball lightning: drifts diagonally and ricochets off solid tiles with crackling sparks.</summary>
public partial class ThunderBall : ModProjectile
{
	public override string Texture => "Wispbound/Content/Projectiles/StaticBolt";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 24;
		Projectile.hostile = true;
		Projectile.tileCollide = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 195;
		Projectile.aiStyle = -1;
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (Projectile.velocity.X != oldVelocity.X)
			Projectile.velocity.X = -oldVelocity.X;
		if (Projectile.velocity.Y != oldVelocity.Y)
			Projectile.velocity.Y = -oldVelocity.Y;
		if (!Main.dedServ) {
			BossAudio.Play(BossAudio.RaijuSnap with { Volume = 0.5f, Pitch = 0.25f }, Projectile.Center);
			for (int i = 0; i < 6; i++)
				VfxArt.SpawnDust(Projectile.Center, Main.rand.NextVector2Circular(3.2f, 3.2f), DustID.TintableDustLighted, BossColors.Storm, 1f);
		}
		if (++Projectile.ai[0] >= 5f)
			Projectile.Kill();
		return false;
	}

	public override void AI() {
		Projectile.rotation += 0.25f;
		Lighting.AddLight(Projectile.Center, 0.5f, 0.52f, 0.22f);
		if (!Main.dedServ && Main.rand.NextBool(2)) {
			VfxArt.SpawnDust(Projectile.Center + Main.rand.NextVector2Circular(10f, 10f), -Projectile.velocity * 0.15f, DustID.TintableDustLighted, BossColors.Storm, 1.05f);
		}
	}

	public override Color? GetAlpha(Color lightColor) => BossColors.Storm;
}
