using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.GlobalNPCs.VanillaBosses;

namespace Wispbound.Common.VanillaEvents.Eternia;

// The extra moves of the Old One's Army soldiers; the moves themselves are in EterniaFoes.Moves.cs.
public partial class EterniaFoes : FoeMoves
{
	protected override bool Fighting => DD2Event.Ongoing;

	protected override bool Knows(int type) => MoveOf(type) != Move.None;

	protected override int Damage(NPC npc) => DD2Event.OngoingDifficulty switch { 1 => 12, 2 => 22, _ => 32 };

	// The bomber kobold leaves the ground burning where it goes off.
	public override void HitEffect(NPC npc, NPC.HitInfo hit) {
		if (npc.life > 0 || Main.netMode == NetmodeID.MultiplayerClient || MoveOf(npc.type) != Move.Blast) return;
		for (int i = -1; i <= 1; i++) Fire(npc, npc.Center, new Vector2(i * 3f, -3f));
	}

	private void Fire(NPC npc, Vector2 at, Vector2 velocity) =>
		BossPatternNPC.Shot(npc, ProjectileID.GreekFire1 + Main.rand.Next(3), at, velocity, Damage(npc));
}
