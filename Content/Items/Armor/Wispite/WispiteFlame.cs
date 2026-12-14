using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Items.Armor.Wispite
{
	// ai[0] is the enemy just struck (-1 for none), ai[1] is 1 when the flame also marks.
	// Hops up from the enemy that was hit, then seeks another one; alone, it comes back down on the same one.
	public class WispiteFlame : ModProjectile
	{
		private const int Life = 90, Rise = 12;
		private const float Range = 480f, Speed = 11f;
		private static readonly Color Teal = new(90, 235, 215);

		// Only particles are drawn.
		public override string Texture => "Terraria/Images/Projectile_0";

		public override bool PreDraw(ref Color lightColor) => false;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Default;
			Projectile.timeLeft = Life;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
		}

		public override bool? CanHitNPC(NPC target) => Projectile.timeLeft > Life - Rise ? false : null;

		public override void AI() {
			WispFlame.Emit(Projectile.Center, -Projectile.velocity * 0.15f, Teal, 0.8f, 1, 3f);
			Lighting.AddLight(Projectile.Center, Teal.ToVector3() * 0.5f);
			if (Projectile.timeLeft > Life - Rise) {
				Projectile.velocity *= 0.9f;
				return;
			}
			if (Prey((int)Projectile.ai[0]) is { } prey)
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(prey.Center) * Speed, 0.15f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.ai[1] == 1f)
				Common.Resonance.Resonance.Apply(target, Common.Resonance.Mark.Haunt, Projectile.owner, damageDone);
		}

		private NPC Prey(int struck) {
			NPC nearest = null;
			float best = Range;
			foreach (NPC npc in Main.ActiveNPCs) {
				float distance = npc.Distance(Projectile.Center);
				if (npc.whoAmI == struck || distance >= best || !npc.CanBeChasedBy()) continue;
				(nearest, best) = (npc, distance);
			}
			return nearest ?? (struck >= 0 && Main.npc[struck].CanBeChasedBy() ? Main.npc[struck] : null);
		}
	}
}
