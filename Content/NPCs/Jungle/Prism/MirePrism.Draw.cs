using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Jungle.Prism;

public partial class MirePrism
{
	private static readonly Color[] Tints = [new(120, 255, 90), new(60, 230, 210), new(255, 190, 60), new(255, 70, 200), new(90, 140, 255), new(235, 235, 255)];
	private static readonly int[] Held = [ItemID.BladeofGrass, ItemID.SporeSac, ItemID.TitanGlove, ItemID.AmethystStaff, ItemID.GreaterManaPotion, ItemID.Bell];
	// Where each arm rests around the body, in degrees (screen down is positive).
	private static readonly float[] Slots = [-140f, -40f, 175f, 5f, 130f, 50f];
	private Color shown = Color.White;

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		Main.instance.LoadNPC(NPCID.Plantera);
		Texture2D body = TextureAssets.Npc[NPCID.Plantera].Value;
		Rectangle frame = body.Frame(1, Main.npcFrameCount[Type], 0, 0);
		Color want = Winding >= 0 ? Tints[Winding] : State == Act.Heat ? Color.White : new Color(190, 255, 190);
		shown = Color.Lerp(shown, want, 0.15f);
		int shownArms = ArmsAt[Phase] + (State == Act.Shatter && Phase < 2 ? 2 : 0);
		float grow = State == Act.Shatter ? Timer / ShatterTicks : 1f;
		for (int i = 0; i < shownArms && i < 6; i++) {
			bool fresh = i >= ArmsAt[Phase];
			DrawArm(spriteBatch, i, screenPos, fresh ? grow : 1f);
		}
		spriteBatch.Draw(body, NPC.Center - screenPos, frame, drawColor, 0f, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
		VfxTextures.Bloom(spriteBatch, NPC.Center - screenPos, shown, State == Act.Heat ? 110f : 80f, 0.8f);
		return false;
	}

	private void DrawArm(SpriteBatch sb, int i, Vector2 screenPos, float grow) {
		float angle = MathHelper.ToRadians(Slots[i]);
		float reach = 120f * grow + (Winding == i ? 40f : 0f) + System.MathF.Sin(Main.GameUpdateCount * 0.05f + i) * 6f;
		Vector2 hand = NPC.Center + angle.ToRotationVector2() * reach;
		VfxArt.Line(sb, NPC.Center - screenPos, hand - screenPos, new Color(40, 150, 50), 7f, 0.9f * grow);
		Main.instance.LoadItem(Held[i]);
		Texture2D item = TextureAssets.Item[Held[i]].Value;
		float aim = Winding == i ? (Target.Center - hand).ToRotation() + MathHelper.PiOver4 : angle + MathHelper.PiOver2;
		sb.Draw(item, hand - screenPos, null, Color.White * grow, aim, item.Size() / 2f, 1f, SpriteEffects.None, 0f);
		if (Winding == i) VfxTextures.Bloom(sb, hand - screenPos, Tints[i], 36f, 0.9f);
	}
}
