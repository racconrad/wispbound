using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Common.Players
{
	// Floaty extra jump that bursts fairy dust beneath the player and marks nearby foes with Haunt.
	public class FaeJump : ExtraJump
	{
		private const float BurstRadius = 128f;

		public override Position GetDefaultPosition() => new After(BlizzardInABottle);

		public override float GetDurationMultiplier(Player player) => 1.4f;

		public override void OnStarted(Player player, ref bool playSound) {
			if (!Main.dedServ) {
				for (int i = 0; i < 14; i++) {
					VfxArt.SpawnDust(player.Bottom + new Vector2(Main.rand.NextFloat(-10f, 10f), Main.rand.NextFloat(-4f, 0f)),
						new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), Main.rand.NextFloat(0.5f, 2.5f)), DustID.TintableDustLighted, new Color(255, 156, 240), 1f, ambient: false);
				}
			}

			if (player.whoAmI != Main.myPlayer)
				return;

			ResonancePlayer rp = player.GetModPlayer<ResonancePlayer>();
			if (!rp.ConsumeFaeJumpBurst())
				return;

			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item25 with { Pitch = 0.3f, Volume = 0.5f }, player.Bottom);
				ResonanceVisualSystem.AddRing(player.Bottom, Common.Resonance.Resonance.ColorFor(Mark.Haunt), BurstRadius);
			}

			float rSq = BurstRadius * BurstRadius;
			int dmg = Main.hardMode ? 24 : 12;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy() || Vector2.DistanceSquared(npc.Center, player.Bottom) > rSq)
					continue;
				Common.Resonance.Resonance.Apply(npc, Mark.Haunt, player.whoAmI, dmg);
			}
		}

		public override void ShowVisuals(Player player) {
			if (!Main.dedServ && Main.rand.NextBool(2)) {
				VfxArt.SpawnDust(player.Bottom + new Vector2(Main.rand.NextFloat(-8f, 8f), Main.rand.NextFloat(-4f, 0f)),
					new Vector2(0f, 1.5f), DustID.TintableDustLighted, Common.Resonance.Resonance.ColorFor(Mark.Haunt), 1f);
			}
		}
	}
}
