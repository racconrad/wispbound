using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Marble.Innocent;

// Her body is drawn piece by piece, each on its own slow sway, joined by threads of gold light. The more she is hurt
// and the more she weeps, the further apart the pieces drift.
public partial class LastInnocent
{
	public static readonly Color GoldLight = new(255, 214, 110);

	private float Spread => 1f + (1f - NPC.life / (float)NPC.lifeMax) * 0.35f + (State == Act.Weep ? 0.35f * MathF.Sin(MathF.Min(1f, Timer / 30f) * MathHelper.PiOver2) : 0f)
		+ (State == Act.Shatter ? 0.9f * MathF.Sin(Timer / (float)ShatterTicks * MathHelper.Pi) : 0f);
	private float Sway(float speed, float phase) => MathF.Sin(Main.GameUpdateCount * speed + phase + NPC.whoAmI);

	private Vector2 HeadPos => NPC.Center + new Vector2(Sway(0.03f, 1f) * 2f, -82f * Spread + Sway(0.05f, 0f) * 3f);
	private Vector2 SpearRest => NPC.Center + new Vector2(facing * 74f * Spread, Sway(0.04f, 2f) * 8f);
	private Vector2 VeilRest => NPC.Center + new Vector2(-facing * 78f * Spread, -20f + Sway(0.045f, 3f) * 8f);

	private static Texture2D Tex(string name) => ModContent.Request<Texture2D>(Art + name).Value;

	// Every piece goes through here, so echoes and the hit flash redraw the whole body with an offset and a tint.
	private Vector2 pieceShift;
	private Color pieceTint = Color.White;
	private float pieceSpread, formTwist;
	private bool MainPass => pieceTint == Color.White && pieceShift == Vector2.Zero && pieceSpread == 0f;

	private void Piece(SpriteBatch batch, string name, Vector2 world, int frames = 1, int frame = 0, float rotation = 0f,
		bool flip = false, float alpha = 1f) {
		world += pieceShift + (world - NPC.Center) * pieceSpread;
		rotation += tilt + formTwist * (name.Length % 3 - 1 + 0.5f);
		Texture2D tex = Tex(name);
		int h = tex.Height / frames;
		Rectangle source = new(0, (frame % frames) * h, tex.Width, h);
		batch.Draw(tex, MysticSnap(world - Main.screenPosition), source, pieceTint * alpha, rotation, source.Size() * 0.5f, 1f,
			flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
	}

	private static Vector2 MysticSnap(Vector2 p) => new(MathF.Round(p.X / 2f) * 2f, MathF.Round(p.Y / 2f) * 2f);

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		float height = FloorBelow(out Vector2 floor);
		if (height > 0f)
			Abyss.SovereignArt.GroundShadow(spriteBatch, screenPos, floor, 70f * (1f - height / 400f), 0.35f * (1f - height / 400f));
		// Gold afterimages while she moves fast, echoes of her silhouette flying out at key moments.
		if (NPC.velocity.LengthSquared() > 36f)
			for (int i = NPC.oldPos.Length - 1; i > 0; i -= 2)
				DrawBody(spriteBatch, NPC.oldPos[i] - NPC.position, 0f, GoldLight with { A = 0 } * (0.25f * (1f - i / (float)NPC.oldPos.Length)));
		if (echo > 0f)
			for (int k = 1; k <= 3; k++)
				DrawBody(spriteBatch, Vector2.Zero, (1f - echo) * 0.12f * k, GoldLight with { A = 0 } * (echo * 0.5f / k));
		if (State == Act.Form) {
			// Assembling: scattered low and turning, pulled up and together; her light fills in as she closes.
			float p = Math.Min(1f, Timer / (float)FormTicks), e = 1f - (1f - p) * (1f - p) * (1f - p);
			formTwist = (1f - e) * 2.4f;
			DrawBody(spriteBatch, new Vector2(0f, (1f - e) * 140f), (1f - e) * 2.2f, Color.White * Math.Min(1f, p * 2.5f));
			formTwist = 0f;
			if (flash > 0.05f) DrawBody(spriteBatch, Vector2.Zero, 0f, Color.White with { A = 0 } * (flash * 0.8f));
			return false;
		}
		DrawBody(spriteBatch, Vector2.Zero, 0f, Color.White);
		if (flash > 0.05f) DrawBody(spriteBatch, Vector2.Zero, 0f, Color.White with { A = 0 } * (flash * 0.8f));
		return false;
	}

	private void DrawBody(SpriteBatch spriteBatch, Vector2 shift, float spread, Color tint) {
		pieceShift = shift;
		pieceSpread = spread;
		pieceTint = tint;
		DrawPieces(spriteBatch);
		pieceShift = Vector2.Zero;
		pieceSpread = 0f;
		pieceTint = Color.White;
	}

	// A reflection of her whole body at another place, in gold light (InnocentEcho).
	internal void DrawEcho(SpriteBatch batch, Vector2 at, float alpha) {
		DrawBody(batch, at - NPC.Center, 0f, GoldLight with { A = 0 } * (0.7f * alpha));
		DrawBody(batch, at - NPC.Center, 0.06f, Color.White with { A = 0 } * (0.25f * alpha));
	}

