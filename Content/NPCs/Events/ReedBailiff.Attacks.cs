using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Systems.Events;
using Wispbound.Common.Vanilla.Bosses;

namespace Wispbound.Content.NPCs.Events;

public partial class ReedBailiff
{
	// The mire answers him: marked geysers burst from the floor one after another, walking toward the debtor.
	private void SurgeTide(Player target) {
		if (Timer == 0) {
			BossAudio.Play(BossAudio.ReedBailiffTide, NPC.Center);
			if (Server) {
				int count = SecondPhase ? 5 : 3;
				float side = target.Center.X >= NPC.Center.X ? -1f : 1f;
				for (int i = 0; i < count; i++) {
					Vector2 ground = EventWorld.Ground(target.Center.X + side * (count / 2 - i) * 110f, target.Bottom.Y - 80f);
					BossPatternNPC.Line(NPC, Projectiles.VanillaBoss.BossStyles.Geyser, ground, -Vector2.UnitY, 220f, 45 + i * 14, 13);
				}
			}
		}
		if (Timer >= 125)
			Enter(Stride);
	}

	private void CastNet(Player target) {
		const int WindUp = 45, Flight = 55;
		if (Timer < WindUp)
			PartVfx.Charge(NPC.Top, VfxStyle.Spore, VfxPalette.For(this), Timer / (float)WindUp, 50f);
		if (Timer == WindUp) {
			BossAudio.Play(BossAudio.ReedBailiffSplash with { Pitch = 0.15f }, NPC.Center);
			Vector2 to = target.Center - NPC.Top;
			PartVfx.Cast(NPC.Top, to, VfxStyle.Spore, VfxPalette.For(this), 1.3f);
			var velocity = new Vector2(to.X / Flight, to.Y / Flight - SeizureNet.Gravity * Flight / 2f);
			Fire(ModContent.ProjectileType<SeizureNet>(), NPC.Top, velocity, 9);
		}
		if (Timer >= 92)
			Enter(Stride);
	}

	private void RollMillstones(Player target) {
		if (Timer == 0) {
			BossAudio.Play(BossAudio.ReedBailiffMillstone, NPC.Bottom);
			if (Server) {
				int stone = ModContent.ProjectileType<BailiffMillstone>();
				float rebound = SecondPhase ? 1f : 0f;
				for (int side = -1; side <= 1; side += 2) {
					Vector2 spot = EventWorld.Ground(target.Center.X + side * 360f, target.Bottom.Y - 100f) - new Vector2(0f, 22f);
					Fire(stone, spot, Vector2.Zero, 14, -side, rebound);
				}
			}
		}
		if (Timer >= 120)
			Enter(Stride);
	}
}
