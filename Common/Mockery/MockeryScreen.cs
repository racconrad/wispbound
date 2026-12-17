using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Wispbound.Common.Config;
using Wispbound.Common.Net;

namespace Wispbound.Common.Mockery;

// The cat climbs up from below the death message, shaking with laughter for as long as it can be heard.
public class MockeryScreen : ModSystem
{
	private const int Length = 196, Enter = 10, Leave = 24;

	private static readonly SoundStyle Sound = new("Wispbound/Assets/Sounds/Mockery/CatLaugh") { MaxInstances = 1 };
	private static int left;

	// For what is decided on the server: the laugh happens on the player's own screen.
	internal static void LaughAt(Player player) {
		if (Main.netMode == NetmodeID.Server) Packets.Begin(PacketType.Mockery).Send(player.whoAmI);
		else Laugh();
	}

	internal static void Laugh() {
		if (!WispboundClientConfig.Now.LaughingCat) return;
		left = Length;
		SoundEngine.PlaySound(Sound);
	}

	public override void PostUpdateEverything() {
		if (left > 0) left--;
	}

	public override void OnWorldUnload() => left = 0;

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		if (left > 0) layers.Add(new LegacyGameInterfaceLayer("Wispbound: Laughing Cat", Draw, InterfaceScaleType.UI));
	}

	private static bool Draw() {
		Texture2D cat = ModContent.Request<Texture2D>("Wispbound/Assets/Mockery/LaughingCat", AssetRequestMode.ImmediateLoad).Value;
		int age = Length - left;
		float come = Math.Min(1f, age / (float)Enter), go = Math.Min(1f, left / (float)Leave);
		float shake = MathF.Abs(MathF.Sin(age * 0.45f)) * 14f;
		float rest = MathF.Min(Main.screenHeight / 2f + 20f, Main.screenHeight - cat.Height);
		Vector2 at = new((Main.screenWidth - cat.Width) / 2f + MathF.Sin(age * 1.3f) * 4f, rest + (1f - come) * 200f - shake);
		Main.spriteBatch.Draw(cat, at.Floor(), Color.White * (come * go));
		return true;
	}
}
