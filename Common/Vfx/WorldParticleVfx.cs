using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit.World;
using Wispbound.Common.Vfx.Rays;

namespace Wispbound.Common.Vfx;

public sealed partial class WorldParticleVfx : GlobalProjectile
{
    private const int PerTick = 16;
    private static ulong budgetTick = ulong.MaxValue;
    private static int emitted;
    private ulong lastTick = ulong.MaxValue;

    public override bool InstancePerEntity => true;
    public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;
    public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
        lateInstantiation && entity.ModProjectile?.Mod == Mod && Handles(entity);

    public override void PostAI(Projectile projectile) {
        if (Main.dedServ || Main.gameMenu || !projectile.active || !float.IsFinite(projectile.Opacity) || projectile.Opacity < 0.15f)
            return;
        ulong tick = Main.GameUpdateCount;
        if (lastTick == tick) return;
        lastTick = tick;
        if ((tick + unchecked((uint)projectile.identity)) % 4 != 0) return;
        if (budgetTick != tick) { budgetTick = tick; emitted = 0; }
        if (emitted >= PerTick) return;
        uint seed = unchecked((uint)projectile.identity * 747796405u + (uint)projectile.owner * 2891336453u + (uint)tick);
        if (!TrySample(projectile, Noise(seed), Noise(seed + 1u), out Sample sample) ||
            !float.IsFinite(sample.Strength) || sample.Strength * projectile.Opacity < 0.15f || !Visible(sample.Position)) return;
        // Spectral rays have no material debris; neutral rays have no elemental payload.
        if (sample.Family is not (RayStyle.Electric or RayStyle.Fire or RayStyle.Frost or RayStyle.Poison or RayStyle.Prism)) return;
        ParticleMaterial material = sample.Family switch {
            RayStyle.Fire => ParticleMaterial.Ember,
            RayStyle.Frost or RayStyle.Prism => ParticleMaterial.Ice,
            RayStyle.Poison => ParticleMaterial.Drop,
            _ => ParticleMaterial.Spark
        };
        Vector2 velocity = new((Noise(seed + 2u) - 0.5f) * 2.4f, -0.5f - Noise(seed + 3u) * 1.4f);
        if (sample.Outward != 0f) velocity.X = Math.Abs(velocity.X) * sample.Outward;
        new WorldParticle(sample.Position, velocity, sample.Color * Math.Clamp(sample.Strength * projectile.Opacity, 0f, 1f),
            material, 0.65f + Noise(seed + 4u) * 0.35f, 36, sample.Fragment).Emit();
        emitted++;
    }

    private static bool Visible(Vector2 p) => float.IsFinite(p.X) && float.IsFinite(p.Y) &&
        p.X >= Main.screenPosition.X - 48f && p.X <= Main.screenPosition.X + Main.screenWidth + 48f &&
        p.Y >= Main.screenPosition.Y - 48f && p.Y <= Main.screenPosition.Y + Main.screenHeight + 48f;

    private static float Noise(uint value) {
        value = unchecked((value ^ (value >> 16)) * 2246822519u);
        value = unchecked((value ^ (value >> 13)) * 3266489917u);
        return ((value ^ (value >> 16)) & 0x00ffffffu) / 16777216f;
    }
}
