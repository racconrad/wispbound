using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Rays;

namespace Wispbound.Content.Projectiles.VanillaBoss;

/// <summary>Carries a True Eye or one of Prime's arms along a fixed path. A projectile, so every client runs the same movement over the part's own AI,
/// and only a move with damage hurts, shows its path first and strikes while it runs.</summary>
// ai[0]: part index, ai[1]: ticks held still first, ai[2]: run ticks * 1000 + total ticks; velocity is the step per tick.
public class PartMove : ModProjectile
{
	private int Wait => (int)Projectile.ai[1];
	private int Run => (int)Projectile.ai[2] / 1000;
	private int Age => (int)Projectile.localAI[0];
	private bool Running => Age > Wait && Age <= Wait + Run;

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1600;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 80;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 600;
	}

	public override bool ShouldUpdatePosition() => Running;

	public override bool? CanDamage() => Projectile.damage > 0 && Running ? null : false;

	public override void AI() {
		NPC part = Main.npc[(int)Projectile.ai[0]];
		if (!part.active || part.type is not (NPCID.MoonLordFreeEye or NPCID.PrimeSaw or NPCID.PrimeVice) || ++Projectile.localAI[0] > (int)Projectile.ai[2] % 1000) {
			Projectile.Kill();
			return;
		}
		part.Center = Projectile.Center;
		part.velocity = Vector2.Zero;
		if (Projectile.damage > 0 && Age == Wait + 1) SoundEngine.PlaySound(SoundID.ForceRoarPitched with { Pitch = 0.3f, Volume = 0.8f }, part.Center);
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Projectile.damage > 0 && Age <= Wait) {
			Vector2 from = Projectile.Center - Main.screenPosition;
			RayWarning.Draw(Main.spriteBatch, from, from + Projectile.velocity * Run, Main.npc[(int)Projectile.ai[0]].type == NPCID.MoonLordFreeEye ? new Color(110, 240, 210) : new Color(110, 200, 255), Projectile.width * 0.5f, Age / (float)Wait);
		}
		return false;
	}
}
