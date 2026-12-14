using Wispbound.Common.Audio;
using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.Projectiles.Sky;

// ai[0]: announced hold, ai[1]: solar/lunar palette, ai[2]: synchronized age.
// Once released it bursts forward, bends toward the nearest player for half a second and then speeds up, so a
// pattern still reaches a player who keeps moving.
public sealed class ChoirFeather : ModProjectile
{
    public const int MinHold = 20;
    private const int Seek = 20;
    private const float Turn = 0.025f, Burst = 1.35f, Accel = 1.02f, TopSpeed = 11f;
    private float Hold => Math.Max(MinHold, Projectile.ai[0]);
    private bool Ready => Projectile.ai[2] >= Hold;
    private bool Solar => Projectile.ai[1] == 0f;
    public override string Texture => "Terraria/Images/Projectile_14";

    public override void SetDefaults() {
        Projectile.width = Projectile.height = 14;
        Projectile.hostile = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 300;
    }

    public override bool ShouldUpdatePosition() => Ready;
    public override bool CanHitPlayer(Player target) => Ready && !IriyEncounter.Harmless;

    public override void AI() {
        Projectile.ai[2]++;
        if (IriyEncounter.Harmless) { Projectile.Kill(); return; }
        float age = Projectile.ai[2] - Hold;
        if ((int)Projectile.ai[2] == 1) BossAudio.Play(BossAudio.WarnTick, Projectile.Center);
        if ((int)age == 0) {
            Projectile.velocity *= Burst;
            Projectile.netUpdate = true;
            BossAudio.Play(BossAudio.FeatherSwish, Projectile.Center);
            if (!Main.dedServ)
                for (int i = 0; i < 4; i++)
                    new GlowParticle(Projectile.Center, Projectile.velocity.RotatedByRandom(0.6f) * 0.3f, Solar ? IriyVfxColors.Sun : IriyVfxColors.Moon, 0.5f, 16).Emit();
        }
        if (Ready) {
            if (age < Seek) {
                Player prey = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                float want = (prey.Center - Projectile.Center).ToRotation(), now = Projectile.velocity.ToRotation();
                Projectile.velocity = Projectile.velocity.RotatedBy(Math.Clamp(MathHelper.WrapAngle(want - now), -Turn, Turn));
            }
            else if (Projectile.velocity.Length() < TopSpeed) Projectile.velocity *= Accel;
        }
        Projectile.rotation = Projectile.velocity.ToRotation();
        if (Ready && !Main.dedServ && (int)Projectile.ai[2] % 2 == 0)
            new GlowParticle(Projectile.Center, -Projectile.velocity * 0.1f, Solar ? IriyVfxColors.Sun : IriyVfxColors.Moon, 0.3f, 14).Emit();
    }

    public override bool PreDraw(ref Color lightColor) {
        Vector2 p = Projectile.Center - Main.screenPosition;
        Color c = Solar ? IriyVfxColors.Sun : IriyVfxColors.Moon;
        Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitY);
        if (!Ready) {
            float progress = Math.Clamp(Projectile.ai[2] / Hold, 0f, 1f);
            VfxArt.Mote(Main.spriteBatch, p, c, Projectile.rotation, 8f + 4f * progress, 2f, 0.5f + 0.5f * progress);
        }
        else ChoirVisuals.Feather(Main.spriteBatch, p, dir, Solar, Projectile.ai[2]);
        return false;
    }
}

internal static class IriyVfxColors
{
    public static readonly Color Sun = BossColors.Alkonost;
    public static readonly Color Moon = BossColors.Sirin;
}
