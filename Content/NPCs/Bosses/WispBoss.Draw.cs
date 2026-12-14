using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Bosses;

public abstract partial class WispBoss
{
	public override void FindFrame(int frameHeight) => NPC.frame.Y = pose > 0 || Dashing ? frameHeight : 0;

	private void Aura() {
		if (Main.dedServ || !Main.rand.NextBool(Enraged ? 1 : 3)) return;
		Vector2 at = NPC.Center + Main.rand.NextVector2Circular(NPC.width * 0.7f, NPC.height * 0.7f);
		Dust dust = Dust.NewDustPerfect(at, DustID.RainbowMk2, new Vector2(0f, -1.6f), 80, Spec.Tint, Enraged ? 1.4f : 1.1f);
		dust.noGravity = true;
	}

	private void Burst(int count, float speed) {
		if (Main.dedServ) return;
		new RingParticle(NPC.Center, Spec.Tint, 20f, 260f, 30).Emit();
		for (int i = 0; i < count; i++)
			new SparkParticle(NPC.Center, Main.rand.NextVector2Circular(speed, speed), Spec.Tint, 1.2f, 34, 0.94f).Emit();
	}

	public override void HitEffect(NPC.HitInfo hit) {
		if (NPC.life <= 0) Burst(90, 16f);
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		Texture2D texture = TextureAssets.Npc[Type].Value;
		Vector2 origin = NPC.frame.Size() * 0.5f;
		// The art faces left, as vanilla sheets do.
		SpriteEffects flip = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f + NPC.whoAmI) * 6f;
		float tilt = MathHelper.Clamp(NPC.velocity.X * 0.012f, -0.18f, 0.18f) + NPC.rotation;
		Vector2 at = NPC.Center - screenPos + new Vector2(0f, bob);

		VfxTextures.Bloom(spriteBatch, at, Spec.Tint, NPC.width * (Enraged ? 1.15f : 0.9f), Enraged ? 0.45f : 0.28f);
		if (Dashing || Enraged)
			for (int i = NPC.oldPos.Length - 1; i > 0; i -= 2) {
				Vector2 past = NPC.oldPos[i] + NPC.Size * 0.5f - screenPos + new Vector2(0f, bob);
				spriteBatch.Draw(texture, past, NPC.frame, Spec.Tint * (0.4f * (1f - i / (float)NPC.oldPos.Length)),
					tilt, origin, NPC.scale, flip, 0f);
			}
		spriteBatch.Draw(texture, at, NPC.frame, drawColor, tilt, origin, NPC.scale, flip, 0f);
		return false;
	}
}
