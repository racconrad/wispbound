using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Abyss;

// The two shadow effects of the armour: a quick pulse at key moments and the slow release when a piece breaks.
internal static class SovereignShade
{
	// The piece's silhouette swells and fades once: used on landing, impact and cracking, never as a constant glow.
	public static void Pulse(Vector2 at, string path, int state, float rotation) {
		if (!Main.dedServ)
			new SovereignShadeParticle(at, Vector2.Zero, path, state, rotation, 20, 1.22f, 0.7f, 0.9f).Emit();
	}

	// The shadow leaves the broken piece: three silhouettes rise at different speeds and thin out into smoke.
	public static void Release(Vector2 at, string path, float rotation, float width, float height) {
		if (Main.dedServ)
			return;
		new SovereignShadeParticle(at, new Vector2(0f, -0.7f), path, SovereignRules.Broken, rotation, 70, 1.25f, 0.85f, 0.7f).Emit();
		new SovereignShadeParticle(at, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -1.1f), path, SovereignRules.Broken, rotation, 92, 1.5f, 0.55f, 0.5f).Emit();
		new SovereignShadeParticle(at, new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -1.6f), path, SovereignRules.Broken, rotation, 112, 1.85f, 0.32f, 0.3f).Emit();
		for (int i = 0; i < 12; i++) {
			Vector2 from = at + new Vector2(Main.rand.NextFloat(-0.5f, 0.5f) * width, Main.rand.NextFloat(-0.5f, 0.5f) * height);
			SovereignFx.Wisp(from);
			if (i % 3 == 0)
				new SparkParticle(from, new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -Main.rand.NextFloat(1.5f, 3.5f)), SovereignFx.Cyan, 0.7f, 40, 0.97f, -0.02f).Emit();
		}
	}
}
