using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Abyss;

namespace Wispbound.Content.Projectiles.Abyss
{
	// Long-lived hazards of the Sovereign: they must not outlast it.
	public abstract class SovereignHazard : ModProjectile
	{
		protected abstract int Life { get; }
		protected int Age => Life - Projectile.timeLeft;

		public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 2000;

		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.hostile = true;
			Projectile.aiStyle = -1;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Life;
			CooldownSlot = ImmunityCooldownID.Bosses;
		}

		public override void AI() {
			if (!NPC.AnyNPCs(ModContent.NPCType<HollowSovereign>())) {
				Projectile.Kill();
				return;
			}
			Behave();
		}

		protected virtual void Behave() { }

		// The deep is unlit: hazards must stay readable.
		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
