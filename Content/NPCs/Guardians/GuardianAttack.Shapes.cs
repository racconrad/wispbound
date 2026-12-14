using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

// The shapes the drawing code is built from.
public partial class GuardianAttack
{
	// A plain round light, the size of its hitbox: no tail, flare or points.
	internal static void Orb(SpriteBatch batch, Vector2 at, Color tint, float radius, float alpha = 1f) {
		VfxTextures.Bloom(batch, at, tint, radius * 2.2f, 0.55f * alpha);
		VfxTextures.Bloom(batch, at, tint, radius * 1.2f, 0.9f * alpha);
		VfxTextures.Bloom(batch, at, Color.White, radius * 0.7f, 0.95f * alpha);
	}

	// A summoned jelly is a ghost of one: a violet-cyan body over a pulsing halo, a white heart and a ripple ring,
	// so it never reads as the vanilla jellyfish it is shaped like.
	private static readonly Color JellyBody = new(170, 140, 255), JellyGlow = new(140, 255, 250);

	private void SpiritJelly(SpriteBatch batch, Vector2 at) {
		float pulse = 1f + 0.15f * MathF.Sin(Age * 0.12f + NPC.whoAmI);
		VfxTextures.Bloom(batch, at, JellyBody, 40f * pulse, 0.45f);
		Vfx(batch, at, "NPC_63", JellyBody * 0.85f, 0.9f);
		Vfx(batch, at, "NPC_63", JellyGlow with { A = 0 }, 0.9f * pulse, alpha: 0.45f);
		VfxTextures.Bloom(batch, at - new Vector2(0f, 4f), Color.White, 8f * pulse, 0.8f);
		VfxArt.Ring(batch, at, JellyGlow, 0f, 14f + Age % 40 * 0.6f, 0.5f * (1f - Age % 40 / 40f));
	}

	// One of the loose bits of the element's painted sheet: leaf, drop, ember, feather.
	private void Piece(SpriteBatch batch, float rotation) =>
		Element.Pieces.Draw(batch, 0, NPC.Center, Color.White, rotation);

	// The painted ground blast, looping while the hazard stands.
	private void Eruption(SpriteBatch batch) =>
		Element.Fx.Draw(batch, (int)FxRow.Ground * 6 + Age / 5 % 4, NPC.Bottom, Color.White, groundOrigin: true);

	internal static void Swirl(SpriteBatch batch, Vector2 foot, Color tint, float time) {
		for (int ring = 0; ring < 7; ring++) {
			float width = 8f + ring * 5f, height = foot.Y - ring * 11f;
			for (int i = 0; i < 4; i++) {
				float angle = time * 1.3f + ring * 0.7f + i * MathHelper.PiOver2;
				Vector2 from = new(foot.X + MathF.Cos(angle) * width, height + MathF.Sin(angle) * width * 0.25f);
				Vector2 to = new(foot.X + MathF.Cos(angle + 0.9f) * width, height + MathF.Sin(angle + 0.9f) * width * 0.25f);
				VfxArt.Line(batch, from, to, tint, 3f, 0.75f - ring * 0.07f);
			}
		}
		VfxTextures.Bloom(batch, foot - new Vector2(0f, 30f), tint, 32f, 0.35f);
	}

	private void Reflection(SpriteBatch batch, Vector2 at) {
		NPC keeper = Main.npc[(int)NPC.ai[1]];
		int type = keeper.ModNPC is ThresholdGuardian ? keeper.type : ModContent.NPCType<DesertGuardian>();
		Main.instance.LoadNPC(type);
		Texture2D texture = TextureAssets.Npc[type].Value;
		// Sheets differ in length (hers has 30 frames), so the keeper's own frame is the one to copy.
		Rectangle frame = texture.Frame(1, Main.npcFrameCount[type], 0,
			keeper.type == type && keeper.frame.Height > 0 ? keeper.frame.Y / keeper.frame.Height : 4 + Age / 6 % 4);
		batch.Draw(texture, at, frame, FireTint * 0.5f, 0f, frame.Size() * 0.5f, 1f,
			NPC.velocity.X < 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
		for (int i = 0; i < 8; i++)
			Vfx(batch, at + (Age * 0.05f + i * MathHelper.TwoPi / 8f).ToRotationVector2() * 42f, "Extra_75", FireTint, 0.4f, alpha: 0.7f);
	}
}
