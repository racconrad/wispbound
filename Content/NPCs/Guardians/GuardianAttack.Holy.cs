using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.NPCs.Guardians;

// Blessed light, the element only the threshold keeper wields.
public partial class GuardianAttack
{
	private void FallLikeFeather(Vector2 toPlayer, float wave) =>
		NPC.velocity = Vector2.Lerp(NPC.velocity,
			new Vector2(wave * 3f + toPlayer.X * 0.6f, 1.5f + Math.Abs(MathF.Cos(Age * 0.07f))), 0.05f);

	// Drifts close, then opens into a wide halo of light.
	private void Swell(Vector2 toPlayer) {
		if (Age < 100) {
			NPC.velocity = Vector2.Lerp(NPC.velocity, toPlayer * 1.6f, 0.03f);
			return;
		}
		NPC.velocity *= 0.85f;
		NPC.dontTakeDamage = true;
		int size = Math.Min(120, 26 + (Age - 100) * 5);
		Vector2 center = NPC.Center;
		NPC.width = NPC.height = size;
		NPC.Center = center;
	}

	// Hangs in place until its turn, then flies straight.
	private void Launch(Vector2 toPlayer) {
		if (Age != 30 + (int)NPC.ai[2] * 22 || Main.netMode == NetmodeID.MultiplayerClient) return;
		NPC.velocity = toPlayer * 8f;
		NPC.netUpdate = true;
	}

	// Thrown out in a curl, then called home through wherever the player now stands.
	private void GoAndReturn() {
		if (Age < 55) {
			NPC.velocity = NPC.velocity.RotatedBy(0.035f) * 0.985f;
			return;
		}
		NPC keeper = Main.npc[(int)NPC.ai[1]];
		NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(keeper.Center) * 8f, 0.05f);
		if (NPC.DistanceSQ(keeper.Center) < 30f * 30f) NPC.localAI[0] = Span + 1;
	}
}
