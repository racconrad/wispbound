using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Secrets;

// The moon answers one water offering per night, so a big stack thrown in does not bring down several pets.
// Server side only, like the offering itself, and not saved: a reload starts the night over.
public class MoonPetNight : ModSystem
{
	internal static bool Answered;

	public override void OnWorldLoad() => Answered = false;

	public override void PostUpdateWorld() {
		if (Main.dayTime) Answered = false;
	}
}
