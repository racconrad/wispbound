using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Common.Systems.Sky
{
	public partial class IriyPlayer : ModPlayer
	{
		public bool FulminantPlume;
		public bool StaticTuningFork;
		public bool TwinChoirCharm;
		public bool DownfeatherCloak;
		public bool IriyWings;
		public bool JoyfulLift;
		public bool RaptureDaze;
		public bool SorrowWeight;

		public override void ResetEffects() {
			FulminantPlume = false;
			StaticTuningFork = false;
			TwinChoirCharm = false;
			DownfeatherCloak = false;
			IriyWings = false;
			JoyfulLift = false;
			RaptureDaze = false;
			SorrowWeight = false;
		}

		public override void UpdateDead() => ResetAccessoryTimers();

		public override void PostUpdateEquips() {
			bool airborne = Math.Abs(Player.velocity.Y) > 0.05f;
			ResonancePlayer rp = Player.GetModPlayer<ResonancePlayer>();

			if (FulminantPlume && airborne)
				rp.reactionDamageMult += 0.2f;

			UpdateSkyAccessories(rp);

			if (JoyfulLift) {
				Player.slowFall = true;
				Player.moveSpeed += 0.12f;
			}
			if (RaptureDaze && !Player.controlDown) {
				Player.gravity *= 0.55f;
				if (Player.velocity.Y > 2.2f) Player.velocity.Y = 2.2f;
			}
			if (SorrowWeight) {
				Player.gravity *= 1.35f;
				Player.moveSpeed -= 0.12f;
			}
		}
	}
}
