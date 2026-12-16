using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	public partial class MoonLordPatterns
	{
		// Eyes open in a ring around the player and look at them one after another, each flying at where they stood.
		private static void Eyes(NPC npc, Player target) {
			int count = Health(npc) < Second ? 16 : 12;
			float start = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < count; i++) {
				Vector2 at = target.Center + (start + i * MathHelper.TwoPi / count).ToRotationVector2() * 340f;
				Dart(npc, BossStyles.PhantasmEye, at, (target.Center - at).SafeNormalize(Vector2.UnitY) * 11f, 40 + i * 7, BoltDamage);
			}
		}

		// Three stars of beams in a row, each centred where the player has run to.
		private void Converges() => Volley(3, 1, 40, (npc, target, _) => {
			int count = Health(npc) < Second ? 4 : 3;
			float start = Main.rand.NextFloat(MathHelper.Pi);
			for (int i = 0; i < count; i++)
				Across(npc, BossStyles.PhantasmLine, target.Center, (start + i * MathHelper.Pi / count).ToRotationVector2(), 42 + i * 8, LineDamage);
		});

		// Rings of bolts, the gap of each one turned away from the last.
		private void BoltRings() {
			int first = Main.rand.Next(30);
			Volley(3, 1, 40, (npc, _, wave) => {
				const int Count = 30;
				int gap = (first + wave * 7) % Count;
				for (int i = 0; i < Count; i++) {
					int fromGap = (i - gap + Count) % Count;
					if (fromGap <= 2 || fromGap >= Count - 2) continue;
					Vector2 dir = (i * MathHelper.TwoPi / Count).ToRotationVector2();
					Dart(npc, BossStyles.MoonBolt, npc.Center + dir * 160f, dir * 6.5f, 30, BoltDamage);
				}
			});
		}

		// Vertical beams first, horizontal ones half a second later: the safe cell has to be left and found again.
		private static void Grid(NPC npc, Player target) {
			float shift = Main.rand.NextFloat(-80f, 80f);
			for (int i = -4; i <= 4; i++) {
				Across(npc, BossStyles.PhantasmLine, target.Center + new Vector2(i * 190f + shift, 0f), Vector2.UnitY, 50, LineDamage);
				Across(npc, BossStyles.PhantasmLine, target.Center + new Vector2(0f, i * 180f - shift), Vector2.UnitX, 85, LineDamage);
			}
		}

		// Five arms of bolts that turn while they leave the core.
		private static void Spiral(NPC npc) {
			float start = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < 70; i++) {
				Vector2 dir = (start + i % 5 * MathHelper.TwoPi / 5f + i / 5 * 0.24f).ToRotationVector2();
				Dart(npc, BossStyles.MoonBolt, npc.Center + dir * 150f, dir * 6f, 20 + i / 5 * 8, BoltDamage);
			}
		}

		// Its own phantasmal bolts, from every hand and the head at once.
		private void Barrage() => Volley(10, 10, 13, (npc, target, _) => {
			foreach (NPC part in Main.ActiveNPCs) {
				// A destroyed hand or head stays as a socket, in a negative state, and stays silent.
				if (part.type is not (NPCID.MoonLordHand or NPCID.MoonLordHead) || (int)part.ai[3] != npc.whoAmI || part.ai[0] < 0f) continue;
				Shot(npc, ProjectileID.PhantasmalBolt, part.Center, Toward(part.Center, target.Center) * 7f, BoltDamage);
			}
			Shot(npc, ProjectileID.PhantasmalBolt, npc.Center, Toward(npc.Center, target.Center) * 8f, BoltDamage);
		});
	}
}
