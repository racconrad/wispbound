using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.Projectiles.VanillaBoss;

public partial class BossStage
{
	// The wind-up gesture of a mod boss, added on top of its own movement. Vanilla bosses get none:
	// moving their body apart from their AI pulls their parts off.
	public void Flourish(NPC npc) {
		if (Act == StageAct.Spin && Age == Windup) npc.rotation = 0f;
		if (Beat != StageBeat.Windup) return;
		float t = Age / (float)Windup;
		bool flies = npc.noGravity;
		switch (Act) {
			case StageAct.Rise:
				if (flies) npc.position.Y -= 2.5f * (1f - t);
				break;
			case StageAct.Shake:
				npc.position.X += (Age % 4 < 2 ? 1f : -1f) * 7f * t;
				break;
			case StageAct.Spin:
				npc.rotation += 0.05f + 0.5f * t * t;
				break;
			case StageAct.Recoil:
				if (flies) npc.position -= (Main.player[npc.target].Center - npc.Center).SafeNormalize(Vector2.UnitY) * 3f * (1f - t);
				break;
			default:
				if (flies) npc.position += (Age * 0.2f).ToRotationVector2() * 3f * t;
				break;
		}
	}
}
