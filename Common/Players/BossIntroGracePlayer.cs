using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vanilla.Bosses;

namespace Wispbound.Common.Players;

public sealed class BossIntroGracePlayer : ModPlayer
{
	public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot) => !BossIntroGrace.Covers(Player);

	public override bool CanBeHitByProjectile(Projectile proj) => !BossIntroGrace.Covers(Player);
}
