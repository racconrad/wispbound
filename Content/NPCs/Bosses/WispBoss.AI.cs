using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.GlobalNPCs.VanillaBosses;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Content.NPCs.Bosses;

// ai[0]: ticks to the next attack, ai[1]: attacks made, ai[2]: dash ticks left, ai[3]: 1 once below half life.
public abstract partial class WispBoss
{
	protected const int DashTicks = 36, DashWindUp = 34;
	private const int AttackPose = 50, Opening = 120;
	private const float HoverSide = 300f, HoverHeight = 190f;

	private readonly List<(int Ticks, Action<Player> Run)> later = new();
	private int pose;

	protected bool Enraged => NPC.ai[3] == 1f;
	protected bool Dashing => NPC.ai[2] > 0f;

	protected abstract void Attack(Player target, int step);

	protected virtual float HoverSpeed => 10f;

	// One staged attack: run fires at the key moment; strikeTicks is how long it takes to play out.
	protected void Perform(StageAct act, int strikeTicks, Action<Player> run) {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		BossStage.Start(NPC, act, Spec.Tint, strikeTicks);
		// The boss's Interval sets its tempo: 120 plays the breathers as they are.
		NPC.ai[0] = BossStage.Breather(act, strikeTicks) * Spec.Interval / (Enraged ? 160 : 120);
		Later(BossStage.Windup, player => {
			Pose();
			NPC.netUpdate = true;
			run(player);
		});
	}

	// Drops whatever was queued, for the moments that cut an attack short.
	protected void Interrupt() {
		later.Clear();
		NPC.ai[2] = 0f;
	}

	// Steps that must aim at where the player is when they fire, not when the attack was chosen.
	protected void Later(int ticks, Action<Player> run) => later.Add((Math.Max(1, ticks), run));

	protected void Dash() {
		NPC.ai[2] = DashWindUp + DashTicks;
		BossPatternNPC.Tell(NPC, DashWindUp, 0);
		NPC.netUpdate = true;
	}

	public override void OnSpawn(Terraria.DataStructures.IEntitySource source) => NPC.ai[0] = Opening;

	public override void AI() {
		NPC.TargetClosest(false);
		Player target = Main.player[NPC.target];
		if (!NPC.HasValidTarget || target.dead || Vector2.Distance(NPC.Center, target.Center) > 5000f) {
			NPC.velocity.Y -= 0.4f;
			NPC.EncourageDespawn(60);
			return;
		}
		if (!Enraged && NPC.life < NPC.lifeMax / 2) Enrage();
		if (pose > 0) pose--;
		NPC.spriteDirection = NPC.direction = target.Center.X > NPC.Center.X ? 1 : -1;

		BossStage stage = BossStage.Of(NPC);
		if (Dashing) RunDash(target);
		else {
			Hover(target);
			stage?.Flourish(NPC);
		}
		Lighting.AddLight(NPC.Center, Spec.Tint.ToVector3() * 0.6f);
		Aura();

		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		RunLater(target);
		// The pause before the next attack only counts once the last one has played out.
		if (Dashing || BossStage.Of(NPC) != null || --NPC.ai[0] > 0f) return;
		Attack(target, (int)NPC.ai[1]++);
		NPC.netUpdate = true;
	}

	private void Hover(Player target) {
		float side = NPC.Center.X < target.Center.X ? -1f : 1f;
		float sway = (float)Math.Sin(Main.GameUpdateCount * 0.03f + NPC.whoAmI);
		Vector2 spot = target.Center + new Vector2(side * HoverSide + sway * 90f, -HoverHeight + sway * 30f);
		Vector2 wanted = (spot - NPC.Center) * 0.04f;
		float limit = HoverSpeed * (Enraged ? 1.3f : 1f);
		if (wanted.Length() > limit) wanted = Vector2.Normalize(wanted) * limit;
		NPC.velocity = Vector2.Lerp(NPC.velocity, wanted, 0.07f);
	}

	private void RunDash(Player target) {
		NPC.ai[2]--;
		if (NPC.ai[2] > DashTicks) NPC.velocity *= 0.88f;
		else if (NPC.ai[2] == DashTicks) {
			NPC.velocity = NPC.DirectionTo(target.Center + target.velocity * 12f) * (Enraged ? 22f : 18f);
			SoundEngine.PlaySound(SoundID.ForceRoar, NPC.Center);
			NPC.netUpdate = true;
		}
		else if (NPC.ai[2] < 10f) NPC.velocity *= 0.9f;
	}

	private void RunLater(Player target) {
		for (int i = 0; i < later.Count; i++) {
			(int ticks, Action<Player> run) = later[i];
			if (ticks > 1) {
				later[i] = (ticks - 1, run);
				continue;
			}
			later.RemoveAt(i--);
			run(target);
		}
	}

	private void Enrage() {
		NPC.ai[3] = 1f;
		SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
		Interrupt();
		Perform(StageAct.Shake, 20, _ => { });
		NPC.netUpdate = true;
	}

	public override void SendExtraAI(System.IO.BinaryWriter writer) => writer.Write((byte)pose);

	public override void ReceiveExtraAI(System.IO.BinaryReader reader) => pose = reader.ReadByte();

	protected void Pose() => pose = AttackPose;
}
