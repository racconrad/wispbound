using Wispbound.Common.Vfx.Rays;
using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Sky;

// Horizontal wave with a shared 184-pixel rest. ai[0]: palette, ai[1]: direction, ai[2]: age.
public sealed class ChoirWave : ModProjectile
{
    public const float HalfSpan = 450f;
    public const float GapHalf = 92f;
    public const int Hold = 48;
    private bool Ready => Projectile.ai[2] >= Hold;
    public override string Texture => "Terraria/Images/Projectile_14";
    public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1000;
    public override void SetDefaults() {
        Projectile.width = Projectile.height = 24;
        Projectile.hostile = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 150;
    }
    public override bool ShouldUpdatePosition() => Ready;
    public override bool CanHitPlayer(Player target) => Ready && !IriyEncounter.Harmless;
    public override bool? Colliding(Rectangle projectileHitbox, Rectangle targetHitbox) =>
        Ready && !IriyEncounter.Harmless && IriyScore.WaveHits(Projectile.Center.X, Projectile.Center.Y,
            targetHitbox.Left, targetHitbox.Top, targetHitbox.Width, targetHitbox.Height);

    public override void AI() {
        Projectile.ai[2]++;
        if (IriyEncounter.Harmless) { Projectile.Kill(); return; }
        Projectile.velocity = new Vector2(0f, Math.Sign(Projectile.ai[1]) * 3.5f);
        if (Ready && !Main.dedServ && (int)Projectile.ai[2] % 3 == 0) {
            float x = Main.rand.NextFloat(GapHalf + 15f, HalfSpan) * (Main.rand.NextBool() ? 1f : -1f);
            VfxArt.SpawnDust(Projectile.Center + new Vector2(x, 0f), -Projectile.velocity * 0.3f,
                DustID.TintableDustLighted, Projectile.ai[0] == 0f ? IriyVfxColors.Sun : IriyVfxColors.Moon, 0.9f);
        }
    }
    public override bool PreDraw(ref Color lightColor) {
        Vector2 p = Projectile.Center - Main.screenPosition;
        Color c = Projectile.ai[0] == 0f ? IriyVfxColors.Sun : IriyVfxColors.Moon;
        float strength = Ready ? Math.Clamp(Projectile.timeLeft / 24f, 0f, 1f) : 0.25f + Projectile.ai[2] / Hold * 0.4f;
        foreach (int side in new[] { -1, 1 }) {
            Vector2 a = p + Vector2.UnitX * side * GapHalf;
            Vector2 b = p + Vector2.UnitX * side * HalfSpan;
            if (Ready) RayVfx.Draw(Main.spriteBatch, a, b, c, 15f, strength, Projectile.ai[0] == 0f ? RayStyle.Prism : RayStyle.Shadow, Projectile.whoAmI);
            else WarnLine.Draw(Main.spriteBatch, a, b, c, strength * 2f);
            VfxArt.Mote(Main.spriteBatch, a, c, MathHelper.PiOver2, 7f, 2f, 0.8f);
            if (Ready)
                for (float x = 0f; x < HalfSpan - GapHalf; x += 44f)
                    ChoirVisuals.Crest(Main.spriteBatch, a + Vector2.UnitX * side * x, Projectile.velocity.SafeNormalize(Vector2.UnitY), Projectile.ai[0] == 0f, strength);
        }
        return false;
    }
}
