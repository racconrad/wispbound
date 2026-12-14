using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Sky
{
	public class AlkonostNoteProj : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Static;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 110;
			Projectile.tileCollide = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 18;
		}

		public override void AI() {
			Projectile.ai[0]++;
			Projectile.velocity.Y = Math.Max(Projectile.velocity.Y - 0.045f, -5.5f);
			Projectile.rotation = MathF.Sin(Projectile.ai[0] * 0.22f) * 0.2f;
			Lighting.AddLight(Projectile.Center, 0.45f, 0.38f, 0.14f);

			if (Projectile.ai[1] > 0f) Projectile.ai[1]--;
			if (Projectile.ai[0] % 14 == 0 && Projectile.ai[1] <= 0f)
				TryHarmonicArc();
		}

		private void TryHarmonicArc() {
			int myType = Projectile.type;
			for (int i = Projectile.whoAmI + 1; i < Main.maxProjectiles; i++) {
				Projectile other = Main.projectile[i];
				if (!other.active || other.type != myType || other.owner != Projectile.owner || other.ai[1] > 0f)
					continue;
				if (Vector2.DistanceSquared(Projectile.Center, other.Center) > 128f * 128f)
					continue;

				Projectile.ai[1] = 28f;
				other.ai[1] = 28f;
				FireChordLine(Projectile.Center, other.Center);
				break;
			}
		}

		private void FireChordLine(Vector2 a, Vector2 b) {
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.45f, Volume = 0.35f }, (a + b) * 0.5f);
				ResonanceVisualSystem.AddArc(a, b, BossColors.Alkonost);
			}
			if (Projectile.owner != Main.myPlayer) return;
			int chordDmg = Math.Max(1, (int)(Projectile.damage * 0.65f));
			float unused = 0f;
			for (int n = 0; n < Main.maxNPCs; n++) {
				NPC npc = Main.npc[n];
				if (!npc.active || npc.friendly || npc.dontTakeDamage || !npc.CanBeChasedBy()) continue;
				if (!Collision.CheckAABBvLineCollision(npc.position, npc.Size, a, b, 14f, ref unused)) continue;
				int dir = npc.Center.X >= a.X ? 1 : -1;
				npc.SimpleStrikeNPC(chordDmg, dir, false, 1f, DamageClass.Magic);
				Common.Resonance.Resonance.Apply(npc, Mark.Static, Projectile.owner, chordDmg);
			}
		}
	}
}
