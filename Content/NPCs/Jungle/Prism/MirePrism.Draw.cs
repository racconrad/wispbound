using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Jungle.Prism;

public partial class MirePrism
{
	private static readonly int[] Held = [ItemID.BladeofGrass, ItemID.SporeSac, ItemID.AmethystStaff, ItemID.TitanGlove, ItemID.GreaterManaPotion, ItemID.Bell];
	private Color shown = Color.White;

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		Main.instance.LoadNPC(NPCID.Plantera);
		Texture2D body = TextureAssets.Npc[NPCID.Plantera].Value;
		Rectangle frame = body.Frame(1, Main.npcFrameCount[Type], 0, 0);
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
		spriteBatch.Draw(body, Body - screenPos, frame, Color.Lerp(drawColor, Color.White, heat), NPC.rotation + wobble, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
		VfxTextures.Bloom(spriteBatch, Body - screenPos, shown, 80f + 40f * heat, 0.8f);
		return false;
	}

	private void DrawArm(SpriteBatch sb, int i, Vector2 screenPos) {
		float grow = Grow(i);
		Vector2 hand = Hand(i);
		VfxArt.Line(sb, Body - screenPos, hand - screenPos, new Color(40, 150, 50), 7f, 0.9f * grow);
		if (i == (int)Arm.Sword && bladeOut > 0) return;
		Main.instance.LoadItem(Held[i]);
		Texture2D item = TextureAssets.Item[Held[i]].Value;
		float rest = MathHelper.ToRadians(Slots[i]) + NPC.rotation + MathHelper.PiOver2;
		float aim = Utils.AngleLerp(rest, (Aim - hand).ToRotation() + MathHelper.PiOver4, pose[i]);
		sb.Draw(item, hand - screenPos, null, Color.White * grow, aim, item.Size() / 2f, 1f, SpriteEffects.None, 0f);
		if (pose[i] > 0.05f) VfxTextures.Bloom(sb, hand - screenPos, Tints[i], 24f + 16f * WindFrac, 0.9f * pose[i]);
	}
}
