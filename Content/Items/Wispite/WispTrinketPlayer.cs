using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Armor.Wispite;

namespace Wispbound.Content.Items.Wispite
{
	// Wisp flames of the rosary (timed) and of the whip knot (on whip hits).
	public class WispTrinketPlayer : ModPlayer
	{
		private const int RosaryCooldown = 180, KnotCooldown = 60;
		private const float Range = 480f;
		internal int Rosary, Knot;
		private int rosaryWait, knotWait;

		public override void ResetEffects() => Rosary = Knot = 0;

		public override void PostUpdate() {
			if (knotWait > 0) knotWait--;
			if (rosaryWait > 0) rosaryWait--;
			if (Rosary == 0 || rosaryWait > 0 || Player.dead || Player.whoAmI != Main.myPlayer) return;

			NPC[] prey = Main.npc.Take(Main.maxNPCs)
				.Where(n => n.active && n.CanBeChasedBy() && n.Distance(Player.Center) < Range)
				.OrderBy(n => n.DistanceSQ(Player.Center)).ToArray();
			if (prey.Length == 0) return;

			rosaryWait = RosaryCooldown;
			int count = 1 + (Rosary == 3 ? 1 : 0) + (Player.GetModPlayer<WispiteSetPlayer>().SetEquipped ? 1 : 0);
			int damage = (int)Player.GetTotalDamage(DamageClass.Melee).ApplyTo(Rosary == 1 ? 20 : Rosary == 2 ? 30 : 60);
			Loose(count, damage, Rosary >= 2, prey[0].whoAmI);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (Knot == 0 || knotWait > 0 || !ProjectileID.Sets.IsAWhip[proj.type]) return;
			knotWait = KnotCooldown;
			Loose(Knot == 3 ? 2 : 1, System.Math.Max(1, damageDone / 2), Knot >= 2, target.whoAmI);
		}

		// The first flame hunts whatever is closest; the rest skip the first enemy so they spread out.
		private void Loose(int count, int damage, bool marks, int first) {
			for (int i = 0; i < count; i++)
				Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, new Vector2((i - (count - 1) / 2f) * 3f, -5f),
					ModContent.ProjectileType<WispiteFlame>(), damage, 1f, Player.whoAmI, i == 0 ? -1 : first, marks ? 1 : 0);
		}
	}
}
