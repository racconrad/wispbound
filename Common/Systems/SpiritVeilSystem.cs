using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Common.Systems
{
	public class SpiritVeilSystem : ModSystem
	{
		public static bool VeilActive;
		private bool wasDayTime;
		private double lastTime;

		public override void OnWorldLoad() {
			VeilActive = false;
			wasDayTime = Main.dayTime;
			lastTime = Main.time;
		}

		public override void OnWorldUnload() {
			VeilActive = false;
			wasDayTime = true;
			lastTime = 0;
		}

		public override void PostUpdateWorld() {
			if (Main.netMode == NetmodeID.MultiplayerClient)
				return;

			bool dusk = !Main.dayTime && (wasDayTime || Main.time < lastTime);
			wasDayTime = Main.dayTime;
			lastTime = Main.time;

			if (Main.dayTime) {
				SetActive(false);
			}
			else if (dusk && !VeilActive && NPC.downedBoss1 && !Main.bloodMoon && !Main.eclipse && !Moon.BlueMoon.Active && !Moon.StarNight.Active && Main.rand.NextBool(6)) {
				SetActive(true);
			}
		}

		public static void SetActive(bool active) {
			if (Main.netMode == NetmodeID.MultiplayerClient || VeilActive == active)
				return;
			if (active && EventSystem.Busy)
				return;

			VeilActive = active;
			string key = active ? "Mods.Wispbound.Common.VeilRises" : "Mods.Wispbound.Common.VeilFades";
			if (Main.netMode == NetmodeID.Server) {
				ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), new Color(100, 230, 255));
				NetMessage.SendData(MessageID.WorldData);
			}
			else {
				Main.NewText(Language.GetTextValue(key), 100, 230, 255);
			}
		}

		public override void SaveWorldData(TagCompound tag) {
			if (VeilActive) tag["spiritVeil"] = true;
		}

		public override void LoadWorldData(TagCompound tag) => VeilActive = tag.GetBool("spiritVeil");

		public override void NetSend(BinaryWriter writer) {
			writer.Write(VeilActive);
		}

		public override void NetReceive(BinaryReader reader) {
			VeilActive = reader.ReadBoolean();
		}

		public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
			if (!VeilActive)
				return;

			tileColor = Color.Lerp(tileColor, new Color(145, 195, 215), 0.15f);
			backgroundColor = Color.Lerp(backgroundColor, new Color(110, 100, 175), 0.25f);
		}
	}
}
