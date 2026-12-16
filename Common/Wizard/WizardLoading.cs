using System;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Wizard;

// While the wizard's world is made: the steps are announced by an ancient and unbearable mage, the bar and
// the logo hang crooked like everything else.
public class WizardLoading : ModSystem
{
	// How long a pun stays up even if the steps run past it.
	private const long Read = 1200;

	private static FieldInfo message;
	private static string step;
	private static long since;
	private static int pun;

	private static bool Making => WorldGen.generatingWorld && WizardWorld.IsSeed(Main.ActiveWorldFileData.SeedText);

	public override void Load() {
		message = typeof(UIWorldLoad).GetField("_progressMessage", BindingFlags.Instance | BindingFlags.NonPublic);
		On_UIWorldLoad.DrawSelf += Announce;
		On_UIGenProgressBar.DrawSelf += Tilt;
		// The game's own tips are replaced as well.
		On_GameTipsDisplay.Draw += (orig, tips) => {
			if (!Making) orig(tips);
		};
		MonoModHooks.Add(typeof(Main).Assembly.GetType("Terraria.ModLoader.MenuLoader")
			.GetMethod("UpdateAndDrawModMenu", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public),
			(Action<SpriteBatch, GameTime, Color, float, float> orig, SpriteBatch batch, GameTime time, Color color, float turn, float scale) =>
				orig(batch, time, color, Making ? turn + WizardAim.Offset : turn, scale));
	}

	public override void Unload() => message = null;

	private static string Pun(int index) {
		string[] puns = Language.GetTextValue("Mods.Wispbound.Wizard.Generation").Split('|');
		return puns[index % puns.Length];
	}

	private static void Announce(On_UIWorldLoad.orig_DrawSelf orig, UIWorldLoad screen, SpriteBatch batch) {
		orig(screen, batch);
		if (!Making || message?.GetValue(screen) is not UIHeader header) return;
		// The original has just written the step's name; a pun goes over it before it is drawn.
		if (header.Text != step && Environment.TickCount64 - since > Read) {
			(step, since) = (header.Text, Environment.TickCount64);
			pun++;
		}
		header.Text = Pun(pun);
		string tip = Pun(pun + 11);
		Vector2 size = FontAssets.MouseText.Value.MeasureString(tip);
		Utils.DrawBorderString(batch, tip, new Vector2((Main.screenWidth - size.X) / 2f, Main.screenHeight - 140f), new Color(190, 150, 255));
	}

	private static void Tilt(On_UIGenProgressBar.orig_DrawSelf orig, UIGenProgressBar bar, SpriteBatch batch) {
		if (!Making) {
			orig(bar, batch);
			return;
		}
		Vector3 centre = new(bar.GetDimensions().Center(), 0f);
		Restart(batch, Matrix.CreateTranslation(-centre) * Matrix.CreateRotationZ(WizardAim.Offset) * Matrix.CreateTranslation(centre) * Main.UIScaleMatrix);
		orig(bar, batch);
		Restart(batch, Main.UIScaleMatrix);
	}

	private static void Restart(SpriteBatch batch, Matrix transform) {
		batch.End();
		batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None,
			RasterizerState.CullCounterClockwise, null, transform);
	}
}
