using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;
using Wispbound.Common.Vfx;
using Wispbound.Content.NPCs.Sky;

namespace Wispbound.Content.Projectiles.Sky;

// The fire the sisters build between them while they spin. ai[0]: age. ai[1]: 1 when it ends by bursting.
public sealed class ChoirOrb : ModProjectile
{
    public const int Hold = 48, Life = 160;
    private float Radius => 16f + Math.Min(Projectile.ai[0], 150f) * 0.6f;
    private bool Ready => Projectile.ai[0] >= Hold;
    public override string Texture => "Terraria/Images/Projectile_14";

    public override void SetDefaults() {
        Projectile.width = Projectile.height = 32;
        Projectile.hostile = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = Life + 30;
        Projectile.hide = false;
    }

    public override bool CanHitPlayer(Player target) => Ready && !IriyEncounter.Harmless;

    public override bool? Colliding(Rectangle projectileHitbox, Rectangle targetHitbox) {
        if (!Ready) return false;
        Vector2 nearest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
        return Vector2.DistanceSquared(nearest, Projectile.Center) < Radius * Radius * 0.7f;
    }

    public override void AI() {
        Projectile.ai[0]++;
        if (IriyEncounter.Harmless) { Projectile.Kill(); return; }
        Projectile.velocity = Vector2.Zero;
        Lighting.AddLight(Projectile.Center, 0.9f, 0.7f, 0.5f);
        if (!Main.dedServ && Main.GameUpdateCount % 2 == 0) {
            bool gold = Main.rand.NextBool();
            Vector2 spark = Main.rand.NextVector2CircularEdge(Radius, Radius);
            VfxArt.SpawnDust(Projectile.Center + spark, -spark * 0.04f + new Vector2(-spark.Y, spark.X) * 0.02f,
                DustID.TintableDustLighted, gold ? IriyVfxColors.Sun : IriyVfxColors.Moon, 1.2f);
        }
        if (Projectile.ai[0] >= Life) {
            Projectile.ai[1] = 1f;
            Projectile.Kill();
        }
    }

    public override void OnKill(int timeLeft) {
        if (Projectile.ai[1] != 1f) return;
        IriyVfx.Release(Projectile.Center, true);
        IriyVfx.Release(Projectile.Center, false);
        if (Main.netMode == NetmodeID.MultiplayerClient) return;
        const int Count = 20;
        for (int i = 0; i < Count; i++) {
            Vector2 radial = (i * MathF.Tau / Count).ToRotationVector2();
            Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center + radial * 40f, radial * 5f,
                ModContent.ProjectileType<ChoirFeather>(), 30, 0f, Main.myPlayer, 0f, i % 2);
        }
    }

    public override bool PreDraw(ref Color lightColor) {
        float age = Projectile.ai[0], pulse = 1f + MathF.Sin(age * 0.5f) * 0.06f;
        float grow = Ready ? 1f : 0.25f + age / Hold * 0.4f;
        // Concentric pixel rings: gold outside, violet inside, a white core.
        Vector2 c = Projectile.Center;
        for (float r = Radius * pulse; r > 4f; r -= 6f) {
            float k = r / Radius;
            Color ring = k > 0.66f ? IriyVfxColors.Sun : k > 0.33f ? IriyVfxColors.Moon : Color.White;
            global::Wispbound.Common.Resonance.ResonanceVisualSystem.PixelRing(Main.spriteBatch, c, r, ring, grow * (1.1f - k * 0.5f));
        }
        return false;
    }
}
