using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Oracle;

namespace Wispbound.Content.NPCs.Bosses;

// The sheet is eight rows of six frames. The death row is also exported as a particle strip.
public partial class UnfinishedTale
{
	private enum Row { Idle, Awaken, Bite, Ending, InkRain, Underline, Pages, Ring }

	private const int Columns = 6;

	public override void FindFrame(int frameHeight) {
		if (Main.dedServ) return;
		(Row row, int column) = Frame();
		int width = TextureAssets.Npc[Type].Width() / Columns;
		NPC.frame = new Rectangle(column * width, (int)row * frameHeight, width, frameHeight);
	}

	// Each move plays its row once over its key moment; loops for the moves that last.
	private (Row, int) Frame() {
		int idle = (int)(Main.GameUpdateCount / 8 % Columns);
		if (NPC.IsABestiaryIconDummy) return (Row.Idle, idle);
		int Once(int over) => Math.Clamp(Timer * Columns / over, 0, Columns - 1);
		int Loop(int speed) => Timer / speed % Columns;
		return Current switch {
			Move.Prologue => (Row.Awaken, Once(Length(Move.Prologue))),
			Move.Turn => (Row.Pages, Loop(5)),
			Move.InkRain => (Row.InkRain, Once(40)),
			Move.Inkwell => (Row.Ring, Loop(6)),
			Move.PageStorm => (Row.Pages, Once(30)),
			Move.Bite => (Row.Bite, Math.Clamp(Timer % BiteTicks * Columns / (BiteWindup + 12), 0, Columns - 1)),
			Move.CurseA => (Row.Underline, Once(30)),
			Move.CurseB => (Row.Awaken, 5),
			_ => (Row.Idle, idle),
		};
	}

	// Ink drips from its pages; a shadow of the book follows it from the second chapter on.
	private void Ambience() {
		if (Main.dedServ) return;
		if (Main.rand.NextBool(4 - Math.Min(3, Chapter)))
			new SmokeParticle(NPC.Bottom + new Vector2(Main.rand.NextFloat(-40f, 40f), -20f), new Vector2(0f, 1.2f), OracleColors.Ink, 0.4f, 0.2f, 50, 0.99f, 0.1f).Emit();
		if (Main.GameUpdateCount % 180 == 0) Play(Terraria.ID.SoundID.Item32 with { Pitch = -0.4f, Volume = 0.3f }, NPC.Center);
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		Texture2D texture = TextureAssets.Npc[Type].Value;
		Vector2 origin = NPC.frame.Size() * 0.5f;
		SpriteEffects flip = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		float bob = MathF.Round(MathF.Sin(Main.GlobalTimeWrappedHourly * 3f + NPC.whoAmI) * 3f) * 2f;
		float tilt = Current == Move.Bite ? 0f : MathHelper.Clamp(NPC.velocity.X * 0.012f, -0.15f, 0.15f);
		Vector2 at = NPC.Center - screenPos + new Vector2(0f, bob);
		at = new Vector2(MathF.Round(at.X / 2f) * 2f, MathF.Round(at.Y / 2f) * 2f);
		if (Chapter >= 1 || Current == Move.Bite)
			for (int i = NPC.oldPos.Length - 1; i > 0; i -= 2) {
				Vector2 past = NPC.oldPos[i] + NPC.Size * 0.5f - screenPos + new Vector2(0f, bob);
				spriteBatch.Draw(texture, past, NPC.frame, OracleColors.Ink * (0.5f * (1f - i / (float)NPC.oldPos.Length)), tilt, origin, 1f, flip, 0f);
			}
		if (Current == Move.Bite && Timer % BiteTicks < BiteWindup)
			WarnLine.Draw(spriteBatch, NPC.Center - screenPos, NPC.Center + NPC.localAI[2].ToRotationVector2() * 600f - screenPos, Tint,
				Timer % BiteTicks / (float)BiteWindup, WarnStyle.Lane);
		spriteBatch.Draw(texture, at, NPC.frame, Color.Lerp(drawColor, Color.White, 0.35f), tilt, origin, 1f, flip, 0f);
		return false;
	}

	public override void HitEffect(NPC.HitInfo hit) {
		if (Main.dedServ) return;
		if (NPC.life > 0) {
			if (Main.rand.NextBool(3))
				new SheetParticle(VfxSheet.Oracle, (int)FxRow.Cast * 6 + Main.rand.Next(6), 1, NPC.Center, Main.rand.NextVector2Circular(4f, 4f), 0f, 36, Color.White, 0.95f, 0.1f).Emit();
			return;
		}
		new SheetParticle(VfxSheet.OracleEnding, 0, Columns, NPC.Center, Vector2.Zero, 0f, 90, Color.White, flip: NPC.spriteDirection == 1).Emit();
		VfxShake.BossDeath(NPC.Center);
		TaleNarration.Say("Ending");
	}
}
