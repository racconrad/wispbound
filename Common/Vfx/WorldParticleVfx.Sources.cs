using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Systems.Sky;
using Wispbound.Common.Vfx.Rays;
using Wispbound.Content.Projectiles;
using Wispbound.Content.Projectiles.Abyss;
using Wispbound.Content.Projectiles.Geode;
using Wispbound.Content.Projectiles.Sky;
using Wispbound.Content.Projectiles.Storm;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vfx;

public sealed partial class WorldParticleVfx
{
    private readonly record struct Sample(Vector2 Position, RayStyle Family, Color Color, float Strength = 1f, float Outward = 0f, bool Fragment = true);

    private static bool Handles(Projectile p) => p.ModProjectile is
        BossLine or SovereignBeam or LensBeam or ChoirWave or ChoirBell or StormChargeNode or StormArc or PrismBounceBeam;

    private static bool ValidSpan(Vector2 start, Vector2 end) {
        Vector2 delta = end - start;
        double lengthSquared = (double)delta.X * delta.X + (double)delta.Y * delta.Y;
        return double.IsFinite(lengthSquared) && lengthSquared >= 0.0001;
    }

    private static bool TrySample(Projectile p, float along, float choice, out Sample sample) {
        sample = default;
        Vector2 point;
        switch (p.ModProjectile) {
            case BossLine line when line.ParticleReady && BossStyles.Lines.TryGetValue((int)p.ai[0], out var look) && ValidSpan(p.Center, line.ParticleEnd):
                sample = new(p.Center + (line.ParticleEnd - p.Center) * along, look.Ray, look.Color, line.ParticleStrength);
                return true;
            case SovereignBeam beam when beam.ParticleReady && ValidSpan(p.Center, beam.ParticleEnd):
                sample = new(p.Center + (beam.ParticleEnd - p.Center) * along, RayStyle.Prism, new Color(110, 240, 210), beam.ParticleStrength);
                return true;
            case LensBeam when p.ai[1] > 0f && ValidSpan(p.Center, p.Center + p.velocity * p.ai[1]):
                // ai[1] is the owner-synchronized, tile/NPC-clipped primary trace, not the nominal range.
                sample = new(p.Center + p.velocity * (p.ai[1] * along), RayStyle.Prism, Color.White, 0.85f);
                return true;
            case ChoirWave when !IriyEncounter.Harmless && p.ai[2] >= ChoirWave.Hold:
                float x = ChoirWave.GapHalf + 24f + along * (ChoirWave.HalfSpan - ChoirWave.GapHalf - 24f);
                point = p.Center + new Vector2(choice < 0.5f ? -x : x, 0f);
                sample = new(point, p.ai[0] == 0f ? RayStyle.Prism : RayStyle.Shadow,
                    p.ai[0] == 0f ? IriyVfxColors.Sun : IriyVfxColors.Moon, Math.Min(1f, p.timeLeft / 24f), choice < 0.5f ? -1f : 1f, Fragment: false);
                return true;
            case ChoirBell when !IriyEncounter.Harmless && p.ai[2] >= Math.Max(48f, p.ai[1]):
                sample = new(p.Center + new Vector2(0f, (along - 0.5f) * 38f),
                    p.ai[0] == 0f ? RayStyle.Prism : RayStyle.Shadow, p.ai[0] == 0f ? IriyVfxColors.Sun : IriyVfxColors.Moon, 0.85f);
                return true;
            case StormChargeNode when p.ai[1] > 0f && p.localAI[0] > 0f:
                sample = new(p.Center + Vector2.UnitY * (p.localAI[0] * along), RayStyle.Electric, new Color(110, 210, 255), p.ai[1] / 16f);
                return true;
            case StormArc arc:
                int index = Math.Min(arc.ParticleSegments - 1, (int)(choice * arc.ParticleSegments));
                Vector2 start = arc.ParticlePoint(index);
                sample = new(start + (arc.ParticlePoint(index + 1) - start) * along, RayStyle.Electric, BossColors.Storm, p.timeLeft / 14f);
                return true;
            case PrismBounceBeam:
                sample = new(p.Center, RayStyle.Prism, new Color(190, 225, 255));
                return true;
            default:
                return false;
        }
    }
}
