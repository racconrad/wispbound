using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Wispbound.Common.Systems.Temple;
using Wispbound.Content.Items.Temple;

namespace Wispbound.Content.Tiles.Temple;

/// <summary>A pillar beside the altar that takes one key by hand. Not solid and unbreakable.</summary>
public abstract class SealPillar : ModTile
{
	public const short Shaft = 0;
	private static uint saidAt;

	protected abstract bool Moon { get; }
	protected abstract Color Glow { get; }

	public override string Texture => "Terraria/Images/Tiles_" + TileID.LihzahrdBrick;

	public override void SetStaticDefaults() {
		Main.tileFrameImportant[Type] = true;
		Main.tileNoAttach[Type] = true;
		AddMapEntry(Glow);
		DustType = DustID.t_Golden;
	}

	public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;

	public override bool CanExplode(int i, int j) => false;

	private int Key => Moon ? ModContent.ItemType<MoonKey>() : ModContent.ItemType<SunKey>();

	public override void MouseOver(int i, int j) {
		if (TempleSeal.Inserted(Moon))
			return;
		Player player = Main.LocalPlayer;
		(player.noThrow, player.cursorItemIconEnabled, player.cursorItemIconID) = (2, true, Key);
	}

	public override bool RightClick(int i, int j) {
		if (TempleSeal.Inserted(Moon))
			return false;
		if (Main.LocalPlayer.HasItem(Key))
			TempleSeal.Insert(Main.LocalPlayer, Moon);
		else if (ChatNotice.Ready(ref saidAt, 60 * 5))
			Main.NewText(Language.GetTextValue("Mods.Wispbound.Temple.Sealed"), Glow);
		return true;
	}

	// TempleCelestials draws the whole pillar; its cells only take the click.
	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch) => false;
}

public class SunPillar : SealPillar
{
	protected override bool Moon => false;
	protected override Color Glow => new(255, 190, 60);
}

public class MoonPillar : SealPillar
{
	protected override bool Moon => true;
	protected override Color Glow => new(110, 170, 255);
}
