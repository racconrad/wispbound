using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Spears;

// Hold the right button to gather a lunge; release to dash at the cursor behind the point.
public class SpearPlayer : ModPlayer
{
	private const int Charge = 60, Cooldown = 180;

	internal int Tips, Lunging;
	private int held, rest;

	public override void SetControls() {
		if (Player.whoAmI != Main.myPlayer) return;
		if (rest > 0) rest--;
		if (Lunging > 0) Lunging--;
		bool spear = SpearRules.Live(Player.HeldItem) && !Player.mouseInterface && !Player.dead && !Player.CCed
			&& !Player.tileInteractionHappened && !Main.HoveringOverAnNPC && !Main.SmartInteractShowingGenuine && Player.talkNPC < 0;
		if (spear && rest == 0 && Player.controlUseTile && !Player.controlUseItem && Player.itemAnimation == 0) {
			if (++held == Charge) {
				SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);
				new RingParticle(Player.MountedCenter, Color.White, 6f, 44f, 16).Emit();
			}
			else if (held < Charge && held % 6 == 0)
				new SparkParticle(Player.MountedCenter + Main.rand.NextVector2CircularEdge(34f, 34f), Vector2.Zero, new Color(255, 225, 140), 0.9f, 14, 0.9f).Emit();
			return;
		}
		if (spear && held >= Charge && !Player.controlUseTile && Player.itemAnimation == 0) {
			Vector2 aim = (Main.MouseWorld - Player.MountedCenter).SafeNormalize(Vector2.UnitX * Player.direction);
			Player.velocity = aim * 12f;
			Player.controlUseItem = true;
			Lunging = 30;
			rest = Cooldown;
			SoundEngine.PlaySound(SoundID.Item71, Player.Center);
			for (int i = 0; i < 18; i++)
				new SparkParticle(Player.Center, -aim.RotatedByRandom(0.5f) * Main.rand.NextFloat(3f, 10f), new Color(255, 215, 110), 1f, 22, 0.93f).Emit();
		}
		held = 0;
	}

	public override void OnHurt(Player.HurtInfo info) => Tips = 0;
}
