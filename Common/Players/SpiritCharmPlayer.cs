using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Armor.Lanternist;
using Wispbound.Content.Projectiles;

namespace Wispbound.Common.Players
{
	// While the Spirit Charm is worn, fae fires gather around the player one at a time (CharmFire hunts with them).
	public class SpiritCharmPlayer : ModPlayer
	{
		private const int BaseFires = 3;
		private const int RechargeTicks = 150;
		private const int FireDamage = 22;

		public bool CharmEquipped;
		private int _recharge;

		public int MaxFires => Player.GetModPlayer<LanternistSetPlayer>().SetEquipped ? BaseFires + 1 : BaseFires;

		public override void ResetEffects() => CharmEquipped = false;

		public override void UpdateDead() => _recharge = 0;

		public override void PostUpdate() {
			if (!CharmEquipped || Player.whoAmI != Main.myPlayer)
				return;

			int type = ModContent.ProjectileType<CharmFire>();
			int slot = FreeSlot(type);
			if (slot < 0) {
				_recharge = 0;
				return;
			}
			if (++_recharge < RechargeTicks)
				return;

			_recharge = 0;
			int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(FireDamage);
			int index = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, type, damage, 1f, Player.whoAmI, slot);
			if (index < Main.maxProjectiles) {
				var mark = Main.projectile[index].GetGlobalProjectile<ResonanceGlobalProjectile>();
				mark.Mark = Mark.Haunt;
				mark.Ineligible = false;
			}
			if (!Main.dedServ)
				SoundEngine.PlaySound(SoundID.Item8 with { Pitch = 0.35f, Volume = 0.4f }, Player.Center);
		}

		private int FreeSlot(int type) {
			// sized for the set bonus: a fourth fire can outlive the armor by a tick
			bool[] used = new bool[BaseFires + 1];
			foreach (Projectile projectile in Main.ActiveProjectiles) {
				if (projectile.owner == Player.whoAmI && projectile.type == type && projectile.ai[1] == 0f)
					used[(int)projectile.ai[0]] = true;
			}
			int slot = Array.IndexOf(used, false);
			return slot < MaxFires ? slot : -1;
		}
	}
}
