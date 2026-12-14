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
	public class BlightBloomTile : ModTile
	{
		private Asset<Texture2D> _glow;

		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileLighted[Type] = true;
			Main.tileLavaDeath[Type] = true;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
			TileObjectData.newTile.CoordinateHeights = [16, 16];
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.RandomStyleRange = 2;
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, 3, 0);
			TileObjectData.addTile(Type);

			DustType = DustID.CorruptGibs;
			HitSound = SoundID.Grass;
			AddMapEntry(new Color(142, 162, 92), CreateMapEntryName());
			RegisterItemDrop(ModContent.ItemType<BlightBloom>());
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.14f;
			g = 0.20f;
			b = 0.11f;
		}

		public override void NearbyEffects(int i, int j, bool closer) {
			if (closer)
				FaeTileVisuals.TrySpawnMote(i, j, new Color(172, 206, 118), 0.0028f, 0.55f, 0.9f);
		}

		public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
			_glow ??= ModContent.Request<Texture2D>(Texture + "_Glow");
			FaeTileVisuals.DrawGlowmask(i, j, _glow, spriteBatch, new Color(180, 205, 130));
		}
	}
}
