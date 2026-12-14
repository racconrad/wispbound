using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Wispbound.Content.Items.Weapons.Corruption;

namespace Wispbound.Content.Tiles.Dungeon;

// A book on a dungeon shelf that gives the Evil Eye Tome, told apart by the eye on its spine.
public class EvilEyeBook : ModTile
{
	// The purple book among the vanilla ones.
	internal const short Frame = 54;

	public override string Texture => "Terraria/Images/Tiles_" + TileID.Books;

	public override void SetStaticDefaults() {
		Main.tileFrameImportant[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileLavaDeath[Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.AnchorBottom = new AnchorData(
			AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.Table | AnchorType.Platform, 1, 0);
		TileObjectData.addTile(Type);
		DustType = DustID.PurpleTorch;
		AddMapEntry(new Color(150, 90, 210), CreateMapEntryName());
		RegisterItemDrop(ModContent.ItemType<EvilEyeTome>());
	}

	public override void NearbyEffects(int i, int j, bool closer) {
		if (closer && Main.rand.NextBool(50))
			Dust.NewDust(new Vector2(i * 16, j * 16), 12, 14, DustID.PurpleTorch, 0f, -0.6f);
	}

	// The eye is not lit by the room, so it shows in the dark.
	public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
		Vector2 offScreen = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
		Point at = (new Vector2(i * 16 + 2, j * 16 + 6) - Main.screenPosition + offScreen).ToPoint();
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Rectangle one = new(0, 0, 1, 1);
		spriteBatch.Draw(pixel, new Rectangle(at.X, at.Y, 6, 4), one, new Color(238, 203, 47));
		spriteBatch.Draw(pixel, new Rectangle(at.X + 2, at.Y, 2, 4), one, new Color(20, 10, 32));
	}
}
