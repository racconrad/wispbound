using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Boss.Mire;

namespace Wispbound.Content.NPCs.Jungle.Prism;

// The fight is a fixed script of turns; each turn is steps of telegraph (Wait ticks, the arm glows), action (Do), then the next step.
public partial class MirePrism
{
	private enum Turn : byte { Spit, Spores, Drop, Ring }
	private readonly record struct Step(int Arm, int Wait, Func<bool> Do = null, bool Lock = false);

	// The decoy crystal: four plain attacks, then it overheats. The real fight is the swarm below.
	private static readonly Turn[] Decoy = [Turn.Spit, Turn.Spores, Turn.Drop, Turn.Ring];

	private Step[] steps = [];
	private int step, stepStart, stepLen, count, seed;
	private bool locked;
	private Vector2 mark;

	private Step[] Steps(Turn turn) => turn switch {
		Turn.Spit => [new(-1, 40, FirstSeed), new(-1, 0, Landed), new(-1, 25, SecondSeed), new(-1, 80)],
		Turn.Spores => [new(-1, 45, Bloom, true), new(-1, 80)],
		Turn.Drop => [new(-1, 45, Chalice, true), new(-1, 80)],
		_ => [new(-1, 50, Bells), new(-1, 90)],
	};

	private void Begin() {
		if (Phase > 0) {
			count++;
			Next(Act.Swarm);
			return;
		}
		steps = Steps(Decoy[count++ % Decoy.Length]);
		Next(Act.Wind);
		Enter(0);
	}

	private void Enter(int index) {
		step = index;
		stepStart = (int)Timer;
		stepLen = steps[index].Wait;
		NPC.ai[2] = steps[index].Arm;
		if (steps[index].Lock) (mark, locked) = (Target.Center, true);
		NPC.netUpdate = true;
	}

	private void Run() {
		Step now = steps[step];
		if (Timer - stepStart < now.Wait || now.Do != null && !now.Do()) return;
		if (step + 1 < steps.Length) {
			Enter(step + 1);
			return;
		}
		locked = false;
		Next(count % Decoy.Length == 0 ? Act.Heat : Act.Idle);
	}

	// The swarm: every arm repeats its own attack on its own beat, glowing for TellTicks before each one. The beats are a
	// pure function of the timer so clients draw the tells without being sent them.
	private static readonly int[] Cadence = [110, 160, 190, 300, 130, 260], First = [60, 85, 110, 135, 160, 185];
	private const int TellTicks = 28, CrystalCadence = 170;
	private int shot;
	private bool Hard => Phase == 2;

	private int Every(int arm) => (int)(Cadence[arm] * (Hard ? 0.7f : 1f) * (Wild ? 0.85f : 1f));
	private bool Firing(int arm, int t) => t >= First[arm] && (t - First[arm]) % Every(arm) == 0;
	private bool Telling(int arm) {
		int t = (int)Timer, wait = t < First[arm] ? First[arm] - t : Every(arm) - (t - First[arm]) % Every(arm);
		return wait <= TellTicks;
	}

	private void Swarm() {
		int t = (int)Timer;
		for (int arm = 0; arm < 6; arm++)
			if (Firing(arm, t)) Fire(arm);
		// Only the last phase has the crystal attacking too.
		if (Hard && t >= 90 && (t - 90) % CrystalCadence == 0) Crystal();
	}

	private void Fire(int arm) {
		mark = Target.Center + Target.velocity * 12f;
		locked = false;
		float side = Main.rand.NextBool() ? 1f : -1f;
		switch ((Arm)arm) {
			case Arm.Sword:
				Thrust();
				if (Hard) Spawn<MireBlade>(NPC.Center, Vector2.Zero, 70, mark.X + side * 170f, mark.Y);
				break;
			case Arm.Censer:
				Bloom();
				if (Hard)
					for (int i = 0; i < 10; i++)
						Spawn<SporeBloom>(mark + (count * 0.4f + 0.3f + i * MathHelper.TwoPi / 10f).ToRotationVector2() * 320f, Vector2.Zero, 55);
				break;
			case Arm.Rod:
				FirstSeed();
				if (Hard) Spawn<CrystalSeed>(NPC.Center, MireMath.Lob(NPC.Center, mark + new Vector2(side * 260f, 0f), 11f, 0.3f), 60);
				break;
			case Arm.Gauntlet:
				Cage();
				locked = false;
				break;
			case Arm.Chalice:
				Chalice();
				if (Hard) {
					mark += new Vector2(side * 230f, 0f);
					Chalice();
				}
				break;
			default:
				Bells();
				break;
		}
	}

