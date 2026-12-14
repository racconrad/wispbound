using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Abyss;

// Both pauldrons share the Haunt move: they step out to either side of the player and shake ghosts loose.
public abstract class SovereignShoulder : SovereignPiece
{
	protected abstract int Side { get; }

	protected override void Perform(HollowSovereign master, Player player) {
		Step step = master.CurrentStep;
		if (player == null || step.Body != Move.Haunt) {
			Idle(master);
			// The shoulder on the side of a striking piece lifts, as if bracing for it.
			if (step.Hand != Move.Rest || step.Sword != Move.Rest) {
				goal += new Vector2(Side * 8f, -12f);
				drawRot = Utils.AngleLerp(drawRot, Side * 0.1f, 0.1f);
			}
			return;
		}
		Haunt(master, player, step);
	}

	private void Haunt(HollowSovereign master, Player player, Step step) {
		int t = master.StepTimer;
		float u = t / (float)step.Ticks;
		float ramp = Math.Clamp(u / 0.2f, 0f, 1f) * Math.Clamp((1f - u) / 0.12f, 0f, 1f);
		Vector2 station = player.Center + new Vector2(Side * 400f, -160f + 16f * MathF.Sin(t * 0.06f + Side));
		goal = Vector2.Lerp(Rest(master), station, ramp);
		follow = 0.07f;
		smooth = 0.12f;
		drawRot = Utils.AngleLerp(drawRot, -Side * 0.35f * ramp, 0.08f);
		for (int shot = 0; shot < SovereignRules.HauntShots; shot++) {
			// The pauldrons take turns: left on even shots, right on odd.
			if (shot % 2 != (Side > 0 ? 1 : 0))
				continue;
			int at = SovereignRules.HauntTick(step.Ticks, shot);
			if (t >= at - 30 && t < at) {
				pop = (t - (at - 30)) * 0.004f;
				if (t % 4 == 0)
					SovereignFx.Gather(NPC.Center, 40f, SovereignFx.Pale);
			}
			if (t != at)
				continue;
			SovereignAttacks.Specters(master.NPC, NPC.Center, 2, 44);
			SovereignSignature.Burst(Kind, NPC.Center, 1.2f);
			pop = 0.12f;
			if (!Main.dedServ)
				BossAudio.Play(BossAudio.SovereignShot, NPC.Center);
		}
	}
}

public class SovereignShoulderL : SovereignShoulder
{
	internal override PieceKind Kind => PieceKind.ShoulderL;
	protected override int BaseLife => 600;
	protected override Point Size => new(70, 76);
	protected override Vector2 Anchor => new(-62f, -20f);
	protected override int GoreType => ModContent.GoreType<SovereignShoulderLGore>();
	protected override Vector2 FormFrom => new(-300f, -60f);
	protected override float FormSpin => -0.9f;
	protected override int Side => -1;
}

public class SovereignShoulderR : SovereignShoulder
{
	internal override PieceKind Kind => PieceKind.ShoulderR;
	protected override int BaseLife => 600;
	protected override Point Size => new(70, 76);
	protected override Vector2 Anchor => new(60f, -20f);
	protected override int GoreType => ModContent.GoreType<SovereignShoulderRGore>();
	protected override Vector2 FormFrom => new(300f, -60f);
	protected override float FormSpin => 0.9f;
	protected override int Side => 1;
}

public class SovereignSkirt : SovereignPiece
{
	internal override PieceKind Kind => PieceKind.Skirt;
	protected override int BaseLife => 900;
	protected override Point Size => new(80, 100);
	protected override Vector2 Anchor => new(0f, 93f);
	protected override int GoreType => ModContent.GoreType<SovereignSkirtGore>();
	protected override Vector2 FormFrom => new(0f, 300f);

	// The skirt trails the chest like heavy cloth: it lags behind and swings against the motion.
	protected override void Perform(HollowSovereign master, Player player) {
		Idle(master, 0.06f);
		smooth = 0.12f;
		drawRot = Utils.AngleLerp(drawRot, master.Tilt * 0.4f - master.NPC.velocity.X * 0.025f, 0.08f);
	}
}
