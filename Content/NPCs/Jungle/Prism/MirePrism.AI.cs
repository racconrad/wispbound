using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Boss.Mire;
using Kit = Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Jungle.Prism;

public partial class MirePrism
{
	// Arms in the order they wake: two, then four, then six.
	internal enum Arm : byte { Sword, Censer, Gauntlet, Rod, Chalice, Bell }
	private enum Act : byte { Rise, Idle, Wind, Shatter, Heat }

	private const int RiseTicks = 90, ShatterTicks = 100, HeatTicks = 180, Lead = 25;
	private static readonly int[] ArmsAt = [2, 4, 6], Gaps = [100, 75, 55];

	private Act State { get => (Act)NPC.ai[0]; set => NPC.ai[0] = (float)value; }
	private ref float Timer => ref NPC.ai[1];
	internal int Winding => (int)NPC.ai[2];
	internal int Phase { get => (int)NPC.ai[3]; set => NPC.ai[3] = value; }
	private int Count { get => (int)NPC.localAI[2]; set => NPC.localAI[2] = value; }
	private int last = -1, queued;
	private readonly List<(int At, Arm Arm)> queue = [];
	private Player Target => Main.player[NPC.target];
	// Outside the jungle it is faster and hits harder.
	private bool Wild => !Target.ZoneJungle;

	public override void OnSpawn(Terraria.DataStructures.IEntitySource source) => (State, NPC.ai[2]) = (Act.Rise, -1);

	public override void AI() {
		NPC.TargetClosest(false);
		if (!NPC.HasValidTarget || Target.dead) {
			NPC.velocity.Y -= 0.25f;
			NPC.EncourageDespawn(10);
			return;
		}
		int wanted = NPC.life < NPC.lifeMax * 0.3f ? 2 : NPC.life < NPC.lifeMax * 0.65f ? 1 : 0;
		if (wanted > Phase && State != Act.Shatter && Main.netMode != NetmodeID.MultiplayerClient) {
			State = Act.Shatter;
			Timer = 0;
			queue.Clear();
			NPC.netUpdate = true;
		}
		NPC.dontTakeDamage = State is Act.Rise or Act.Shatter;
		NPC.defense = Phase == 2 || State == Act.Heat ? 15 : 30;
		Hover();
		Timer++;
		switch (State) {
			case Act.Rise when Timer >= RiseTicks: Next(Act.Idle); break;
			case Act.Idle when Timer >= Gaps[Phase] / (Wild ? 1.3f : 1f) && Main.netMode != NetmodeID.MultiplayerClient: Plan(); break;
			case Act.Wind: Wind(); break;
			case Act.Shatter: Shatter(wanted); break;
			case Act.Heat when Timer >= HeatTicks: Next(Act.Idle); break;
		}
		Lighting.AddLight(NPC.Center, 0.3f, 0.8f, 0.5f);
	}

	private void Next(Act act) {
		State = act;
		Timer = 0;
		NPC.ai[2] = -1;
		NPC.netUpdate = true;
	}

	private void Hover() {
		Vector2 want = Target.Center + new Vector2(System.MathF.Sin(Main.GameUpdateCount * 0.012f) * 320f, -270f);
		float speed = (State == Act.Heat ? 0f : 7f) * (Wild ? 1.4f : 1f);
		NPC.velocity = (NPC.velocity * 20f + (want - NPC.Center).SafeNormalize(Vector2.Zero) * MathHelper.Min(speed, (want - NPC.Center).Length() * 0.1f)) / 21f;
	}

	// Two arms or one, never the one that just struck; every sixth turn of the last phase all six strike and it overheats.
	private void Plan() {
		queue.Clear();
		Count++;
		if (Phase == 2 && Count % 6 == 0) {
			for (int i = 0; i < 6; i++) queue.Add((30 * i + Lead, (Arm)i));
			queued = 1;
		}
		else {
			int pick;
			do pick = Main.rand.Next(ArmsAt[Phase]); while (pick == last);
			queue.Add((Lead, (Arm)pick));
			if (Phase > 0 && Main.rand.NextBool(2)) {
				int second;
				do second = Main.rand.Next(ArmsAt[Phase]); while (second == pick);
				queue.Add((Lead + 25, (Arm)second));
			}
			last = pick;
			queued = 0;
		}
		Next(Act.Wind);
	}

