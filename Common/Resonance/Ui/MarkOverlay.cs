using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace Wispbound.Common.Resonance.Ui
{
	// Coloured aura over every marked enemy; it blinks during its last second.
	public class MarkOverlay : ModSystem
	{
		private readonly LegacyGameInterfaceLayer layer = new(
			"Wispbound: Resonance Marks",
			() => { DrawMarks(); return true; },
			InterfaceScaleType.Game);

		public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			int idx = layers.FindIndex(l => l.Name.Equals("Vanilla: Entity Health Bars"));
			if (idx >= 0) layers.Insert(idx, layer);
		}

		private static void DrawMarks() {
			if (Main.gameMenu) return;
			Rectangle screen = new((int)Main.screenPosition.X - 100, (int)Main.screenPosition.Y - 100,
				Main.screenWidth + 200, Main.screenHeight + 200);
			float t = Main.GlobalTimeWrappedHourly;

			foreach (NPC npc in Main.ActiveNPCs) {
				if ((npc.realLife >= 0 && npc.realLife != npc.whoAmI) || !npc.Hitbox.Intersects(screen)) continue;
				ResonanceGlobalNPC state = npc.GetGlobalNPC<ResonanceGlobalNPC>();
				int ticks = state.slotTicks[0];
				if (ticks <= 0 || state.slotMarks[0] == Mark.None) continue;
				Vector2 half = Vector2.Clamp(npc.Size * 0.5f, new Vector2(14f), new Vector2(90f));
				Vector2 center = Main.ReverseGravitySupport(npc.Center - Main.screenPosition + new Vector2(0f, npc.gfxOffY));
				MarkAura.Draw(Main.spriteBatch, state.slotMarks[0], center, half, t, ticks);
			}
		}
	}
}
