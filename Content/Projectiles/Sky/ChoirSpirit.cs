using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;
using Wispbound.Common.Vfx;
using Wispbound.Content.NPCs.Sky;

namespace Wispbound.Content.Projectiles.Sky;

// A being that steps out of the fire, circles it and sings feathers at the player.
// ai[0]: age. ai[1]: 0 sun (Alkonost acolyte) or 1 moon (Sirin acolyte). ai[2]: first angle.
public sealed class ChoirSpirit : ModProjectile
{
    public const int Life = 70, FirstShot = 24, ShotGap = 26;
    public override string Texture => "Terraria/Images/Projectile_14";

    public override void SetDefaults() {
        Projectile.width = Projectile.height = 30;
        Projectile.hostile = true;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = Life + 5;
    }

    public override bool CanHitPlayer(Player target) => false;

    public override void AI() {
        if (IriyEncounter.Harmless) { Projectile.Kill(); return; }
        if (Projectile.ai[0] == 0f) Projectile.localAI[0] = Projectile.Center.X; // the fire's centre, where it appeared
        if (Projectile.ai[0] == 0f) Projectile.localAI[1] = Projectile.Center.Y;
        Projectile.ai[0]++;
        float age = Projectile.ai[0];
        Vector2 centre = new(Projectile.localAI[0], Projectile.localAI[1]);
        float reach = 40f + Math.Min(age, 40f) * 3.2f;
        Projectile.Center = centre + (Projectile.ai[2] + age * 0.05f).ToRotationVector2() * reach;
        Projectile.velocity = Vector2.Zero;
        Color color = Projectile.ai[1] == 0f ? IriyVfxColors.Sun : IriyVfxColors.Moon;
        Lighting.AddLight(Projectile.Center, color.ToVector3() * 0.4f);
        if (!Main.dedServ && Main.GameUpdateCount % 4 == 0)
            VfxArt.SpawnDust(Projectile.Center, new Vector2(0f, 0.6f), DustID.TintableDustLighted, color, 1f);
        if (age >= FirstShot && (age - FirstShot) % ShotGap == 0 && Main.netMode != NetmodeID.MultiplayerClient) {
            Player target = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
            Vector2 aim = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY);
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, aim * 5.4f,
                ModContent.ProjectileType<ChoirFeather>(), 30, 0f, Main.myPlayer, 0f, Projectile.ai[1]);
        }
    }

    public override bool PreDraw(ref Color lightColor) {
        int type = Projectile.ai[1] == 0f ? ModContent.NPCType<AlkonostAcolyte>() : ModContent.NPCType<SirinAcolyte>();
        Main.instance.LoadNPC(type);
        Texture2D texture = TextureAssets.Npc[type].Value;
        Rectangle frame = new(0, 0, texture.Width, texture.Height / 6);
        float age = Projectile.ai[0];
        float fade = Math.Min(1f, age / 20f) * Math.Min(1f, (Life - age) / 20f);
        Player target = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
        SpriteEffects flip = target.Center.X < Projectile.Center.X ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        Vector2 p = new(MathF.Round(Projectile.Center.X - Main.screenPosition.X), MathF.Round(Projectile.Center.Y - Main.screenPosition.Y));
        Color color = Projectile.ai[1] == 0f ? IriyVfxColors.Sun : IriyVfxColors.Moon;
        float charge = age >= FirstShot ? (age - FirstShot) % ShotGap / ShotGap : 0f;
        global::Wispbound.Common.Resonance.ResonanceVisualSystem.PixelRing(Main.spriteBatch, Projectile.Center, 20f + charge * 18f, color, fade * (0.3f + charge * 0.5f));
        Main.spriteBatch.Draw(texture, p, frame, Color.White * fade, 0f, frame.Size() * 0.5f, 1f, flip, 0f);
        return false;
    }
}
