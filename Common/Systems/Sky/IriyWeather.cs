using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Sky;

// The sister who falls last decides the day: Alkonost clears the sky to noon, Sirin brings the rain.
internal static class IriyWeather
{
    public static void Decree(bool solar) {
        if (Main.netMode == NetmodeID.MultiplayerClient) return;
        if (solar) {
            Main.StopRain();
            Main.dayTime = true;
            Main.time = 27000.0;
        }
        else {
            Main.StartRain();
        }
        if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
        IriyEncounter.Announce(solar ? "SunnyDay" : "RainyDay");
    }
}
