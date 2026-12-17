using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Jungle.Prism;

public partial class MirePrism
{
	private static readonly string[] Props = ["Sword", "Censer", "Rod", "Gauntlet", "Chalice", "Bell"];
	private Color shown = Color.White;

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		Texture2D body = TextureAssets.Npc[Type].Value;
		Rectangle frame = NPC.frame;
		Color want = Winding >= 0 ? Tints[Winding] : State == Act.Heat ? Color.White : new Color(190, 255, 190);
		shown = Color.Lerp(shown, want, 0.15f);
		int shownArms = ArmsAt[System.Math.Min(Phase + (State == Act.Shatter ? 1 : 0), 2)];
		for (int i = 0; i < shownArms; i++) DrawArm(spriteBatch, i, screenPos);
		float speed = NPC.velocity.Length();
		if (speed > 2.5f)
			for (int i = 1; i < NPC.oldPos.Length; i++) {
				if (NPC.oldPos[i] == Vector2.Zero) continue;
				float fade = 0.3f * System.Math.Min(1f, speed / 8f) * (1f - i / (float)NPC.oldPos.Length);
				spriteBatch.Draw(body, NPC.oldPos[i] + NPC.Size / 2f - screenPos, frame, drawColor * fade, NPC.rotation, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
			}
		float wobble = System.MathF.Sin(Timer * 1.3f) * 0.1f * release;
		Color lit = Color.Lerp(drawColor, Color.White, heat) * Fade;
		spriteBatch.Draw(body, Body - screenPos, frame, lit, NPC.rotation + wobble, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
		VfxTextures.Bloom(spriteBatch, Body - screenPos, shown, 80f + 40f * heat + 90f * Charge, 0.8f + 0.2f * Charge);
		return false;
	}

	// The body fades in as it rises, and in the reveal the decoy dissolves before the real one breaks out.
	private float Fade => State switch {
		Act.Rise => Timer / (float)RiseTicks,
		Act.Reveal when Timer < BurstAt => 1f - MathHelper.Clamp((Timer - DissolveAt) / (float)(BurstAt - DissolveAt), 0f, 1f),
		Act.Reveal => MathHelper.Clamp((Timer - BurstAt) / 30f, 0f, 1f),
		_ => 1f,
	};

	private void DrawArm(SpriteBatch sb, int i, Vector2 screenPos) {
		float grow = Grow(i);
		Vector2 hand = Hand(i);
		VfxArt.Line(sb, Body - screenPos, hand - screenPos, new Color(40, 150, 50), 7f, 0.9f * grow);
		if (i == (int)Arm.Sword && bladeOut > 0) return;
		Texture2D prop = ModContent.Request<Texture2D>($"Wispbound/Content/NPCs/Jungle/Prism/MirePrism_{Props[i]}").Value;
		// Only the blade and the rod point at the target; the rest are carried upright. Both are held by the grip.
		bool points = i is (int)Arm.Sword or (int)Arm.Rod;
		float rest = MathHelper.ToRadians(Slots[i]) + NPC.rotation + MathHelper.PiOver2;
		float aim = points ? Utils.AngleLerp(rest, (Aim - hand).ToRotation() + MathHelper.PiOver2, pose[i]) : NPC.rotation;
		Vector2 origin = points ? new Vector2(prop.Width / 2f, prop.Height * 0.85f) : prop.Size() / 2f;
		sb.Draw(prop, hand - screenPos, null, Color.White * grow, aim, origin, 1f, SpriteEffects.None, 0f);
		if (pose[i] > 0.05f) VfxTextures.Bloom(sb, hand - screenPos, Tints[i], 24f + 16f * WindFrac, 0.9f * pose[i]);
	}
}
