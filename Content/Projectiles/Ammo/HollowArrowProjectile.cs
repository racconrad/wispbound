using Terraria;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Ammo
{
	public class HollowArrowProjectile : ResonantArrowProjectile
	{
		public override Mark Mark => Mark.Void;

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
			modifiers.ArmorPenetration += 8f;
	}
}
