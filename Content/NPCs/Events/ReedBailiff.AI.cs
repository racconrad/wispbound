using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Audio;

namespace Wispbound.Content.NPCs.Events;

public partial class ReedBailiff
{
	protected override void Act(Player target) {
		if (State == Stride) {
			Wade(target);
			if (Timer >= (SecondPhase ? 105 : 140)) {
				int next = (cycleStep++ % 3) switch {
					0 => SluiceTide,
					1 => Seizure,
					_ => Millstones,
				};
				Enter(next);
			}
			return;
		}

		NPC.noTileCollide = NPC.noGravity = Collision.SolidCollision(NPC.position, NPC.width, NPC.height);
		NPC.velocity *= new Vector2(0.8f, NPC.noGravity ? 0.8f : 1f);
		Face(target.Center.X);
		if (State == SluiceTide)
			SurgeTide(target);
		else if (State == Seizure)
			CastNet(target);
		else
			RollMillstones(target);
	}

	// Heavy grounded wading stride; only drifts through terrain if completely cut off.
	private void Wade(Player target) {
		Vector2 to = target.Center - NPC.Center;
		bool adrift = Math.Abs(to.X) > 600f || Math.Abs(to.Y) > 160f
			|| Collision.SolidCollision(NPC.position, NPC.width, NPC.height);
		NPC.noTileCollide = NPC.noGravity = adrift;
		if (adrift) {
			NPC.velocity = Vector2.Lerp(NPC.velocity, to.SafeNormalize(Vector2.Zero) * 4f, 0.05f);
			Face(target.Center.X);
			return;
		}

		if (NPC.velocity.Y == 0f)
			NPC.velocity.X *= 0.85f;
		if (Timer % 38 == 20 && NPC.velocity.Y == 0f) {
			Face(target.Center.X);
			NPC.velocity = new Vector2(NPC.direction * (SecondPhase ? 5.2f : 4.5f), -5.2f);
			BossAudio.Play(BossAudio.ReedBailiffSplash, NPC.Bottom);
		}
	}
}
