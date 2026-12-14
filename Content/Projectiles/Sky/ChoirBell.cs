using Wispbound.Common.Vfx.Rays;
using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Sky;

// A low, announced pulse; ai[0]: palette, ai[1]: hold, ai[2]: age.
public sealed class ChoirBell : ModProjectile
{
    private bool Ready => Projectile.ai[2] >= Math.Max(48f, Projectile.ai[1]);
    public override string Texture => "Terraria/Images/Projectile_14";
    public override void SetDefaults() {
        Projectile.width = 22;
        Projectile.height = 38;
        Projectile.hostile = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 165;
    }
    public override bool ShouldUpdatePosition() => Ready;
    public override bool CanHitPlayer(Player target) => Ready && !IriyEncounter.Harmless;
    public override void AI() {
        Projectile.ai[2]++;
        if (IriyEncounter.Harmless) { Projectile.Kill(); return; }
        if (Ready && !Main.dedServ && (int)Projectile.ai[2] % 4 == 0)
            VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.12f, DustID.TintableDustLighted,
                Projectile.ai[0] == 0f ? IriyVfxColors.Sun : IriyVfxColors.Moon, 1.15f);
    }
    public override bool PreDraw(ref Color lightColor) {
        Vector2 p = Projectile.Center - Main.screenPosition;
        Color c = Projectile.ai[0] == 0f ? IriyVfxColors.Sun : IriyVfxColors.Moon;
        if (!Ready) {
            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            WarnLine.Draw(Main.spriteBatch, p + new Vector2(0f, 18f), p + direction * 200f + new Vector2(0f, 18f), c, 0.7f);
            VfxArt.SoftRing(Main.spriteBatch, p, c, 18f, 2f, 0.5f, 0f, new Vector2(0.6f, 1f));
        }
        else {
            RayVfx.Draw(Main.spriteBatch, p - new Vector2(0f, 19f), p + new Vector2(0f, 19f), c, 18f, 0.85f, Projectile.ai[0] == 0f ? RayStyle.Prism : RayStyle.Shadow, Projectile.whoAmI);
            ChoirVisuals.Crest(Main.spriteBatch, p, Projectile.velocity.SafeNormalize(Vector2.UnitX), Projectile.ai[0] == 0f, 1f);
        }
        return false;
    }
}
