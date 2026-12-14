using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using Terraria.ObjectData;

namespace Wispbound.Content.Items.Marble;

public class InnocentTrophy : ModItem
{
	public override void SetDefaults() {
		Item.DefaultToPlaceableTile(ModContent.TileType<InnocentTrophyTile>());
		Item.width = Item.height = 48;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.buyPrice(gold: 1);
	}
}

public class InnocentTrophyTile : ModTile
{
	public override string Texture => "Wispbound/Content/Items/Marble/InnocentTrophyTile";

	public override void SetStaticDefaults() {
		Main.tileFrameImportant[Type] = true;
		Main.tileLavaDeath[Type] = true;
		TileID.Sets.FramesOnKillWall[Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
		TileObjectData.addTile(Type);
		AddMapEntry(new Color(120, 85, 60), Language.GetText("MapObject.Trophy"));
		DustType = DustID.WoodFurniture;
	}
}

public class InnocentRelic : ModItem
{
	public override string Texture => "Wispbound/Content/Items/Marble/InnocentRelicArt";

	public override void SetDefaults() {
		Item.DefaultToPlaceableTile(ModContent.TileType<InnocentRelicTile>());
		Item.width = 32;
		Item.height = 40;
		Item.rare = ItemRarityID.Master;
		Item.master = true;
		Item.value = Item.buyPrice(gold: 5);
	}
}

// The floating statuette over the vanilla relic pedestal, drawn the way Terraria draws its own relics.
public class InnocentRelicTile : ModTile
{
	private const string Statuette = "Wispbound/Content/Items/Marble/InnocentRelicArt";
	public override string Texture => "Terraria/Images/Tiles_" + TileID.MasterTrophyBase;

	public override void SetStaticDefaults() {
		Main.tileShine[Type] = 400;
		Main.tileFrameImportant[Type] = true;
		TileID.Sets.InteractibleByNPCs[Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x4);
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
		TileObjectData.newTile.StyleHorizontal = false;
		TileObjectData.newTile.StyleWrapLimitVisualOverride = 2;
		TileObjectData.newTile.StyleMultiplier = 2;
		TileObjectData.newTile.StyleWrapLimit = 2;
		TileObjectData.newTile.styleLineSkipVisualOverride = 0;
		TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
		TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
		TileObjectData.addAlternate(1);
		TileObjectData.addTile(Type);
		AddMapEntry(new Color(233, 207, 94), Language.GetText("MapObject.Relic"));
	}

	public override bool CreateDust(int i, int j, ref int type) => false;

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY) =>
		tileFrameX %= 54;

	public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData) {
		if (drawData.tileFrameX % 54 == 0 && drawData.tileFrameY % 72 == 0)
			Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileDrawing.TileCounterType.CustomNonSolid);
	}

	public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch) {
		Vector2 offScreen = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
		Tile tile = Main.tile[i, j];
		if (!tile.HasTile) return;
		Texture2D texture = ModContent.Request<Texture2D>(Statuette).Value;
		bool flip = tile.TileFrameY / 72 == 1;
		Vector2 world = new Point(i, j).ToWorldCoordinates(24f, 64f);
		float bob = System.MathF.Sin(Main.GlobalTimeWrappedHourly * MathHelper.TwoPi / 5f);
		Vector2 at = world + offScreen - Main.screenPosition + new Vector2(0f, -40f + bob * 4f);
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		Color light = Lighting.GetColor(i, j);
		spriteBatch.Draw(texture, at, null, Color.Lerp(light, Color.White, 0.5f), 0f, texture.Size() * 0.5f, 1f,
			flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
	}
}