	private void DrawPieces(SpriteBatch spriteBatch) {
		float s = Spread;
		bool flip = NPC.spriteDirection < 0;
		Vector2 c = NPC.Center;
		Vector2 torso = c + new Vector2(0f, -6f + Sway(0.04f, 0.5f) * 2f);
		// The full skirt hangs right under the torso; the two loose flaps trail behind it at the sides.
		Vector2[] robes = {
			c + new Vector2(-42f * s, 84f * s + Sway(0.05f, 1.3f) * 4f),
			c + new Vector2(0f, 66f * s + Sway(0.05f, 2.1f) * 3f),
			c + new Vector2(42f * s, 84f * s + Sway(0.05f, 2.9f) * 4f),
		};
		Color thread = GoldLight with { A = 0 } * (0.6f + 0.25f * Sway(0.1f, 0f));
		if (MainPass) {
			PixelShapes.Line(spriteBatch, HeadPos + new Vector2(0f, 24f), torso + new Vector2(0f, -40f), thread);
			foreach (Vector2 r in robes) PixelShapes.Line(spriteBatch, torso + new Vector2(0f, 40f), r + new Vector2(0f, -16f), thread);
		}

		bool unveiled = State == Act.Gaze && Timer >= GazeOpen;
		Piece(spriteBatch, "InnocentHalo", HeadPos + new Vector2(0f, -32f), rotation: Sway(0.03f, 0.2f) * 0.08f);
		for (int i = 0; i < 2; i++) {
			int side = i == 0 ? -1 : 1;
			int frame = (int)(Main.GameUpdateCount / 8 + i * 2) % 4;
			Piece(spriteBatch, "InnocentSnake", HeadPos + new Vector2(side * 36f, 2f), 4, frame, Sway(0.06f, i) * 0.15f, side > 0);
		}
		foreach (int i in new[] { 0, 2, 1 })
			Piece(spriteBatch, "InnocentRobe" + i, robes[i], rotation: (i - 1) * 0.12f + Sway(0.04f, i * 1.7f) * 0.06f);
		Piece(spriteBatch, "InnocentTorso", torso, flip: flip);
		Piece(spriteBatch, "InnocentHead", HeadPos, 2, unveiled ? 1 : 0, Sway(0.03f, 1f) * 0.05f, flip);
		if (MainPass) DrawTells(spriteBatch);
		DrawVeil(spriteBatch, unveiled);
		DrawSpear(spriteBatch);
	}

	// True while her own spear is out of her hand (a thrown or whirling spear still flying home).
	private bool SpearOut() {
		int type = ModContent.ProjectileType<InnocentSpearProj>();
		foreach (Projectile p in Main.ActiveProjectiles)
			if (p.type == type && (int)p.ai[2] == NPC.whoAmI && p.ai[0] is 0f or 3f) return true;
		return false;
	}

	// Warnings: the gaze's reach as a closing gold circle, and the four lanes of her tears' first volley.
	private void DrawTells(SpriteBatch batch) {
		if (State == Act.Gaze && Timer < GazeStrike) {
			float p = Math.Min(1f, Timer / (float)GazeOpen);
			Color c = GoldLight with { A = 0 } * (0.25f + 0.55f * p);
			PixelShapes.Ring(batch, NPC.Center, GazeReach, Vector2.One, c);
			PixelShapes.Ring(batch, NPC.Center, GazeReach * (1.3f - 0.3f * p), Vector2.One, GoldLight with { A = 0 } * (0.3f * p));
		}
		if (State == Act.Weep && Timer < WeepWarn) {
			float p = Timer / (float)WeepWarn, turn = WeepWarn * 0.11f;
			for (int i = 0; i < 4; i++) {
				Vector2 dir = (turn + i * MathHelper.PiOver2).ToRotationVector2();
				PixelShapes.Line(batch, NPC.Center + dir * 40f, NPC.Center + dir * (60f + 340f * p), GoldLight with { A = 0 } * (0.2f + 0.5f * p));
			}
		}
	}

	// The veil flutters at her side; while her eyes are open it is held high above her head.
	private void DrawVeil(SpriteBatch batch, bool unveiled) {
		Vector2 at = VeilRest;
		if (State == Act.Veil) {
			// It floats up and settles over her head and shoulders for the whole spit, then drifts back to her side.
			float settle = MathF.Min(1f, Timer / 24f) * MathF.Min(1f, (Length(Act.Veil) - Timer) / 16f);
			at = Vector2.Lerp(VeilRest, HeadPos + new Vector2(0f, 26f), settle * settle * (3f - 2f * settle));
		}
		if (unveiled) at = HeadPos + new Vector2(0f, -70f);
		int frame = (int)(Main.GameUpdateCount / 6) % 6;
		Piece(batch, "InnocentVeil", at, 6, frame, 0f, facing > 0f);
	}

	// The spear stands at her side, aims during a thrust, and is gone while a thrown copy is out.
	private void DrawSpear(SpriteBatch batch) {
		if (State == Act.Thrust && Timer >= 20 || SpearOut()) return;
		float rotation = State == Act.Thrust ? Timer * 0.03f * Timer : Sway(0.03f, 2f) * 0.1f;
		Piece(batch, "InnocentSpear", SpearRest, rotation: rotation);
	}

	// Chips of marble and a flash of gold where she is struck; on death the whole body comes apart.
	private void Shatter(int count) {
		for (int i = 0; i < count; i++) {
			Vector2 at = NPC.Center + Main.rand.NextVector2Circular(40f, 70f);
			new WispOrbParticle(at, Main.rand.NextVector2Circular(3f, 3f), GoldLight, Main.rand.NextFloat(2f, 4f), 20).Emit();
		}
		if (count > 10) new RingParticle(NPC.Center, GoldLight, 10f, 220f, 30).Emit();
	}
}
