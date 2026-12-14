using Terraria;
using Terraria.ID;

namespace Wispbound.Content.NPCs.Guardians;

public partial class GuardianAttack
{
	private bool inOpenAir;

	// Thrown magic breaks against a wall. Serpents burrow, whirls and mirages are not solid, and sparks fly back to their owner.
	private bool BreakOnWall() {
		if (Kind is not (AttackKind.Leaf or AttackKind.Ember or AttackKind.Jelly or AttackKind.Bubble
			or AttackKind.LightFeather or AttackKind.LightMote or AttackKind.LightOrb))
			return false;
		// One conjured inside a wall turns solid once it has come out.
		if (!Collision.SolidCollision(NPC.position, NPC.width, NPC.height)) {
			inOpenAir = true;
			return false;
		}
		if (!inOpenAir) return false;
		NPC.life = 0;
		NPC.HitEffect();
		NPC.active = false;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
		return true;
	}
}
