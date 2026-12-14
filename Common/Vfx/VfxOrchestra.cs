using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Drawing;

namespace Wispbound.Common.Vfx;

// Bounded client-only vanilla ParticleOrchestrator bursts per Resonance mark.
internal static class VfxOrchestra
{
	private const int MaxPerTick = 6;
	private static ulong lastTick = ulong.MaxValue;
	private static int budget;

	public static void Play(Vector2 center, Vector2 velocity, VfxStyle style, VfxBeat beat) {
		if (Main.dedServ || style is VfxStyle.Default or VfxStyle.Neutral) return;
		if (beat is VfxBeat.Spawn) return;
		if (!VfxArt.Visible(center, 140f)) return;

		if (lastTick != Main.GameUpdateCount) {
			lastTick = Main.GameUpdateCount;
			budget = MaxPerTick;
		}
		if (budget <= 0) return;
		budget--;

		ParticleOrchestraType type = style switch {
			VfxStyle.Haunt => ParticleOrchestraType.StardustPunch,
			VfxStyle.Spore => ParticleOrchestraType.TerraBlade,
			VfxStyle.Shard => ParticleOrchestraType.RainbowRodHit,
			VfxStyle.Static => beat >= VfxBeat.Phase ? ParticleOrchestraType.StellarTune : ParticleOrchestraType.Keybrand,
			VfxStyle.Void => beat is VfxBeat.Death or VfxBeat.Phase or VfxBeat.Dissolve
				? ParticleOrchestraType.BlackLightningHit
				: ParticleOrchestraType.BlackLightningSmall,
			_ => ParticleOrchestraType.Keybrand,
		};

		ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, type, new ParticleOrchestraSettings {
			PositionInWorld = center,
			MovementVector = velocity,
		});
	}
}