	private void Wind() {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		int arm = -1;
		for (int i = queue.Count - 1; i >= 0; i--) {
			if (queue[i].At <= Timer) {
				Fire(queue[i].Arm);
				queue.RemoveAt(i);
			}
			else if (queue[i].At - Timer <= Lead) arm = (int)queue[i].Arm;
		}
		if (arm != Winding) {
			NPC.ai[2] = arm;
			NPC.netUpdate = true;
		}
		if (queue.Count == 0) Next(queued == 1 ? Act.Heat : Act.Idle);
	}

	private void Shatter(int wanted) {
		NPC.velocity *= 0.9f;
		if (Timer == 1 && !Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item69 with { Pitch = -0.4f }, NPC.Center);
			Kit.VfxShake.BossIntro(NPC.Center);
		}
		if (!Main.dedServ && Timer % 5 == 0) Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(80f, 80f), DustID.JungleGrass, Main.rand.NextVector2Circular(4f, 4f)).noGravity = true;
		if (Timer < ShatterTicks) return;
		Phase = wanted;
		Next(Act.Idle);
	}

	private int Hit(int effective) => (int)(effective / 2 * (Wild ? 1.2f : 1f));

	private void Spawn<T>(Vector2 at, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f) where T : ModProjectile =>
		Projectile.NewProjectile(NPC.GetSource_FromAI(), at, velocity, ModContent.ProjectileType<T>(), Hit(damage), 0f, Main.myPlayer, ai0, ai1);

	private void Fire(Arm arm) {
		Vector2 at = Target.Center;
		Cue(arm);
		switch (arm) {
			case Arm.Sword: Spawn<MireBlade>(NPC.Center, Vector2.Zero, 70, at.X, at.Y); break;
			case Arm.Censer:
				for (int i = 0; i < 6; i++) Spawn<SporeBloom>(at + (i * MathHelper.TwoPi / 6f + Main.rand.NextFloat(0.4f)).ToRotationVector2() * Main.rand.NextFloat(150f, 270f), Vector2.Zero, 55);
				break;
			case Arm.Gauntlet: Spawn<RootCage>(at, Vector2.Zero, 65, 0f, Main.rand.NextFloat(-MathHelper.Pi, MathHelper.Pi)); break;
			case Arm.Rod: Spawn<CrystalSeed>(NPC.Center, (at - NPC.Center).SafeNormalize(Vector2.UnitY) * 11f, 60); break;
			case Arm.Chalice:
				Vector2 mark = MireMath.Floor(at);
				Spawn<MireDrop>(mark - new Vector2(0f, 420f), Vector2.Zero, 45, mark.X, mark.Y);
				break;
			default:
				float gap = Main.rand.NextFloat(-MathHelper.Pi, MathHelper.Pi);
				Spawn<BellRing>(at, Vector2.Zero, 60, 0f, gap);
				Spawn<BellRing>(at, Vector2.Zero, 60, 30f, gap + MathHelper.Pi);
				break;
		}
	}

	// Each arm has its own sound; the crystal takes the arm's colour.
	private void Cue(Arm arm) {
		if (Main.dedServ) return;
		SoundStyle sound = arm switch {
			Arm.Sword => SoundID.Item71, Arm.Censer => SoundID.Item9, Arm.Gauntlet => SoundID.Item69,
			Arm.Rod => SoundID.Item8, Arm.Chalice => SoundID.Item85, _ => SoundID.Item35,
		};
		SoundEngine.PlaySound(sound, NPC.Center);
		Kit.VfxShake.At(NPC.Center, 2f, 0.15f, 1600f);
	}
}
