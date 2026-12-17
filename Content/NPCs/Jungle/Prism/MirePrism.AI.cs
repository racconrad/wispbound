using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Kit = Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Jungle.Prism;

public partial class MirePrism
{
	// Arms in the order they wake: three, then five, then six.
	internal enum Arm : byte { Sword, Censer, Rod, Gauntlet, Chalice, Bell }
	private enum Act : byte { Rise, Idle, Wind, Shatter, Heat }

	private const int RiseTicks = 90, ShatterTicks = 100, HeatTicks = 180, BurstHeatTicks = 300;
	// Winding value for "every arm".
	internal const int All = 6;
	private static readonly int[] ArmsAt = [3, 5, 6], Gaps = [100, 75, 55];

	private Act State { get => (Act)NPC.ai[0]; set => NPC.ai[0] = (float)value; }
	private ref float Timer => ref NPC.ai[1];
	internal int Winding => (int)NPC.ai[2];
	internal int Phase { get => (int)NPC.ai[3]; set => NPC.ai[3] = value; }
	private Player Target => Main.player[NPC.target];
	// Outside the jungle it is faster and hits harder.
	private bool Wild => !Target.ZoneJungle;
	private int HeatLen => Phase == 2 && count % Script[2].Length == 0 ? BurstHeatTicks : HeatTicks;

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
			(count, locked) = (0, false);
			Next(Act.Shatter);
		}
		NPC.dontTakeDamage = State is Act.Rise or Act.Shatter;
		NPC.defense = Phase == 2 ? 15 : 30;
		Move();
		Timer++;
		switch (State) {
			case Act.Rise when Timer >= RiseTicks: Next(Act.Idle); break;
			case Act.Idle when Timer >= Gaps[Phase] / (Wild ? 1.3f : 1f) && Main.netMode != NetmodeID.MultiplayerClient: Begin(); break;
			case Act.Wind when Main.netMode != NetmodeID.MultiplayerClient: Run(); break;
			case Act.Shatter: Shatter(wanted); break;
			case Act.Heat when Timer >= HeatLen: Next(Act.Idle); break;
		}
		Animate();
		Lighting.AddLight(NPC.Center, 0.3f, 0.8f, 0.5f);
	}

	private void Next(Act act) {
		State = act;
		Timer = 0;
		NPC.ai[2] = -1;
		NPC.netUpdate = true;
	}

	// It drifts to one side of the player, the side flipping every turn, and holds still while it overheats.
	private void Move() {
		int side = (State == Act.Wind ? count - 1 : count) % 2 == 0 ? 1 : -1;
		Vector2 offset = State == Act.Wind ? new Vector2(side * 260f, -200f)
			: new Vector2(side * 330f + MathF.Sin(Main.GameUpdateCount * 0.012f) * 90f, -270f);
		Vector2 want = Target.Center + offset;
		float speed = (State == Act.Heat ? 0f : State == Act.Wind ? 9f : 7f) * (Wild ? 1.4f : 1f);
		NPC.velocity = (NPC.velocity * 20f + (want - NPC.Center).SafeNormalize(Vector2.Zero) * MathHelper.Min(speed, (want - NPC.Center).Length() * 0.1f)) / 21f;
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

	public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers) => Overheated(ref modifiers);

	public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers) => Overheated(ref modifiers);

	private void Overheated(ref NPC.HitModifiers modifiers) {
		if (State == Act.Heat) modifiers.FinalDamage *= 1.25f;
	}
}
