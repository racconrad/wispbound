using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Guardians;

// Motions and tells that set the forest, the desert and the ocean apart.
public partial class GuardianAttack
{
	private const int TellTicks = 24;

	// Magic that appears away from its caster stays harmless while its ring closes.
	private bool Telegraphing => Age < TellTicks && Kind is AttackKind.Whirl or AttackKind.Devil or AttackKind.Mirage or AttackKind.Bubble;

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) => !Telegraphing;

	private void Tell(SpriteBatch batch, Vector2 at, Color tint) {
		float left = 1f - Age / (float)TellTicks;
		VfxArt.Ring(batch, at, tint, 0f, 8f + 44f * left, 0.9f);
	}

	// An ember hovers and swells, then streaks along a straight line.
	private void Dash(Vector2 toPlayer) {
		int fuse = 30 + (int)NPC.ai[2] * 10;
		if (Age < fuse) NPC.velocity *= 0.92f;
		else if (Age == fuse && Main.netMode != NetmodeID.MultiplayerClient) {
			NPC.velocity = toPlayer * 11f;
			NPC.netUpdate = true;
		}
		else NPC.velocity *= 0.992f;
	}

	// Two dust devils wind inwards around the player, half a turn apart.
	private void Spiral(Player target) {
		float angle = Age * 0.045f + (NPC.ai[2] - 1f) * MathHelper.Pi;
		float reach = Math.Max(0.2f, 1f - Age / 260f);
		Vector2 goal = target.Center + angle.ToRotationVector2() * new Vector2(360f, 180f) * reach;
		Vector2 pull = (goal - NPC.Center) * 0.12f;
		NPC.velocity = Vector2.Lerp(NPC.velocity, pull.Length() > 10f ? Vector2.Normalize(pull) * 10f : pull, 0.15f);
	}

	private void Rise() => NPC.velocity = new Vector2(MathF.Sin(Age * 0.06f + NPC.whoAmI) * 1.2f, -2.6f);

	// A rooted seed opens into leaves, so the patch is a threat that arrives late.
	private void Bloom() {
		if (NPC.ai[3] != 1f || ++NPC.localAI[1] < 70f || Main.netMode == NetmodeID.MultiplayerClient) return;
		NPC.ai[3] = 2f;
		NPC.netUpdate = true;
		for (int i = -2; i <= 2; i++)
			Spawn(Main.npc[(int)NPC.ai[1]], AttackKind.Leaf, NPC.Center, new Vector2(i * 1.6f, -3.5f));
	}
}
