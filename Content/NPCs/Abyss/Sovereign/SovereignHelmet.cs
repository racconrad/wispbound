using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Abyss;

// Helmet: its eyes are not painted but two lights in the empty visor that always turn toward you, and they can fire.
public class SovereignHelmet : SovereignPiece
{
	// Eye centres relative to the helmet centre, in game pixels.
	private static readonly Vector2[] Eyes = { new(-1f, 31f), new(7f, 31f) };
	private float eyeBoost;

	internal override PieceKind Kind => PieceKind.Helmet;
	protected override bool Falls => false;
	protected override int BaseLife => 750;
	protected override Point Size => new(72, 86);
	protected override Vector2 Anchor => new(0f, -84f);
	protected override int GoreType => ModContent.GoreType<SovereignHelmetGore>();
	protected override Vector2 FormFrom => new(0f, -240f);
	protected override float FormSpin => 0.35f;

	private Vector2 Eye(int i) => NPC.Center + Eyes[i].RotatedBy(drawRot);

	protected override void Perform(HollowSovereign master, Player player) {
		eyeBoost *= 0.96f;
		Step step = master.CurrentStep;
		if (player == null || step.Body != Move.Gaze) {
			Idle(master);
			if (player != null)
				drawRot = Utils.AngleLerp(drawRot, master.Tilt + Math.Clamp((player.Center.X - NPC.Center.X) / 2400f, -0.12f, 0.12f), 0.08f);
			return;
		}
		Gaze(master, player, step);
	}

	private void Gaze(HollowSovereign master, Player player, Step step) {
		int t = master.StepTimer;
		int lockAt = SovereignRules.LockTick(Move.Gaze, step.Ticks);
		int hitAt = SovereignRules.ImpactTick(Move.Gaze, step.Ticks);
		float u = Math.Clamp(t / (float)hitAt, 0f, 1f);
		goal = Rest(master) + new Vector2(0f, -64f * u);
		follow = 0.06f;
		smooth = 0.12f;
		Vector2 aimAt = t < lockAt ? player.Center : master.MarkBody;
		drawRot = Utils.AngleLerp(drawRot, aimAt.X > NPC.Center.X ? 0.2f : -0.2f, 0.05f);
		if (t < hitAt) {
			eyeBoost = u;
			if (!Main.dedServ && t % 2 == 0)
				for (int i = 0; i < 2; i++) {
					SovereignFx.Gather(Eye(i), Main.rand.NextFloat(50f, 110f) * (1.2f - u * 0.5f), SovereignFx.Pale);
				}
		}
		if (t != hitAt)
			return;
		eyeBoost = 1.4f;
		pop = 0.1f;
		float sweep = (master.Side(Move.Gaze) * (master.Stage >= 2 ? 0.011f : 0.008f));
		for (int i = 0; i < 2; i++)
			SovereignAttacks.Beam(master.NPC, NPC, Eye(i), (master.MarkBody - Eye(i)).ToRotation() - sweep * 14f, sweep);
		master.Recoil(-(master.MarkBody - NPC.Center).SafeNormalize(Vector2.UnitY) * 4f);
		if (!Main.dedServ) {
			VfxShake.Cue(NPC.Center);
			SovereignFx.Cue(Eye(0), 60f);
			SovereignFx.Cue(Eye(1), 60f);
		}
	}

	protected override void DrawExtra(SpriteBatch spriteBatch, Vector2 screenPos) {
		HollowSovereign master = Master;
		if (master == null)
			return;
		float light = master.Assembling ? Math.Clamp((master.Timer - SovereignRules.EyesTick) / 24f, 0f, 1f) : 1f;
		if (light <= 0f)
			return;
		Player player = master.TargetPlayer;
		Vector2 look = player == null ? Vector2.Zero : (player.Center - NPC.Center).SafeNormalize(Vector2.Zero) * 2f;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Rectangle one = new(0, 0, 1, 1);
		for (int i = 0; i < 2; i++) {
			Vector2 at = Eye(i) - screenPos;
			float flare = 0.5f + 0.2f * MathF.Sin(Main.GlobalTimeWrappedHourly * 5f + i) + eyeBoost * 0.7f;
			spriteBatch.Draw(pixel, at, one, new Color(24, 222, 250) * light, drawRot, new Vector2(0.5f), new Vector2(6f, 4f) * (1f + eyeBoost * 0.3f), SpriteEffects.None, 0f);
			spriteBatch.Draw(pixel, at + look.RotatedBy(drawRot), one, new Color(173, 255, 255) * light, drawRot, new Vector2(0.5f), new Vector2(2f, 2f), SpriteEffects.None, 0f);
			Common.Vfx.Kit.PixelShapes.Disc(spriteBatch, at + Main.screenPosition, (18f + 12f * eyeBoost) * 0.35f, SovereignFx.Cyan with { A = 0 } * (flare * light));
		}
	}
}
