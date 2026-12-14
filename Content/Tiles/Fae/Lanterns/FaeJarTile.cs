using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Wispbound.Content.NPCs.Fae.Seelie;

namespace Wispbound.Content.Tiles.Fae.Lanterns;

public class FaeJarTile : ModTile
{
	private Asset<Texture2D> _glow;
	private static uint _moteTick;
	private static int _motesThisTick;

	public override void SetStaticDefaults() {
		Main.tileLighted[Type] = true;
		Main.tileFrameImportant[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileLavaDeath[Type] = true;
		AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);

		TileObjectData.newTile.CopyFrom(TileObjectData.StyleOnTable1x1);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.StyleMultiplier = 1;
		TileObjectData.newTile.CoordinateHeights = new[] { 16 };
		TileObjectData.newTile.CoordinatePadding = 2;
		TileObjectData.addTile(Type);

		AddMapEntry(new Color(185, 235, 245), Language.GetText("Mods.Wispbound.Tiles.FaeJarTile.MapEntry"));
		DustType = DustID.Glass;
		if (!Main.dedServ)
			_glow = ModContent.Request<Texture2D>(Texture + "_Glow");
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
		int style = StyleOf(Main.tile[i, j]);
		Vector3 c = SeelieCatalog.All[style].GlowColor.ToVector3() * 0.78f;
		r = c.X;
		g = c.Y;
		b = c.Z;
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
		if (_glow == null || !_glow.IsLoaded)
			return;
		Tile t = Main.tile[i, j];
		if (!t.HasTile)
			return;
		Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
		float bob = MathF.Sin(Main.GlobalTimeWrappedHourly * 4f + i * 1.1f + j * 0.8f) * 1.2f;
		Vector2 pos = new Vector2(i * 16, j * 16 + bob) - Main.screenPosition + zero;
		Rectangle src = new(t.TileFrameX, t.TileFrameY, 16, 16);
		spriteBatch.Draw(_glow.Value, pos, src, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
	}

	public override void NearbyEffects(int i, int j, bool closer) {
		if (Main.dedServ || Main.gamePaused || !Main.rand.NextBool(200))
			return;
		if (_moteTick != Main.GameUpdateCount) {
			_moteTick = Main.GameUpdateCount;
			_motesThisTick = 0;
		}
		if (_motesThisTick >= 4)
			return;
		_motesThisTick++;
		Color col = SeelieCatalog.All[StyleOf(Main.tile[i, j])].GlowColor;
		Vector2 pos = new(i * 16 + Main.rand.NextFloat(4f, 12f), j * 16 + Main.rand.NextFloat(5f, 12f));
		Dust d = Dust.NewDustPerfect(pos, DustID.TintableDustLighted, new Vector2(0f, -0.2f), 90, col, 0.65f);
		d.noGravity = true;
	}

	private static int StyleOf(Tile tile) => Math.Clamp(tile.TileFrameX / 18, 0, SeelieCatalog.Count - 1);
}
