using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Wispbound.Common.Resonance.Ui
{
	public class ResonanceIcons : ModSystem
	{
		private static readonly Asset<Texture2D>[] Marks = new Asset<Texture2D>[(int)Mark.Void + 1];
		private static readonly Asset<Texture2D>[] Reactions = new Asset<Texture2D>[(int)ReactionId.ResonantSurge + 1];
		private static readonly LocalizedText[] MarkNames = new LocalizedText[(int)Mark.Void + 1];
		private static readonly LocalizedText[] ReactionNames = new LocalizedText[(int)ReactionId.ResonantSurge + 1];
		private static Asset<Texture2D> codex;

		public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

		public override void Load() => ChatManager.Register<ResonanceTagHandler>("wbr");

		public override void PostSetupContent() {
			for (Mark m = Mark.Haunt; m <= Mark.Void; m++) Marks[(int)m] = Request(m.ToString());
			for (ReactionId id = ReactionId.BloomSpirit; id <= ReactionId.ResonantSurge; id++) Reactions[(int)id] = Request(id.ToString());
			codex = Request("Codex");
		}

		public override void Unload() {
			Array.Clear(Marks);
			Array.Clear(Reactions);
			Array.Clear(MarkNames);
			Array.Clear(ReactionNames);
			codex = null;
		}

		private static Asset<Texture2D> Request(string name) =>
			ModContent.Request<Texture2D>("Wispbound/Common/Resonance/Ui/Icons/" + name, AssetRequestMode.ImmediateLoad);

		public static Texture2D Of(Mark mark) => Marks[(int)mark]?.Value;
		public static Texture2D Of(ReactionId id) => Reactions[(int)id]?.Value;
		public static Texture2D Codex => codex?.Value;

		// Cached LocalizedText so per-frame HUD code never builds key strings.
		public static string Name(Mark mark) =>
			(MarkNames[(int)mark] ??= Language.GetText("Mods.Wispbound.Resonance.MarkName." + mark)).Value;
		public static string Name(ReactionId id) =>
			(ReactionNames[(int)id] ??= Language.GetText("Mods.Wispbound.Resonance.Reaction." + id)).Value;

		public static bool TryGet(string name, out Texture2D icon) {
			icon = name == "Codex" ? Codex
				: Enum.TryParse(name, out Mark m) && m is >= Mark.Haunt and <= Mark.Void ? Of(m)
				: Enum.TryParse(name, out ReactionId id) && id is > ReactionId.None and <= ReactionId.ResonantSurge ? Of(id)
				: null;
			return icon != null;
		}

		public static void Draw(SpriteBatch sb, Texture2D icon, Vector2 center, float size, Color color) {
			if (icon != null)
				sb.Draw(icon, center, null, color, 0f, icon.Size() * 0.5f, size / icon.Width, SpriteEffects.None, 0f);
		}

		public static void Text(SpriteBatch sb, string text, Vector2 position, Color color, float scale) =>
			Utils.DrawBorderStringFourWay(sb, FontAssets.MouseText.Value, text, position.X, position.Y,
				color, Color.Black * (color.A / 255f), Vector2.Zero, scale);

		// Shrinks long (mostly Spanish) lines instead of letting them spill out of their box.
		public static float Fit(string text, float maxWidth, float scale) {
			DynamicSpriteFont font = FontAssets.MouseText.Value;
			float width = font.MeasureString(text).X * scale;
			return width > maxWidth ? scale * maxWidth / width : scale;
		}

		public static void Box(SpriteBatch sb, Rectangle area, Color fill, Color border) {
			Texture2D px = TextureAssets.MagicPixel.Value;
			Rectangle one = new(0, 0, 1, 1);
			sb.Draw(px, area, one, fill);
			sb.Draw(px, new Rectangle(area.X, area.Y, area.Width, 2), one, border);
			sb.Draw(px, new Rectangle(area.X, area.Bottom - 2, area.Width, 2), one, border);
			sb.Draw(px, new Rectangle(area.X, area.Y, 2, area.Height), one, border);
			sb.Draw(px, new Rectangle(area.Right - 2, area.Y, 2, area.Height), one, border);
		}
	}
}
