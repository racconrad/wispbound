using Terraria;
using Terraria.ID;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Wispite
{
	public class BeadWhipLash : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetStaticDefaults() => ProjectileID.Sets.IsAWhip[Type] = true;

		public override void SetDefaults() {
			Projectile.DefaultToWhip();
			Projectile.WhipSettings.Segments = 20;
			Projectile.WhipSettings.RangeMultiplier = 1f;
		}

		public override bool PreDraw(ref Color lightColor) {
			BogLashWhip.DrawSegments(Projectile);
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			Player player = Main.player[Projectile.owner];
			player.MinionAttackTargetNPC = target.whoAmI;
			player.GetModPlayer<BeadTagPlayer>().Tag(target.whoAmI);
			Projectile.damage = System.Math.Max(1, (int)(Projectile.damage * 0.7f));
		}
	}
}
