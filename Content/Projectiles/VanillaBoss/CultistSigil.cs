using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss;

// The Cultist's pentagrams. ai[0] spell, ai[1] ticks, ai[2] mode: the boss it follows plus one, a trap around the
// player that holds an illusion of him and bursts, or a harmless gate a spell comes through.
public partial class CultistSigil : ModProjectile
{
	public enum Spell { Fire, Ice, Storm, Illusion }

	public const int Trap = 0, Gate = -1;
	public const float SelfRadius = 120f;
	private const int TrapRadius = 80, GateRadius = 52, Burst = 18;

	private int Kind => (int)Projectile.ai[0];
	private int Ticks => (int)Projectile.ai[1];
	private int Mode => (int)Projectile.ai[2];
	private int Age => (int)Projectile.localAI[0];
	private bool Bursting => Mode == Trap && Age > Ticks;
	private float Radius => Mode == Trap ? TrapRadius : Mode == Gate ? GateRadius : SelfRadius;
	private Color Tone => Signs[Kind].Color;

	public override string Texture => "Terraria/Images/Extra_98";

	// A point of the star: the same for the drawing and for what is fired from it.
	public static Vector2 Point(Vector2 centre, int age, int i, float radius) =>
		centre + (age * 0.02f + i * MathHelper.TwoPi / 5f - MathHelper.PiOver2).ToRotationVector2() * radius;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 600;
	}

	public override bool ShouldUpdatePosition() => false;

	public override bool? CanDamage() => Bursting ? null : false;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
		Projectile.Center.DistanceSQ(Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight())) <= TrapRadius * TrapRadius;

	public override void AI() {
		Projectile.localAI[0]++;
		if (Mode > Trap) {
			NPC boss = Main.npc[Mode - 1];
			if (!boss.active || Age > Ticks) {
				Projectile.Kill();
				return;
			}
			Projectile.Center = boss.Center;
		}
		else if (Age > Ticks + Burst) {
			Projectile.Kill();
			return;
		}
		if (Main.dedServ) return;
		if (Age == 1) {
			SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.4f + Kind * 0.2f }, Projectile.Center);
			new RingParticle(Projectile.Center, Tone, Radius * 2f, Radius, 20).Emit();
		}
		if (Bursting && Age == Ticks + 1) Erupt();
		if (Age < Ticks && Age % 2 == 0) {
			Vector2 way = Main.rand.NextVector2CircularEdge(1f, 1f);
			new SparkParticle(Projectile.Center + way * Radius * 1.6f, -way * 3.5f, Tone, 0.9f, 24, 1f).Emit();
		}
		Lighting.AddLight(Projectile.Center, Tone.ToVector3() * 0.8f);
		PixelLayer.Submit((batch, _) => Seal(batch));
	}

	private void Erupt() {
		SoundEngine.PlaySound(SoundID.Item74, Projectile.Center);
		SoundEngine.PlaySound(SoundID.Item117 with { Volume = 0.5f }, Projectile.Center);
		ColumnParticle.Spawn(Projectile.Center + new Vector2(0f, TrapRadius * 0.6f), Tone, 48f, Burst + 14);
		new GlowParticle(Projectile.Center, Vector2.Zero, Color.White, 2.4f, 14).Emit();
		new RingParticle(Projectile.Center, Color.White, 10f, TrapRadius, 12).Emit();
		new RingParticle(Projectile.Center, Tone, 10f, TrapRadius * 1.8f, 24).Emit();
		for (int i = 0; i < 36; i++)
			new ShardParticle(Projectile.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 10f), i % 3 == 0 ? Color.White : Tone,
				Main.rand.NextFloat(0.6f, 1.2f), 40, 0.94f, 0.12f).Emit();
		VfxShake.At(Projectile.Center, 4f, 0.3f, 900f);
	}
}
