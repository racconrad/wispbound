using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Wispbound.Content.Items.Placeable.Fae;

namespace Wispbound.Content.Tiles.Fae
{
	public class FairyRingTile : ModTile
	{
		private Asset<Texture2D> _glow;

		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileLighted[Type] = true;
			Main.tileLavaDeath[Type] = false;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.Width = 5;
			TileObjectData.newTile.Height = 2;
			TileObjectData.newTile.Origin = new Point16(2, 1);
			TileObjectData.newTile.CoordinateHeights = [16, 16];
			TileObjectData.newTile.CoordinateWidth = 16;
			TileObjectData.newTile.CoordinatePadding = 2;
			TileObjectData.newTile.LavaDeath = false;
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, 5, 0);
			TileObjectData.addTile(Type);

			DustType = DustID.GlowingMushroom;
			HitSound = SoundID.Grass;
			AddMapEntry(new Color(184, 240, 210), CreateMapEntryName());
			RegisterItemDrop(ModContent.ItemType<FairyRing>());
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.28f;
			g = 0.44f;
			b = 0.36f;
		}

		public override void NearbyEffects(int i, int j, bool closer) {
			if (closer)
				FaeTileVisuals.TrySpawnMote(i, j, new Color(200, 255, 220), 0.0055f);
		}

		public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
			_glow ??= ModContent.Request<Texture2D>(Texture + "_Glow");
			FaeTileVisuals.DrawGlowmask(i, j, _glow, spriteBatch, new Color(215, 255, 232));
		}
	}
}
