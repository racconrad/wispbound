using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.NPCs.Abyss;

// No piece is ever destroyed. A beaten one can no longer be hit: a limb drops and lies cracked on the floor
// until the chest dies, while the helmet stays in the fight.
public abstract partial class SovereignPiece
{
	private bool landed;

	protected virtual bool Falls => true;
	internal bool Spent => NPC.ai[1] == 1f;

	public override bool CheckDead() {
		NPC.life = 1;
		NPC.ai[1] = 1f;
		NPC.dontTakeDamage = true;
		NPC.netUpdate = true;
		return false;
	}

	public override bool CheckActive() => false;

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => Spent ? false : null;

	private void Lie() {
		NPC.dontTakeDamage = true;
		strike = false;
		pop *= 0.9f;
		flash *= 0.88f;
		if (!landed) {
			vel = new Vector2(vel.X * 0.95f, Math.Min(vel.Y + 0.5f, 14f));
			NPC.Center += vel;
			drawRot += 0.04f * (Anchor.X < 0f ? -1f : 1f);
			float floor = SovereignWorld.FloorY(NPC.Center);
			if (NPC.Center.Y + NPC.height * 0.3f >= floor) {
				landed = true;
				vel = Vector2.Zero;
				NPC.Center = new Vector2(NPC.Center.X, floor - NPC.height * 0.3f);
				SovereignFx.Impact(new Vector2(NPC.Center.X, floor), 1f);
			}
		}
		else if (tick % 20 == 0) {
			SovereignFx.Wisp(NPC.Center);
		}
		Array.Fill(trail, NPC.Center);
		floorY = 0f;
	}
}
