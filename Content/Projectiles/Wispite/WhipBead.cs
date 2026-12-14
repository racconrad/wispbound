using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Wispite
{
	// Bounces between enemies, three hits in all.
	public class WhipBead : ModProjectile
	{
		private const float Speed = 10f, Range = 480f;
		private static readonly Color Teal = new(90, 235, 215);

		public override string Texture => "Terraria/Images/Projectile_0";

		public override bool PreDraw(ref Color lightColor) => false;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 180;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			WispFlame.Emit(Projectile.Center, -Projectile.velocity * 0.1f, Teal, 0.6f, 1, 2f);
			NPC nearest = null;
			float best = Range;
			foreach (NPC npc in Main.ActiveNPCs) {
				float distance = npc.Distance(Projectile.Center);
				if (distance >= best || !npc.CanBeChasedBy() || Projectile.localNPCImmunity[npc.whoAmI] != 0) continue;
				(nearest, best) = (npc, distance);
			}
			if (nearest != null)
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(nearest.Center) * Speed, 0.2f);
		}
	}
}
