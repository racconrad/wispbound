using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Wispbound.Common.Moon.Ui;

// Over the wielder, the moon of the weapon filling up; under them, how long each released effect has left.
public class MoonIndicator : ModSystem
{
	internal static ModKeybind Key { get; private set; }

	public override void Load() => Key = KeybindLoader.RegisterKeybind(Mod, "MoonRelease", "V");

	public override void Unload() => Key = null;

	public override void ModifyInterfaceLayers(System.Collections.Generic.List<GameInterfaceLayer> layers) {
		int world = layers.FindIndex(l => l.Name == "Vanilla: Entity Health Bars");
		if (world >= 0) layers.Insert(world + 1, new LegacyGameInterfaceLayer("Wispbound: Moon Ready", OnBody, InterfaceScaleType.Game));
	}

	private static bool OnBody() {
		Player player = Main.LocalPlayer;
		if (player.dead || Main.mapFullscreen) return true;
		SpriteBatch sb = Main.spriteBatch;
		MoonPowers powers = player.GetModPlayer<MoonPowers>();
		if (Shown(player) is { } moon) {
			Vector2 head = player.Top + new Vector2(0f, player.gfxOffY - 20f) - Main.screenPosition;
			Color tint = powers.Cooldown > 0 ? new Color(130, 130, 140) : MoonTide.Tint(moon.Kind);
			MoonDial.Draw(sb, head, 5, moon.Tide, tint);
			// A full moon sheds light, so it is noticed without looking for it.
			if (moon.Tide >= 1f && Main.rand.NextBool(6)) MoonTide.Mote(player.Top + new Vector2(Main.rand.NextFloat(-12f, 12f), -18f), moon.Kind);
		}
		Vector2 at = player.Bottom + new Vector2(-18f, 18f + player.gfxOffY) - Main.screenPosition;
		for (Blessing kind = Blessing.Fullness; kind <= Blessing.Echo; kind++) {
			int left = powers.Left(kind);
			if (left <= 0) continue;
			var back = new Rectangle((int)at.X - 2, (int)at.Y - 2, 40, 8);
			sb.Draw(TextureAssets.MagicPixel.Value, back, new Color(12, 10, 28) * 0.85f);
			sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle(back.X + 2, back.Y + 2, 36 * left / MoonPowers.Duration(kind), 4), MoonTide.Tint(kind));
			at.Y += 10f;
		}
		return true;
	}

	// The weapon that would be released if it is ready, else the one in hand.
	private static MoonBlessing Shown(Player player) =>
		(MoonTide.Full(player) ?? player.HeldItem).TryGetGlobalItem(out MoonBlessing shown) && shown.Kind != Blessing.None ? shown : null;
}
