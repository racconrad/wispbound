using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Moon;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Common.Systems.Sky.Weather;

// Keeps the mod sky up and holds how strong the storm, its last lightning and the starry night are.
public class SkyWeather : ModSystem
{
	private const string Key = "Wispbound:Clouds";

	internal static float Storm { get; private set; }
	internal static float Flash { get; private set; }
	internal static float Starry { get; private set; }

	internal static void Lightning(float strength) => Flash = Math.Max(Flash, strength);

	public override void Load() {
		if (!Main.dedServ) SkyManager.Instance[Key] = new CloudSky();
	}

	public override void ClearWorld() => (Storm, Flash, Starry) = (0f, 0f, 0f);

	public override void PostUpdateEverything() {
		if (Main.dedServ) return;
		bool wanted = !Main.gameMenu && Effects.Ambient;
		if (wanted != SkyManager.Instance[Key].IsActive()) {
			if (wanted) SkyManager.Instance.Activate(Key);
			else SkyManager.Instance.Deactivate(Key);
		}
		bool raging = EventSystem.Current == EventId.SkyStorm && Main.screenPosition.Y < Main.worldSurface * 16.0;
		Storm = MathHelper.Clamp(Storm + (raging ? 0.006f : -0.006f), 0f, 1f);
		Flash = Math.Max(0f, Flash - 0.06f);
		Starry = MathHelper.Clamp(Starry + (StarNight.Active && !Main.dayTime ? 0.008f : -0.008f), 0f, 1f);
		// Far lightning that only lights the clouds.
		if (raging && Main.rand.NextBool(300)) {
			Lightning(0.7f);
			SoundEngine.PlaySound(SoundID.Thunder with { Volume = 0.5f });
		}
	}

	public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
		if (Storm <= 0f) return;
		float dim = Storm * (1f - Flash * 0.6f);
		tileColor = Color.Lerp(tileColor, new Color(70, 78, 112), 0.6f * dim);
		backgroundColor = Color.Lerp(backgroundColor, new Color(18, 20, 38), 0.85f * dim);
	}
}
