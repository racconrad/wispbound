using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Crystals
{
	// Slot frames, the conduits between slots and the two slot animations. The frame sheet has one shaped row per role and
	// the columns empty, rank I-III, all Size px cells.
	public class CrystalSlotFx : ModSystem
	{
		public const int Size = 60;
		private const int ConduitWidth = 4, ConduitHeight = 45;
		private static Asset<Texture2D> frames, conduit, panel;

		public static readonly Color[] Hint = { new(200, 220, 255), new(255, 210, 120), new(210, 140, 255), new(120, 230, 200) };

		// Reveal: a slot that has just opened grows in. Pulse: a rune that has just been set lights the frame up. 1 down to 0.
		private static readonly float[] Revealing = new float[4], Pulsing = new float[4];
		private static readonly int[] Shown = { -1, -1, -1, -1 };

		public static Texture2D Panel => (panel ??= ModContent.Request<Texture2D>("Wispbound/Common/Resonance/Ui/Slots/Panel")).Value;

		public static void Reveal(GearRole role) => Revealing[(int)role] = 1f;

		public override void Unload() => frames = conduit = panel = null;

		// The colour and frame column of a role: empty slots take their hint colour, a shard follows its tier and element.
		public static (Color color, int column) Look(ResonancePlayer rp, GearRole role) {
			if (role == GearRole.Shard)
				return rp.shardTier == 0 ? (Hint[3] * 0.45f, 0) : (Resonance.ColorFor(rp.shardElement), rp.shardTier + 1);
			(GearId id, int rank) = GearSynergy.In(rp, role);
			if (rank == 0) return (Hint[(int)role] * 0.45f, 0);
			Color color = GearSynergy.Harmonic(rp) ? Color.Lerp(GearInfo.ColorOf(id), new Color(255, 220, 120), 0.5f + 0.3f * Wave(0f, 0.07f)) : GearInfo.ColorOf(id);
			return (color, rank);
		}

		public static void Plate(SpriteBatch sb, GearRole role, Rectangle slot) {
			frames ??= ModContent.Request<Texture2D>("Wispbound/Common/Resonance/Ui/Slots/Frames");
			int row = (int)role;
			(Color color, int column) = Look(Main.LocalPlayer.GetModPlayer<ResonancePlayer>(), role);
			if (Shown[row] == 0 && column > 0) Pulsing[row] = 1f;
			Shown[row] = column;

			float fade = 1f;
			if (Revealing[row] > 0f) {
				float grow = 1f - Revealing[row];
				Burst(sb, slot.Center.ToVector2(), Hint[row], grow, 1f);
				fade = grow;
				slot.Inflate(-(int)((1f - grow * grow) * 22f), -(int)((1f - grow * grow) * 22f));
				Revealing[row] = System.MathF.Max(0f, Revealing[row] - 1f / 80f);
			}
			Rectangle source = new(column * Size, row * Size, Size, Size);
			sb.Draw(frames.Value, slot, source, (column == 0 ? Color.White * 0.55f : Color.Lerp(Color.White, color, 0.7f)) * fade);
			if (column == 0) sb.Draw(Panel, Center(slot, 32, 32), new Rectangle(row * 32, 48, 32, 32), Hint[row] * (0.5f * fade));
			else sb.Draw(frames.Value, slot, source, color with { A = 0 } * (0.25f * (0.7f + 0.3f * Wave(column, 0.08f)) * fade));
			if (column == 3)
				for (int k = 0; k < 4; k++)
					Dot(sb, slot.Center.ToVector2() + (Main.GameUpdateCount * 0.04f + k * MathHelper.PiOver2).ToRotationVector2() * (Size * 0.62f + 4f), 3, color with { A = 0 });
			if (Pulsing[row] > 0f) {
				float t = 1f - Pulsing[row];
				sb.Draw(frames.Value, slot, source, Color.White with { A = 0 } * (Pulsing[row] * 0.8f));
				Burst(sb, slot.Center.ToVector2(), color, t, 1f);
				Pulsing[row] = System.MathF.Max(0f, Pulsing[row] - 1f / 45f);
			}
		}

		// A ring of sparks that opens out from the slot and fades as it goes. t runs 0 to 1.
		private static void Burst(SpriteBatch sb, Vector2 center, Color color, float t, float strength) {
			float radius = Size * (0.45f + 0.9f * t), alpha = (1f - t) * strength;
			for (int k = 0; k < 18; k++)
				Dot(sb, center + (k * MathHelper.TwoPi / 18f + t).ToRotationVector2() * radius, k % 2 == 0 ? 4 : 2, color with { A = 0 } * alpha);
		}

		// Conduits light up between neighbouring filled slots; attunement runs a second line above the row.
		// slots is indexed by role and holds an empty rectangle for a slot that is not open.
		public static void Links(SpriteBatch sb, Rectangle[] slots) {
			ResonancePlayer rp = Main.LocalPlayer.GetModPlayer<ResonancePlayer>();
			int previous = -1;
			for (int r = 0; r < 3; r++) {
				if (slots[r].IsEmpty) continue;
				if (previous >= 0) {
					(Color from, int a) = Look(rp, (GearRole)previous);
					(Color to, int b) = Look(rp, (GearRole)r);
					if (a > 0 && b > 0) Conduit(sb, new Vector2(slots[previous].Right, slots[previous].Center.Y), new Vector2(slots[r].X, slots[r].Center.Y), from, to);
				}
				previous = r;
			}
			if (!GearSynergy.Attuned(rp) || slots[0].IsEmpty || slots[2].IsEmpty) return;
			conduit ??= ModContent.Request<Texture2D>("Wispbound/Common/Resonance/Ui/Slots/Conduit");
			float left = slots[0].Center.X, right = slots[2].Center.X;
			Rectangle frame = new((int)(Main.GameUpdateCount / 6 % 4) * ConduitWidth, 0, ConduitWidth, ConduitHeight);
			// The strip is drawn turned a quarter so its 45 px length runs along the row.
			sb.Draw(conduit.Value, new Vector2(right, slots[0].Y - 14f), frame, Color.Lerp(Color.White, Look(rp, GearRole.Sigil).color, 0.6f),
				MathHelper.PiOver2, Vector2.Zero, new Vector2(2f, (right - left) / ConduitHeight), SpriteEffects.None, 0f);
		}

		private static Rectangle Center(Rectangle slot, int w, int h) => new(slot.Center.X - w / 2, slot.Center.Y - h / 2, w, h);

		private static float Wave(float phase, float speed) => 0.5f + 0.5f * (float)System.Math.Sin(Main.GameUpdateCount * speed + phase);

		private static void Dot(SpriteBatch sb, Vector2 center, int size, Color color) =>
			sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)center.X - size / 2, (int)center.Y - size / 2, size, size), color);

		// A pulse runs from a to b over a dim line; the line takes the colors of both ends.
		private static void Conduit(SpriteBatch sb, Vector2 a, Vector2 b, Color from, Color to) {
			int steps = System.Math.Max(2, (int)(Vector2.Distance(a, b) / 4f));
			float pulse = Main.GameUpdateCount * 0.03f % 1f;
			for (int i = 0; i <= steps; i++) {
				float t = i / (float)steps;
				float glow = 0.35f + 0.65f * System.MathF.Max(0f, 1f - System.MathF.Abs(t - pulse) * 5f);
				Dot(sb, Vector2.Lerp(a, b, t), 3, Color.Lerp(from, to, t) with { A = 0 } * glow);
			}
		}
	}
}
