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
	public class LanternCapTile : ModTile
	{
		private Asset<Texture2D> _glow;

		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileLighted[Type] = true;
			Main.tileLavaDeath[Type] = true;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
			TileObjectData.newTile.CoordinateHeights = [16, 16];
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.RandomStyleRange = 2;
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, 2, 0);
			TileObjectData.addTile(Type);

			DustType = DustID.GlowingMushroom;
			HitSound = SoundID.Grass;
			AddMapEntry(new Color(115, 212, 168), CreateMapEntryName());
			RegisterItemDrop(ModContent.ItemType<LanternCap>());
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float prox = FaeTileVisuals.PlayerProximity(i, j, 8f);
			r = MathHelper.Lerp(0.14f, 0.62f, prox);
			g = MathHelper.Lerp(0.24f, 0.82f, prox);
			b = MathHelper.Lerp(0.18f, 0.44f, prox);
		}

		public override void NearbyEffects(int i, int j, bool closer) {
			if (closer)
				FaeTileVisuals.TrySpawnMote(i, j, new Color(145, 245, 190), 0.0045f);
		}

		public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
			_glow ??= ModContent.Request<Texture2D>(Texture + "_Glow");
			float prox = FaeTileVisuals.PlayerProximity(i, j, 8f);
			byte lum = (byte)MathHelper.Lerp(135f, 255f, prox);
			FaeTileVisuals.DrawGlowmask(i, j, _glow, spriteBatch, new Color(lum, lum, (byte)(lum * 0.85f)));
		}
	}
}
