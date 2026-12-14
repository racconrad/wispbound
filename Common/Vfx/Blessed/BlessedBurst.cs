using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Guardians;
using Wispbound.Content.Items.Weapons.Guardians.Blessed;

namespace Wispbound.Common.Vfx.Blessed;

// What a blessed weapon leaves where it strikes: one scene per weapon, built from the painted element sheets.
public static class BlessedBurst
{
	// Blessed light is pale and white, not gold.
	public static readonly Color Light = new(255, 246, 226);

	public static GuardianElement Element(BlessedStyle style) => style switch {
		BlessedStyle.Petals or BlessedStyle.Feathers => GuardianElement.Forest,
		BlessedStyle.Ripples or BlessedStyle.Cross => GuardianElement.Ocean,
		BlessedStyle.Sunburst or BlessedStyle.Helix => GuardianElement.Desert,
		_ => GuardianElement.Holy
	};

	// The element each blessed weapon carries, used to tint its light.
	public static Color Tint(BlessedStyle style) => style == BlessedStyle.Sigil ? new Color(214, 196, 255) : Element(style).Light;

	public static void At(NPC target, BlessedStyle style) {
		Vector2 at = target.Center;
		if (Main.dedServ || !VfxArt.Visible(at, 200f)) return;
		GuardianElement element = Element(style), holy = GuardianElement.Holy;
		switch (style) {
			case BlessedStyle.Petals:
				// A flower opens: two rings of leaves and feathers turning against each other.
				holy.Fx.PlayRow(FxRow.Impact, at, 22);
				Wheel(element, at, 8, 4.5f, 0.07f);
				Wheel(holy, at, 6, 2.6f, -0.07f);
				break;
			case BlessedStyle.Ripples:
				// A geyser under the target and the tide spreading along the floor.
				element.Fx.PlayRow(FxRow.Ground, target.Bottom, 30);
				holy.Fx.PlayRow(FxRow.Impact, target.Top, 22);
				for (int i = 0; i < 3; i++)
					new RingParticle(target.Bottom, i == 1 ? Light : element.Mid, 8f + i * 8f, 56f + i * 28f, 22 + i * 7, 0f, new Vector2(1f, 0.3f)).Emit();
				break;
			case BlessedStyle.Sunburst:
				// A small sun flares: the blast, then straight rays of light.
				element.Fx.PlayRow(FxRow.Impact, at, 24);
				for (int i = 0; i < 10; i++) {
					Vector2 ray = (i * MathHelper.TwoPi / 10f).ToRotationVector2();
					Piece(holy, i, at + ray * 16f, ray * 8f, ray.ToRotation(), 22, 0.9f);
				}
				new RingParticle(at, element.Mid, 6f, 78f, 20).Emit();
				break;
			case BlessedStyle.Feathers:
				// Judgement from above: a curtain of feathers falls and a pillar answers from the ground.
				for (int i = -3; i <= 3; i++)
					Piece(holy, i + 3, at + new Vector2(i * 20f, -130f - (i & 1) * 28f), new Vector2(0f, 7f), MathHelper.PiOver2, 26, 0.98f);
				holy.Fx.PlayRow(FxRow.Ground, target.Bottom, 28);
				break;
			case BlessedStyle.Cross:
				// Two crossing cuts of light with a splash through the middle.
				VfxSheet.Slash.Play(at, Light, 16, MathHelper.PiOver4);
				VfxSheet.Slash.Play(at, element.Light, 22, -MathHelper.PiOver4 * 3f);
				element.Fx.PlayRow(FxRow.Impact, at, 22);
				break;
			case BlessedStyle.Helix:
				// A twister of sand and light climbs the target.
				element.Fx.PlayRow(FxRow.Ground, target.Bottom, 30);
				for (int i = 0; i < 12; i++) {
					float side = i % 2 == 0 ? 1f : -1f;
					Piece(i % 2 == 0 ? holy : element, i, target.Bottom + new Vector2(side * (30f - i * 2f), -i * 9f),
						new Vector2(-side * 2.4f, -2.5f), side, 30, 0.95f);
				}
				break;
			case BlessedStyle.Sigil:
				// The three elements strike from the corners of a triangle and light closes them.
				GuardianElement[] three = { GuardianElement.Forest, GuardianElement.Ocean, GuardianElement.Desert };
				for (int i = 0; i < 3; i++) {
					Vector2 corner = at + (-MathHelper.PiOver2 + i * MathHelper.TwoPi / 3f).ToRotationVector2() * 54f;
					three[i].Fx.PlayRow(FxRow.Impact, corner, 26);
					new RingParticle(corner, three[i].Mid, 3f, 26f, 22).Emit();
				}
				holy.Fx.PlayRow(FxRow.Charge, at, 28);
				new RingParticle(at, Light, 70f, 8f, 26).Emit();
				break;
		}
	}

	private static void Wheel(GuardianElement element, Vector2 at, int count, float speed, float turn) {
		for (int i = 0; i < count; i++) {
			Vector2 out_ = (i * MathHelper.TwoPi / count).ToRotationVector2();
			new SheetParticle(element.Pieces, i % 8, 1, at + out_ * 10f, out_.RotatedBy(turn * 14f) * speed, out_.ToRotation(), 34,
				Color.White, 0.93f, spin: turn * 3f).Emit();
		}
	}

	private static void Piece(GuardianElement element, int index, Vector2 at, Vector2 velocity, float rotation, int life, float drag) =>
		new SheetParticle(element.Pieces, index % 8, 1, at, velocity, rotation, life, Color.White, drag).Emit();
}
