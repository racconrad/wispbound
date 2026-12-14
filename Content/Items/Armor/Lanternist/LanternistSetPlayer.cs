using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Armor.Lanternist
{
	// Full set: taking a hit releases a ghost-fire pulse that damages and haunts nearby enemies.
	public class LanternistSetPlayer : ModPlayer
	{
		private const float PulseRadius = 160f;
		private const int PulseDamage = 30;
		private const int PulseCooldown = 600;

		internal bool SetEquipped;
		private int _cooldown;

		public override void ResetEffects() => SetEquipped = false;

		public override void UpdateDead() {
			SetEquipped = false;
			_cooldown = 0;
		}

		public override void PostUpdate() {
			if (_cooldown > 0)
				_cooldown--;
			if (SetEquipped && !Main.dedServ && !Player.dead && !Player.invis)
				LanternistSetFx.Idle(Player);
		}

		public override void OnHurt(Player.HurtInfo info) {
			if (!SetEquipped || _cooldown > 0 || Player.whoAmI != Main.myPlayer)
				return;

			_cooldown = PulseCooldown;
			SoundEngine.PlaySound(SoundID.Item25 with { Pitch = -0.3f, Volume = 0.6f }, Player.Center);
			LanternistSetFx.Pulse(Player.Center, PulseRadius);

			int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(PulseDamage);
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy() || npc.DistanceSQ(Player.Center) > PulseRadius * PulseRadius)
					continue;
				Common.Resonance.Resonance.Apply(npc, Mark.Haunt, Player.whoAmI, damage);
				Player.ApplyDamageToNPC(npc, damage, 6f, npc.Center.X < Player.Center.X ? -1 : 1);
			}
		}
	}
}
