using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Wispbound.Common.Resonance.Ui
{
	// Codex button beside the inventory and the window itself. Opening closes the inventory, so Esc closes the codex.
	public class CodexSystem : ModSystem
	{
		public const int Width = 660, Height = 510;
		private static bool open;
		private static int tab;
		private static string buttonLabel;

		private readonly LegacyGameInterfaceLayer layer = new(
			"Wispbound: Resonance Codex",
			() => { DrawLayer(); return true; },
			InterfaceScaleType.UI);

		public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

		public override void OnWorldUnload() => open = false;

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			int idx = layers.FindIndex(l => l.Name.Equals("Vanilla: Mouse Text"));
			if (idx >= 0) layers.Insert(idx, layer);
		}

		public static void Toggle() {
			open = !open;
			SoundEngine.PlaySound(open ? SoundID.MenuOpen : SoundID.MenuClose);
			if (!open) return;
			Main.playerInventory = false;
			CodexPages.Build(tab);
		}

		private static void DrawLayer() {
			if (open && Main.playerInventory) open = false;
			if (open) DrawWindow(Main.spriteBatch);
			else if (Main.playerInventory) DrawButton(Main.spriteBatch);
		}

		private static void DrawButton(SpriteBatch sb) {
			Rectangle area = new(574, 20, 40, 40);
			bool hover = Hover(area);
			ResonanceIcons.Box(sb, area, new Color(44, 52, 92, 220), hover ? Color.Gold : new Color(110, 130, 175));
			ResonanceIcons.Draw(sb, ResonanceIcons.Codex, area.Center.ToVector2(), 32f, Color.White);
			if (!hover) {
				buttonLabel = null;
				return;
			}
			Main.instance.MouseText(buttonLabel ??= ResonanceGuide.Format("Codex.Button", CodexKey.Bound()));
			if (Clicked()) Toggle();
		}

		private static void DrawWindow(SpriteBatch sb) {
			Rectangle window = new((Main.screenWidth - Width) / 2, System.Math.Max(4, (Main.screenHeight - Height) / 2), Width, Height);
			Hover(window);
			ResonanceIcons.Box(sb, window, new Color(24, 28, 52, 245), new Color(110, 130, 175));
			ResonanceIcons.Draw(sb, ResonanceIcons.Codex, new Vector2(window.X + 26, window.Y + 22), 32f, Color.White);
			ResonanceIcons.Text(sb, CodexPages.Title, new Vector2(window.X + 48, window.Y + 12), Color.Gold, 1.1f);

			Rectangle close = new(window.Right - 36, window.Y + 8, 28, 28);
			bool overClose = Hover(close);
			ResonanceIcons.Text(sb, "X", new Vector2(close.X + 8, close.Y + 4), overClose ? Color.Red : Color.White, 1f);
			if (overClose && Clicked()) Toggle();

			for (int i = 0; i < CodexPages.Tabs; i++) {
				Rectangle button = new(window.X + 10 + i * 161, window.Y + 42, 157, 28);
				bool over = Hover(button);
				ResonanceIcons.Box(sb, button, i == tab ? new Color(80, 96, 160) : new Color(44, 52, 92),
					over ? Color.Gold : new Color(110, 130, 175));
				string name = CodexPages.TabName(i);
				ResonanceIcons.Text(sb, name, new Vector2(button.X + 10, button.Y + 6), Color.White, ResonanceIcons.Fit(name, 140f, 0.85f));
				if (!over || !Clicked() || i == tab) continue;
				tab = i;
				SoundEngine.PlaySound(SoundID.MenuTick);
				CodexPages.Build(tab);
			}
			CodexPages.Draw(sb, new Rectangle(window.X + 10, window.Y + 78, Width - 20, Height - 86));
		}

		internal static bool Hover(Rectangle area) {
			if (!area.Contains(Main.mouseX, Main.mouseY)) return false;
			Main.LocalPlayer.mouseInterface = true;
			return true;
		}

		private static bool Clicked() {
			if (!Main.mouseLeft || !Main.mouseLeftRelease) return false;
			Main.mouseLeftRelease = false;
			return true;
		}
	}
}
