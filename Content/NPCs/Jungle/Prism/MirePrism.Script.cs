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
	private enum Turn : byte { Combo, Volley, Cage, Bell, Burst }
	private readonly record struct Step(int Arm, int Wait, Func<bool> Do = null, bool Lock = false);

	// After a full cycle it overheats; in the last phase the cycle ends with the all-arms burst.
	private static readonly Turn[][] Script = [
		[Turn.Combo, Turn.Volley],
		[Turn.Combo, Turn.Volley, Turn.Cage],
		[Turn.Combo, Turn.Volley, Turn.Cage, Turn.Bell, Turn.Combo, Turn.Burst],
	];

	private Step[] steps = [];
	private int step, stepStart, stepLen, count, seed;
	private bool locked;
	private Vector2 mark;

	private Step[] Steps(Turn turn) => turn switch {
		Turn.Combo => [new((int)Arm.Sword, 40, Thrust, true), new((int)Arm.Censer, 30, Bloom), new(-1, 70)],
		Turn.Volley => [new((int)Arm.Rod, 35, FirstSeed), new(-1, 0, Landed), new((int)Arm.Rod, 25, SecondSeed), new(-1, 80)],
		Turn.Cage => [new((int)Arm.Gauntlet, 45, Cage), new((int)Arm.Chalice, 35, Chalice), new(-1, 80)],
		Turn.Bell => [new((int)Arm.Bell, 50, Bells), new(-1, 100)],
		_ => [
			new(All, 60), new((int)Arm.Sword, 18, Thrust, true), new((int)Arm.Censer, 18, Bloom), new((int)Arm.Rod, 18, FirstSeed),
			new((int)Arm.Gauntlet, 18, Cage), new((int)Arm.Chalice, 18, Chalice), new((int)Arm.Bell, 18, Bells), new(-1, 50),
		],
	};

	private void Begin() {
		Turn[] turns = Script[Phase];
		steps = Steps(turns[count++ % turns.Length]);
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
		Next(count % Script[Phase].Length == 0 ? Act.Heat : Act.Idle);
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
