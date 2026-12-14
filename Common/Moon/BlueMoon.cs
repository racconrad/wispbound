using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Systems;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Common.Moon;

// The blue moon: a night as likely as a blood moon, when the dead walk and whatever hunts comes out stronger.
public class BlueMoon : ModSystem
{
	// The odds vanilla gives the blood moon each dusk.
	private const int Odds = 9, StarOdds = 5;
	private static readonly Color Blue = new(90, 140, 255);

	public static bool Active;
	private bool wasDay;

	public override void Load() {
		if (!Main.dedServ) On_Main.DrawSunAndMoon += TintMoon;
	}

	public override void Unload() {
		if (!Main.dedServ) On_Main.DrawSunAndMoon -= TintMoon;
	}

	public override void ClearWorld() {
		Active = false;
		wasDay = false;
	}

	public override void PostUpdateWorld() {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		bool dusk = wasDay && !Main.dayTime;
		wasDay = Main.dayTime;
		// It yields to any other night that takes the sky.
		if (Main.dayTime || Main.bloodMoon || Main.pumpkinMoon || Main.snowMoon) Set(false);
		else if (dusk && !SpiritVeilSystem.VeilActive && !EventSystem.Busy) {
			if (Main.moonPhase != 4 && Ready() && Main.rand.NextBool(Odds)) Set(true);
			else if (Main.rand.NextBool(StarOdds)) StarNight.Set(true);
		}
	}

	private static bool Ready() {
		foreach (Player player in Main.ActivePlayers)
			if (player.statLifeMax > 120) return true;
		return false;
	}

	// A night nothing else has taken, where an event can be called.
	public static bool SkyFree => !Main.dayTime && !Active && !StarNight.Active && !Main.bloodMoon && !Main.pumpkinMoon && !Main.snowMoon
		&& !SpiritVeilSystem.VeilActive && !EventSystem.Busy;

	public static void Set(bool active) {
		if (Main.netMode == NetmodeID.MultiplayerClient || Active == active) return;
		Active = active;
		Announce(active ? "Mods.Wispbound.Night.BlueRises" : "Mods.Wispbound.Night.BlueFades", Blue);
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
	}

	internal static void Announce(string key, Color color) {
		if (Main.netMode == NetmodeID.Server) ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
		else Main.NewText(Language.GetTextValue(key), color);
	}

	private static void TintMoon(On_Main.orig_DrawSunAndMoon orig, Main self, Main.SceneArea sceneArea, Color moonColor, Color sunColor,
		float tempMushroomInfluence) => orig(self, sceneArea, Active && !Main.gameMenu ? Blue : moonColor, sunColor, tempMushroomInfluence);

	public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
		if (!Active) return;
		tileColor = Color.Lerp(tileColor, new Color(60, 100, 210), 0.3f);
		backgroundColor = Color.Lerp(backgroundColor, new Color(30, 60, 160), 0.45f);
	}

	public override void SaveWorldData(TagCompound tag) {
		if (Active) tag["blueMoon"] = true;
	}

	public override void LoadWorldData(TagCompound tag) => Active = tag.GetBool("blueMoon");

	public override void NetSend(BinaryWriter writer) => writer.Write(Active);

	public override void NetReceive(BinaryReader reader) => Active = reader.ReadBoolean();
}
