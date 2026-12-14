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
	public class FaeCrystalClusterSmallTile : ModTile
	{
		private Asset<Texture2D> _glow;

		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileLighted[Type] = true;
			Main.tileLavaDeath[Type] = true;
			Main.tileShine[Type] = 850;
			Main.tileShine2[Type] = true;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2);
			TileObjectData.newTile.Width = 2;
			TileObjectData.newTile.Height = 4;
			TileObjectData.newTile.Origin = new Terraria.DataStructures.Point16(0, 3);
			TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16];
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.RandomStyleRange = 2;
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, 2, 0);
			TileObjectData.addTile(Type);

			DustType = DustID.IceTorch;
			HitSound = SoundID.Shatter;
			AddMapEntry(new Color(145, 224, 245), CreateMapEntryName());
			RegisterItemDrop(ModContent.ItemType<FaeCrystalClusterSmall>());
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.20f;
			g = 0.36f;
			b = 0.48f;
		}

		public override void NearbyEffects(int i, int j, bool closer) {
			if (closer)
				FaeTileVisuals.TrySpawnMote(i, j, new Color(165, 240, 255), 0.0038f);
		}

		public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
			_glow ??= ModContent.Request<Texture2D>(Texture + "_Glow");
			FaeTileVisuals.DrawGlowmask(i, j, _glow, spriteBatch, new Color(215, 245, 255));
		}
	}
}
