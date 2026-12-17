using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Wispbound.Common.DeathRecap;

// The death card: drops in from the top, counts up the last blow, fills its bar and fades away.
public class DeathRecapPanel : ModSystem
{
	private const int Length = 420, Drop = 20, Count = 45, Fade = 30, Height = 126, JokeRoom = 24;
	// Under the event title and its bar, which the HUD keeps above this line.
	private const float BelowHud = 176f;

	private static Blow blow;
	private static int total, left;
	private static string joke;

	internal static void Show(Blow struck, int taken, string cause) => (blow, total, left, joke) = (struck, taken, Length, cause);

	public override void PostUpdateEverything() {
		if (left > 0) left--;
	}

	public override void OnWorldUnload() => left = 0;

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		if (left > 0) layers.Add(new LegacyGameInterfaceLayer("Wispbound: Death Recap", Draw, InterfaceScaleType.UI));
	}

	private static bool Draw() {
		SpriteBatch batch = Main.spriteBatch;
		int age = Length - left;
		float fade = Math.Min(1f, left / (float)Fade), come = Math.Min(1f, age / (float)Drop);
		// Overshoots a little and settles back.
		float u = come - 1f, ease = 1f + 2.7f * u * u * u + 1.7f * u * u;
		string who = blow.Who, with = blow.With;
		int width = (int)Math.Max(380f, FontAssets.MouseText.Value.MeasureString(who + "  " + with).X + 140f);
		int height = joke == null ? Height : Height + JokeRoom;
		var card = new Rectangle((Main.screenWidth - width) / 2, (int)MathHelper.Lerp(-height, Math.Max(Main.screenHeight * 0.1f, BelowHud), ease), width, height);
		Utils.DrawInvBG(batch, card, new Color(46, 18, 30) * (0.92f * fade));
		float middle = card.Center.X;
		Text(batch, DeathRecapPlayer.Text("Title"), middle, card.Y + 10, new Color(255, 90, 90) * fade, 1.2f);
		Text(batch, with.Length > 0 ? who + " · " + with : who, middle, card.Y + 40, Color.White * fade, 1f);
		float counted = Math.Min(1f, Math.Max(0, age - Drop) / (float)Count);
		if (blow.Damage > 0)
			Text(batch, "-" + (int)(blow.Damage * counted), middle, card.Y + 62, new Color(255, 200, 90) * fade, 1.5f);
		var bar = new Rectangle(card.X + 24, card.Y + 94, width - 48, 6);
		Fill(batch, bar, Color.Black * (0.6f * fade));
		float share = total > 0 ? blow.Damage / (float)total : 0f;
		Fill(batch, bar with { Width = (int)(bar.Width * counted) }, new Color(150, 40, 50) * fade);
		Fill(batch, bar with { Width = (int)(bar.Width * counted * share) }, new Color(255, 200, 90) * fade);
		Text(batch, DeathRecapPlayer.Text("Total", total, DeathRecapPlayer.Seconds), middle, card.Y + 103, Color.LightGray * fade, 0.75f);
		if (joke != null) Text(batch, DeathRecapPlayer.Text("Official", joke), middle, card.Y + Height, new Color(255, 230, 150) * fade, 0.8f);
		if (blow.Head >= 0) {
			Texture2D head = TextureAssets.NpcHeadBoss[blow.Head].Value;
			batch.Draw(head, new Vector2(card.X + 34, card.Y + 56), null, Color.White * fade, 0f, head.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}
		return true;
	}

	private static void Text(SpriteBatch batch, string text, float x, float y, Color color, float scale) =>
		Utils.DrawBorderString(batch, text, new Vector2(x, y), color, scale, 0.5f);

	private static void Fill(SpriteBatch batch, Rectangle area, Color color) =>
		batch.Draw(TextureAssets.MagicPixel.Value, area, new Rectangle(0, 0, 1, 1), color);
}
