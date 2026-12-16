using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses;

// The body language of a charge or a blow. Only what is drawn moves: moving the NPC itself pulls boss parts off.
public class BossGesture : GlobalNPC
{
	private Vector2 shift;

	public override bool InstancePerEntity => true;

	// The wall is drawn by the game in one piece; nudging it only tears its mouth away.
	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
		lateInstantiation && entity.ModNPC == null && entity.type != NPCID.WallofFlesh;

	public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		shift = Vector2.Zero;
		if (BossStage.Of(npc) is not { Cue: Cue.Gesture } stage || stage.Age >= stage.Lead) return true;
		float t = stage.Age / (float)stage.Lead;
		Vector2 aim = npc.HasValidTarget ? (Main.player[npc.target].Center - npc.Center).SafeNormalize(Vector2.UnitY) : Vector2.UnitY;
		shift = stage.Act switch {
			// Drawn back slowly and snapped forward at the end.
			StageAct.Recoil => -aim * 18f * (t < 0.8f ? t / 0.8f : (1f - t) * 5f),
			StageAct.Rise => new Vector2(0f, -16f * MathF.Sin(t * MathHelper.Pi)),
			StageAct.Spin => (stage.Age * 0.6f).ToRotationVector2() * 6f * t,
			_ => new Vector2((stage.Age % 4 < 2 ? 1f : -1f) * 6f * t, 0f),
		};
		npc.position += shift;
		return true;
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		npc.position -= shift;
		shift = Vector2.Zero;
	}
}
