using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Sky;

// The shaft each sister comes down in: light for Alkonost, darkness for Sirin. ai[0] the boss, ai[1] 1 for light.
public class IriyDescent : ModProjectile
{
	private bool Solar => Projectile.ai[1] == 1f;

	public override string Texture => "Wispbound/Assets/Vfx/SoftGlow";

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 2400;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = IriyScore.OpeningTicks;
		Projectile.hide = true;
	}

	public override bool? CanDamage() => false;

	public override bool ShouldUpdatePosition() => false;

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles,
		List<int> overPlayers, List<int> overWiresUI) => behindNPCs.Add(index);

	public override void AI() {
		NPC boss = Main.npc[(int)Projectile.ai[0]];
		if (!boss.active) {
			Projectile.Kill();
			return;
		}
		Projectile.Center = boss.Center;
		if (Main.dedServ) return;
		Vector2 at = boss.Center + new Vector2(Main.rand.NextFloat(-70f, 70f), Main.rand.NextFloat(-320f, 40f));
		new SparkParticle(at, new Vector2(0f, Main.rand.NextFloat(3f, 8f)), Solar ? IriyVfxColors.Sun : IriyVfxColors.Moon, 1f, 22, 0.97f).Emit();
		if (Solar) Lighting.AddLight(boss.Center, 1.2f, 0.95f, 0.5f);
	}

	// Overlapping soft ovals climbing out of the screen, so the shaft has no edge anywhere.
	public override bool PreDraw(ref Color lightColor) {
		float fade = Math.Min(1f, (IriyScore.OpeningTicks - Projectile.timeLeft) / 15f) * Math.Min(1f, Projectile.timeLeft / 40f);
		Texture2D glow = VfxTextures.SoftGlow.Value;
		Vector2 foot = Projectile.Center - Main.screenPosition;
		for (int i = 0; i < 6; i++) {
			Vector2 at = foot - new Vector2(0f, i * 300f);
			if (Solar) {
				Oval(glow, at, 330f, IriyVfxColors.Sun with { A = 0 } * (0.45f * fade));
				Oval(glow, at, 110f, Color.White with { A = 0 } * (0.35f * fade));
			}
			else {
				Oval(glow, at, 380f, Color.Black * (0.75f * fade));
				Oval(glow, at, 90f, IriyVfxColors.Moon with { A = 0 } * (0.2f * fade));
			}
		}
		return false;
	}

	private static void Oval(Texture2D glow, Vector2 at, float width, Color color) =>
		Main.spriteBatch.Draw(glow, at, null, color, 0f, glow.Size() * 0.5f, new Vector2(width, 700f) / glow.Size(), SpriteEffects.None, 0f);
}
