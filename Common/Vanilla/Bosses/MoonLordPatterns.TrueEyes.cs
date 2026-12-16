using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	public partial class MoonLordPatterns
	{
		private const int DashAim = 45, DashRun = 22, DashRest = 20, Glide = 40;
		private const float DashSpeed = 40f;

		private static List<NPC> TrueEyes() {
			List<NPC> eyes = new();
			foreach (NPC part in Main.ActiveNPCs)
				if (part.type == NPCID.MoonLordFreeEye) eyes.Add(part);
			return eyes;
		}

		// One after another, each locks its path on the player, shows it and then rushes along it.
		private void EyeDashes() => Volley(3, 1, 35, (npc, target, turn) => {
			List<NPC> eyes = TrueEyes();
			if (turn >= eyes.Count) return;
			NPC eye = eyes[turn];
			Carry(npc, eye, Toward(eye.Center, target.Center) * DashSpeed, DashAim, DashRun, DashAim + DashRun + DashRest, BoltDamage);
		});

		// The eyes close a triangle around the player and fire inwards from its corners.
		private void EyeTriangle(NPC npc, Player target) {
			List<NPC> eyes = TrueEyes();
			float start = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < eyes.Count; i++) {
				Vector2 corner = target.Center + (start + i * MathHelper.TwoPi / eyes.Count).ToRotationVector2() * 420f;
				Carry(npc, eyes[i], (corner - eyes[i].Center) / Glide, 0, Glide, Glide + 100, 0);
			}
			Volley(3, Glide + 10, 30, (boss, aim, _) => {
				foreach (NPC eye in TrueEyes())
					Dart(boss, BossStyles.PhantasmEye, eye.Center, Toward(eye.Center, aim.Center) * 10f, 25, BoltDamage);
			});
		}
	}
}
