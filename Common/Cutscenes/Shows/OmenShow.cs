using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Cutscenes.Shows;

// The last ten seconds before the Moon Lord: the fragments come back, an eye opens in the sky, then silence.
internal sealed class OmenShow : CutsceneShow
{
	private const int Window = 600, Meet = 240, Opening = 420, Hush = 540;
	private static readonly Color Lid = new(90, 240, 210);

	private bool over;

	internal static bool Due => NPC.MoonLordCountdown > 0 && NPC.MoonLordCountdown <= Window;

	internal static float Depth => Due ? MathHelper.Clamp((Window - NPC.MoonLordCountdown) / 200f, 0f, 1f) : 0f;

	public override bool Done => over;

	private static Vector2 Sky => Main.LocalPlayer.Center - new Vector2(0f, 250f);

	private Vector2 Where(int i) {
		float turn = i * MathHelper.PiOver2 + Age * 0.03f + Ramp(Age, 120, Meet) * 6f;
		float spread = MathHelper.Lerp(520f, 0f, Ramp(Age, 0, Meet));
		return Sky + turn.ToRotationVector2() * spread;
	}

	public override void Draw(SpriteBatch batch) {
		if (Age >= Meet) return;
		for (int i = 0; i < 4; i++) Item(batch, Pillars.All[i].Fragment, Where(i), MathF.Sin(Age * 0.1f + i) * 0.3f);
	}

	public override void Update() {
		// Follows the game's clock, so it stays in step however late it began.
		if (!Due) {
			over = true;
			if (Age > Hush - 60) Arrive();
			return;
		}
		Age = Window - NPC.MoonLordCountdown;
		At = Sky;
		if (Age < Meet) Fragments();
		else {
			PixelLayer.Submit((batch, _) => Eye(batch));
			if (Age < Hush) Tremble();
		}
		if (Age == Meet) Gathered();
	}

	private void Fragments() {
		for (int i = 0; i < 4; i++) {
			new SparkParticle(Where(i), Vector2.Zero, Pillars.All[i].Color, 1.1f, 30, 1f).Emit();
			Lighting.AddLight(Where(i), Pillars.All[i].Color.ToVector3() * 0.8f);
		}
		if (Age % 60 == 0) SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.8f + Age / 300f }, At);
	}

	private void Gathered() {
		SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.7f }, At);
		VfxShake.At(At, 9f, 0.2f, 2400f);
		new GlowParticle(At, Vector2.Zero, Color.White, 3.5f, 20).Emit();
		for (int i = 0; i < 4; i++) new RingParticle(At, Pillars.All[i].Color, 10f, 140f + i * 90f, 40).Emit();
	}

	private void Tremble() {
		float rage = Ramp(Age, Meet, Hush);
		if (Age % 10 == 0) VfxShake.At(Main.LocalPlayer.Center, 2f + 7f * rage);
		if (Age % 20 == 0) {
			Vector2 foot = At + new Vector2(Main.rand.NextFloat(-700f, 700f), 600f);
			ColumnParticle.Spawn(foot, Pillars.All[Main.rand.Next(4)].Color, 8f + 18f * rage, 36);
		}
		if (Age % 45 == 0) {
			new RingParticle(At, Lid, 40f, 520f, 45, 0f, new Vector2(1f, 0.5f)).Emit();
			SoundEngine.PlaySound(SoundID.Zombie92 with { Pitch = -0.9f, Volume = 0.3f + 0.5f * rage }, At);
		}
		Vector2 way = Main.rand.NextVector2CircularEdge(1f, 1f);
		new SparkParticle(At + way * 480f, -way * (4f + 6f * rage), Lid, 1f, 40, 1f).Emit();
	}

	private void Eye(SpriteBatch batch) {
		Vector2 centre = Sky;
		// Opens slowly and snaps shut into a line for the silence.
		float open = Ramp(Age, Meet, Opening) * (1f - Ramp(Age, Hush, Hush + 12));
		float wide = 260f * Ramp(Age, Meet, Meet + 30), tall = 90f * open;
		Vector2 top = centre - new Vector2(wide, 0f), bottom = top;
		for (int i = 1; i <= 24; i++) {
			float x = -1f + i / 12f, bow = 1f - x * x;
			Vector2 up = centre + new Vector2(x * wide, -tall * bow), down = centre + new Vector2(x * wide, tall * bow);
			PixelShapes.Line(batch, top, up, Lid);
			PixelShapes.Line(batch, bottom, down, Lid);
			(top, bottom) = (up, down);
		}
		if (open < 0.5f) return;
		float iris = tall * 0.72f;
		PixelShapes.Ring(batch, centre, iris, Vector2.One, Lid);
		PixelShapes.Ring(batch, centre, iris - 6f, Vector2.One, Lid * 0.6f);
		for (int x = -12; x <= 12; x += 2) {
			float half = iris * 0.8f * (1f - x * x / 169f);
			PixelShapes.Line(batch, centre + new Vector2(x, -half), centre + new Vector2(x, half), Color.White);
		}
	}

	private void Arrive() {
		Vector2 centre = Sky;
		SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.8f }, centre);
		VfxShake.At(centre, 16f, 0.15f, 3000f);
		new GlowParticle(centre, Vector2.Zero, Color.White, 6f, 24).Emit();
		new RingParticle(centre, Color.White, 10f, 900f, 40).Emit();
		new RingParticle(centre, Lid, 10f, 640f, 50).Emit();
		new RingParticle(centre, Lid, 20f, 1300f, 70).Emit();
		ColumnParticle.Spawn(centre + new Vector2(0f, 900f), Lid, 140f, 100);
		for (int i = 0; i < 80; i++)
			new SparkParticle(centre, Main.rand.NextVector2Circular(18f, 18f), i % 2 == 0 ? Lid : Color.White, 1.3f, 70, 0.96f).Emit();
	}
}
