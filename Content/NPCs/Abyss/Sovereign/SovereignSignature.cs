using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Abyss;

// Every piece sheds its own kind of particle: when it forms, while it idles and when it breaks.
internal static class SovereignSignature
{
	private static readonly Color Soot = new(18, 36, 48);
	private static readonly Color Dust = new(118, 108, 104);
	private static readonly Color Metal = new(255, 226, 160);

	public static void Burst(PieceKind kind, Vector2 at, float power) {
		if (Main.dedServ)
			return;
		int n = System.Math.Max(1, (int)(10 * power));
		for (int i = 0; i < n; i++) {
			Vector2 scatter = Main.rand.NextVector2Circular(22f, 22f);
			switch (kind) {
				case PieceKind.Helmet:
					// Soul embers that climb out of the visor.
					new SparkParticle(at + scatter, new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), -Main.rand.NextFloat(1.2f, 3.2f)),
						i % 3 == 0 ? SovereignFx.Pale : SovereignFx.Cyan, Main.rand.NextFloat(0.6f, 0.9f), 44, 0.97f, -0.02f).Emit();
					break;
				case PieceKind.ShoulderL:
					new ShardParticle(at + scatter, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(2f, 6f) * power,
						SovereignFx.Pale, Main.rand.NextFloat(0.8f, 1.3f), 34, 0.93f, 0.1f).Emit();
					break;
				case PieceKind.ShoulderR:
					new SmokeParticle(at + scatter, Main.rand.NextVector2Circular(1.4f, 1.4f) * power, Soot,
						0.5f, Main.rand.NextFloat(1.4f, 2.2f), 54, 0.95f, -0.03f).Emit();
					break;
				case PieceKind.Skirt:
					Terraria.Dust.NewDustPerfect(at + scatter, DustID.Stone, new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(0.5f, 3f)) * power,
						0, default, Main.rand.NextFloat(1f, 1.7f));
					if (i % 3 == 0)
						new SmokeParticle(at + scatter, new Vector2(0f, 0.4f), Dust, 0.6f, 1.6f, 60, 0.96f, 0.01f).Emit();
					break;
				case PieceKind.Sword:
					new SparkParticle(at + scatter, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 9f) * power,
						Metal, Main.rand.NextFloat(0.7f, 1.1f), 26, 0.9f, 0.14f).Emit();
					break;
				default:
					if (i % 4 == 0)
						new RingParticle(at, SovereignFx.Cyan, 16f, 70f + 30f * power, 22, 0f, new Vector2(1f, 0.45f)).Emit();
					Terraria.Dust.NewDustPerfect(at + scatter, DustID.Stone, Main.rand.NextVector2Circular(6f, 6f) * power, 0, default, Main.rand.NextFloat(1.2f, 2f));
					break;
			}
		}
	}

	// The hollow ring of the chest breathes pale motes inward.
	public static void Ring(Vector2 center, float power) {
		if (Main.dedServ)
			return;
		for (int i = 0; i < System.Math.Max(1, (int)(4 * power)); i++) {
			Vector2 from = center + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(50f, 90f);
			new SparkParticle(from, (center - from) * 0.07f, SovereignFx.Pale, Main.rand.NextFloat(0.6f, 0.9f), 20, 0.93f).Emit();
		}
	}
}
