using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Sky;

// One echo of the Cantor's lament: a ring of pixels closes on a point and then bursts there.
// ai[0]: extra delay before the ring starts to close, so the three echoes burst one after another.
public sealed class CantorEcho : ModProjectile
{
    private const int Close = 46, Burst = 8, Radius = 52;
    private float Age => Projectile.localAI[0];
    private bool Bursting => Age >= Projectile.ai[0] + Close;
    public override string Texture => "Terraria/Images/Projectile_14";

    public override void SetDefaults() {
        Projectile.width = Projectile.height = Radius * 2;
        Projectile.hostile = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 90;
    }

    public override bool CanHitPlayer(Player target) => Bursting;

    public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
        Vector2 nearest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
        return Vector2.DistanceSquared(nearest, Projectile.Center) < Radius * Radius;
    }

    public override void AI() {
        Projectile.localAI[0]++;
        if ((int)Age == (int)(Projectile.ai[0] + Close)) {
            if (!Main.dedServ) {
                SoundEngine.PlaySound(SoundID.Item26 with { Pitch = 0.6f, Volume = 0.6f }, Projectile.Center);
                ResonanceVisualSystem.AddRing(Projectile.Center, BossColors.Sirin, Radius + 16f, pixel: true);
                for (int i = 0; i < 10; i++)
                    new SparkParticle(Projectile.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(2f, 5f), BossColors.Sirin, 0.7f, 18).Emit();
            }
        }
        if (Age >= Projectile.ai[0] + Close + Burst) Projectile.Kill();
    }

    public override bool PreDraw(ref Color lightColor) {
        if (Bursting) return false;
        float progress = Math.Clamp((Age - Projectile.ai[0]) / Close, 0f, 1f);
        // The outer ring holds still as the warning; the inner one closes on the centre.
        ResonanceVisualSystem.PixelRing(Main.spriteBatch, Projectile.Center, Radius, BossColors.Sirin, 0.35f + progress * 0.4f);
        ResonanceVisualSystem.PixelRing(Main.spriteBatch, Projectile.Center, Radius * (1f - progress) + 6f, Color.White, 0.3f + progress * 0.6f);
        return false;
    }
}
