using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

// Every shot is a small star: a bloom of its own colour, a bright core and a tail that follows how it moves.
public partial class GuardianAttack
{
	private bool Grounded => Kind is AttackKind.Whirl or AttackKind.Devil or AttackKind.Frost or AttackKind.Steam
		|| Kind == AttackKind.Seed && NPC.ai[3] > 0f;

	private bool IsSerpent => Kind is AttackKind.WaterSerpent or AttackKind.SandSerpent or AttackKind.HolySerpent;

	private Color Bright => Color.Lerp(Tint, Color.White, 0.65f);

	private void Radiance(SpriteBatch batch, Vector2 at) {
		// Guardian magic glows softer than the Threshold's, but every piece of it breathes light.
		float radius = Math.Max(NPC.width, 18f) * (fromThreshold ? 1f : 0.7f), speed = NPC.velocity.Length();
		float pulse = 1f + 0.15f * MathF.Sin(Age * 0.35f + NPC.whoAmI);
		// It blooms into being instead of simply appearing.
		if (Age < 10) VfxTextures.Bloom(batch, at, Tint, radius * (3.4f - Age * 0.2f), 0.8f * (1f - Age / 10f));
		if (Grounded || Kind == AttackKind.Mirage) {
			VfxTextures.Bloom(batch, at, Tint, radius * 1.4f * pulse, 0.3f);
			// a slow ring of energy rolls out from the base of anything rooted
			if (Grounded) VfxArt.Ring(batch, NPC.Bottom - (NPC.Center - at), Tint, 0f, radius * (0.6f + Age % 60 / 40f), 0.35f * (1f - Age % 60 / 60f));
			return;
		}
		for (int i = 1; i <= 5 && speed > 1f; i++)
			VfxTextures.Bloom(batch, at - NPC.velocity * (i * 1.7f), Tint, radius * (1.1f - 0.15f * i), 0.34f * (1f - i / 6f));
		if (IsSerpent && NPC.ai[2] > 0f) {
			Vector2 ahead = Main.npc[(int)NPC.ai[1]].Center - (NPC.Center - at);
			VfxArt.Line(batch, at, ahead, Tint, radius * 0.9f, 0.5f);
			VfxArt.Line(batch, at, ahead, Bright, radius * 0.35f, 0.8f);
		}
		VfxTextures.Bloom(batch, at, Tint, radius * 1.9f * pulse, 0.5f);
		VfxTextures.Bloom(batch, at, Bright, radius * 0.8f * pulse, 0.55f);
		if (speed > 2.5f)
			VfxArt.Flare(batch, at, Tint, NPC.velocity.ToRotation(), new Vector2(radius * 2.2f + speed * 6f, radius * 0.7f), 0.55f);
	}
}