	private void Crystal() {
		mark = Target.Center;
		switch (shot++ % 4) {
			case 0: FirstSeed(); break;
			case 1: Bloom(); break;
			case 2: Chalice(); break;
			default: Bells(); break;
		}
	}

	private int Hit(int effective) => (int)(effective / 2 * (Wild ? 1.2f : 1f));

	private int Spawn<T>(Vector2 at, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f) where T : ModProjectile =>
		Projectile.NewProjectile(NPC.GetSource_FromAI(), at, velocity, ModContent.ProjectileType<T>(), Hit(damage), 0f, Main.myPlayer, ai0, ai1);

	// Sword: thrusts at where the player stood and the body lunges after it.
	private bool Thrust() {
		Spawn<MireBlade>(NPC.Center, Vector2.Zero, 70, mark.X, mark.Y);
		NPC.velocity += (mark - NPC.Center).SafeNormalize(Vector2.Zero) * 5f;
		return true;
	}

	// Censer: a ring of spore blooms around the impact; the middle and the outside stay safe.
	private bool Bloom() {
		for (int i = 0; i < 7; i++)
			Spawn<SporeBloom>(mark + (count * 0.4f + i * MathHelper.TwoPi / 7f).ToRotationVector2() * 190f, Vector2.Zero, 55);
		return true;
	}

	private bool FirstSeed() {
		seed = Spawn<CrystalSeed>(NPC.Center, MireMath.Lob(NPC.Center, Target.Center, 11f, 0.3f), 60);
		return true;
	}

	// Waits for the first seed to stick, then marks the spot for the second one.
	private bool Landed() {
		Projectile first = Main.projectile[seed];
		bool alive = first.active && first.type == ModContent.ProjectileType<CrystalSeed>();
		if (alive) mark = first.Center;
		if (alive && first.ai[0] != 1f && Timer - stepStart < 120) return false;
		locked = true;
		return true;
	}

	private bool SecondSeed() {
		Spawn<CrystalSeed>(NPC.Center, MireMath.Lob(NPC.Center, mark, 11f, 0.3f), 60);
		return true;
	}

	// Gauntlet: the cage closes on the player; the chalice then aims at the way out.
	private bool Cage() {
		float gap = Main.rand.NextFloat(-MathHelper.Pi, MathHelper.Pi);
		Spawn<RootCage>(Target.Center, Vector2.Zero, 65, 0f, gap);
		(mark, locked) = (Target.Center + gap.ToRotationVector2() * 190f, true);
		return true;
	}

	private bool Chalice() {
		Vector2 floor = MireMath.Floor(mark);
		Spawn<MireDrop>(floor - new Vector2(0f, MireMath.Headroom(floor, 420f)), Vector2.Zero, 45, floor.X, floor.Y);
		return true;
	}

	// Bell: two rings, their gaps turning opposite ways.
	private bool Bells() {
		float gap = Main.rand.NextFloat(-MathHelper.Pi, MathHelper.Pi);
		Spawn<BellRing>(Target.Center, Vector2.Zero, 60, 0f, gap);
		Spawn<BellRingBack>(Target.Center, Vector2.Zero, 60, 30f, gap + MathHelper.Pi);
		return true;
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write(count);
		writer.Write(locked);
		writer.Write(mark.X);
		writer.Write(mark.Y);
		writer.Write(stepStart);
		writer.Write(stepLen);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		count = reader.ReadInt32();
		locked = reader.ReadBoolean();
		mark = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		stepStart = reader.ReadInt32();
		stepLen = reader.ReadInt32();
	}
}
