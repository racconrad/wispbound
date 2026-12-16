using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	// Harmless projectile that carries a vanilla boss's visuals to every client: the boss gathering itself before an
	// attack, the smear of a dash, the splash of a landing. ai[0] boss, ai[1] ticks, ai[2] kind.
	public partial class BossTell : ModProjectile
	{
		public static class Kind
		{
			public const int Eye = 0, Slime = 1, Dash = 2, Splat = 3, Aim = 4, Weep = 5, Call = 6, Sprout = 7, Impact = 8, Clap = 9, Drag = 10, Glint = 11;
		}

		private static readonly Color Blood = new(235, 60, 70), Gel = new(90, 150, 255);

		private int Age => (int)Projectile.localAI[0];
		private int Ticks => (int)Projectile.ai[1];
		private int Mode => (int)Projectile.ai[2];
		private bool Blue => Mode is Kind.Slime or Kind.Splat;
		// Per projectile: clones share field initialisers, so these are made in SetDefaults.
		private Vector2[] trail;
		private float[] turn;

		public override string Texture => "Terraria/Images/Extra_98";

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 8;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 2;
			trail = new Vector2[6];
			turn = new float[6];
		}

		public override bool? CanDamage() => false;

		// Slime dust: the vanilla blue gel, tinted by colour and left half see-through.
		private static void Slime(Vector2 at, Vector2 velocity, float scale, bool falls) {
			Dust dust = Dust.NewDustPerfect(at, DustID.t_Slime, velocity, 100, new Color(60, 120, 255, 100), scale);
			dust.noGravity = !falls;
		}

		private static void Flesh(Vector2 at, Vector2 velocity, float scale) {
			Dust dust = Dust.NewDustPerfect(at, DustID.Blood, velocity, 0, default, scale);
			dust.noGravity = true;
		}

		public override void AI() {
			NPC boss = Main.npc[(int)Projectile.ai[0]];
			int age = Age;
			Projectile.localAI[0]++;
			if (age == 0) {
				Projectile.timeLeft = Ticks + 4;
				if (Mode == Kind.Splat) Projectile.Center = boss.Bottom;
			}
			if (!boss.active || age >= Ticks) {
				Projectile.Kill();
				return;
			}
			if (Mode is not (Kind.Splat or Kind.Sprout or Kind.Impact or Kind.Clap)) Projectile.Center = boss.Center;
			if (Main.dedServ || !VfxArt.Visible(Projectile.Center, 300f)) return;
			switch (Mode) {
				case Kind.Eye:
				case Kind.Slime: Gather(boss, age); break;
				case Kind.Dash: Smear(boss, age); break;
				case Kind.Splat: Splash(boss, age); break;
				case Kind.Aim: LockOn(boss, age); break;
				case Kind.Weep: Weep(boss, age); break;
				case Kind.Call: Summon(boss, age); break;
				case Kind.Sprout: Sprouting(boss, age); break;
				case Kind.Impact: Impact(age); break;
				case Kind.Clap: Clapping(age); break;
				case Kind.Drag: Dragging(age); break;
				case Kind.Glint: Glinting(boss); break;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			// Aim, Weep and Call are told by particles and motion only: no drawn glow.
			if (Mode is not (Kind.Dash or Kind.Eye or Kind.Slime)) return false;
			if (Mode == Kind.Dash) DrawGhosts();
			else if (Mode is Kind.Eye or Kind.Slime) {
				float t = Age / (float)Ticks;
				VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, Blue ? Gel : Blood, 50f + 90f * t, 0.1f + 0.4f * t);
			}
			return false;
		}

		// Copies of the boss left behind along the run, each fainter than the last.
		private void DrawGhosts() {
			NPC boss = Main.npc[(int)Projectile.ai[0]];
			Main.instance.LoadNPC(boss.type);
			Texture2D texture = TextureAssets.Npc[boss.type].Value;
			Rectangle frame = boss.frame;
			for (int i = trail.Length - 1; i >= 1; i--) {
				if (trail[i] == Vector2.Zero) continue;
				Main.spriteBatch.Draw(texture, trail[i] - Main.screenPosition, frame, new Color(Blood.R, Blood.G, Blood.B, 0) * (0.5f * (1f - i / (float)trail.Length)),
					turn[i], frame.Size() * 0.5f, boss.scale, SpriteEffects.None, 0f);
			}
		}
	}
}
