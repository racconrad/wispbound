using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Common.Vfx.Bosses;

internal static partial class BossProjectileVfx
{
	private static void Songbirds(Projectile p) {
		Color gold = BossColors.Alkonost;
		Color indigo = BossColors.Sirin;
		float age = p.localAI[0];
		switch (p.ModProjectile) {
			case JoyNoteProj:
				new RibbonParticle(p.Center, -p.velocity * 0.22f - Vector2.UnitY, gold, 2f, 12, curl: 0.12f).Emit();
				break;
			case DawnChordProj:
				bool singing = age >= Math.Max(42f, p.ai[0]);
				float y = p.position.Y + (Main.GameUpdateCount / 6 % 9) * (p.height / 8f);
				new SparkParticle(new Vector2(p.Center.X, y), -Vector2.UnitY * (singing ? 3f : 0.5f),
					gold * (singing ? 0.7f : 0.3f), singing ? 1.08f : 0.45f, 8).Emit();
				break;
			case JoyGlissandoProj:
				// Keep the 148-pixel rest completely free of added particles, including their short trails.
				bool active = age >= Math.Max(36f, p.ai[2]);
				float dir = p.ai[1] >= 0 ? 1f : -1f;
				for (int side = -1; side <= 1; side += 2) {
					Vector2 edge = p.Center + new Vector2(p.ai[0] + side * 90f, 0f);
					new RibbonParticle(edge, new Vector2(0f, dir * (active ? 2f : 0.5f)),
						gold * (active ? 0.7f : 0.3f), 2f, 8, curl: 0f).Emit();
				}
				break;
			case SorrowTearProj:
				bool released = age >= Math.Max(36f, p.ai[0]);
				Color tear = Math.Abs(p.ai[2]) > 1.5f && p.localAI[1] > 0 ? gold : indigo;
				new GlowParticle(p.Center, Vector2.UnitY * (released ? 0.6f : 0.2f), tear * 0.65f,
					0.65f, 10).Emit();
				break;
			case SorrowDirgeProj:
				Vector2 sway = new(0f, p.ai[0] >= 0 ? 1f : -1f);
				new RibbonParticle(p.Center, age < 42 ? -sway * 0.5f : -p.velocity * 0.2f,
					indigo * 0.7f, 2.5f, 14, curl: 0.08f * sway.Y).Emit();
				break;
			case SorrowBellProj:
				if (p.ai[0] == 0f) {
					Vector2 off = new(0f, 12f - Math.Clamp(age / Math.Max(36f, p.ai[1]), 0f, 1f) * 24f);
					new GlowParticle(p.Center + off, Vector2.Zero, indigo * 0.5f, 0.7f, 8).Emit();
				}
				else {
					new RibbonParticle(p.Bottom, -p.velocity * 0.15f, p.ai[2] >= 1 ? gold : indigo,
						2f, 10, curl: 0f).Emit();
				}
				break;
		}
	}
}
