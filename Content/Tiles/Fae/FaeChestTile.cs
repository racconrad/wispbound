using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Wispbound.Content.Items.Placeable.Fae;

namespace Wispbound.Content.Tiles.Fae
{
	public class FaeChestTile : ModTile
	{
		private Asset<Texture2D> _glow;

		public override void SetStaticDefaults() {
			Main.tileSpelunker[Type] = Main.tileContainer[Type] = Main.tileShine2[Type] = true;
			Main.tileFrameImportant[Type] = Main.tileNoAttach[Type] = Main.tileLighted[Type] = true;
			Main.tileShine[Type] = 1200;
			Main.tileOreFinderPriority[Type] = 500;
			TileID.Sets.HasOutlines[Type] = TileID.Sets.BasicChest[Type] = TileID.Sets.DisableSmartCursor[Type] = true;
			TileID.Sets.AvoidedByNPCs[Type] = TileID.Sets.InteractibleByNPCs[Type] = true;
			TileID.Sets.IsAContainer[Type] = TileID.Sets.FriendlyFairyCanLureTo[Type] = true;

			DustType = DustID.GlowingMushroom;
			AdjTiles = [TileID.Containers];
			AddMapEntry(new Color(148, 214, 198), this.GetLocalization("MapEntry"), MapChestName);
			RegisterItemDrop(ModContent.ItemType<FaeChest>());

			TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
			TileObjectData.newTile.Origin = new Point16(0, 1);
			TileObjectData.newTile.CoordinateHeights = [16, 18];
			TileObjectData.newTile.HookCheckIfCanPlace = new PlacementHook(Chest.FindEmptyChest, -1, 0, true);
			TileObjectData.newTile.HookPostPlaceMyPlayer = new PlacementHook(Chest.AfterPlacement_Hook, -1, 0, false);
			TileObjectData.newTile.AnchorInvalidTiles = [TileID.MagicalIceBlock, TileID.Boulder, TileID.BouncyBoulder, TileID.LifeCrystalBoulder, TileID.RollingCactus];
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.LavaDeath = false;
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, 2, 0);
			TileObjectData.addTile(Type);
		}

		public override LocalizedText DefaultContainerName(int frameX, int frameY) => this.GetLocalization("MapEntry");
		public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
		public override void KillMultiTile(int i, int j, int frameX, int frameY) => Chest.DestroyChest(i, j);

		private static (int left, int top) TopLeft(int i, int j) {
			Tile tile = Main.tile[i, j];
			return (i - (tile.TileFrameX % 36 != 0 ? 1 : 0), j - (tile.TileFrameY != 0 ? 1 : 0));
		}

		public static string MapChestName(string name, int i, int j) {
			(int left, int top) = TopLeft(i, j);
			int chest = Chest.FindChest(left, top);
			if (chest < 0) return Language.GetTextValue("LegacyChestType.0");
			return string.IsNullOrEmpty(Main.chest[chest].name) ? name : $"{name}: {Main.chest[chest].name}";
		}

		public override bool RightClick(int i, int j) {
			Player player = Main.LocalPlayer;
			Main.mouseRightRelease = false;
			(int left, int top) = TopLeft(i, j);
			player.CloseSign();
			player.SetTalkNPC(-1);
			Main.npcChatCornerItem = 0;
			Main.npcChatText = "";
			if (Main.editChest) {
				SoundEngine.PlaySound(SoundID.MenuTick);
				Main.editChest = false;
			}
			if (player.editedChestName) {
				NetMessage.SendData(MessageID.SyncPlayerChest, -1, -1, NetworkText.FromLiteral(Main.chest[player.chest].name), player.chest, 1f);
				player.editedChestName = false;
			}
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				if (left == player.chestX && top == player.chestY && player.chest != -1) {
					player.chest = -1; Recipe.FindRecipes(); SoundEngine.PlaySound(SoundID.MenuClose);
				}
				else {
					NetMessage.SendData(MessageID.RequestChestOpen, -1, -1, null, left, top); Main.stackSplit = 600;
				}
				return true;
			}
			int chest = Chest.FindChest(left, top);
			if (chest < 0) return true;
			Main.stackSplit = 600;
			if (chest == player.chest) { player.chest = -1; SoundEngine.PlaySound(SoundID.MenuClose); }
			else { SoundEngine.PlaySound(player.chest < 0 ? SoundID.MenuOpen : SoundID.MenuTick); player.OpenChest(left, top, chest); }
			Recipe.FindRecipes();
			return true;
		}

		public override void MouseOver(int i, int j) {
			Player player = Main.LocalPlayer;
			(int left, int top) = TopLeft(i, j);
			int chest = Chest.FindChest(left, top);
			player.cursorItemIconID = -1;
			if (chest < 0) player.cursorItemIconText = Language.GetTextValue("LegacyChestType.0");
			else {
				Tile tile = Main.tile[i, j];
				string defName = TileLoader.DefaultContainerName(tile.TileType, tile.TileFrameX, tile.TileFrameY);
				player.cursorItemIconText = Main.chest[chest].name.Length > 0 ? Main.chest[chest].name : defName;
				if (player.cursorItemIconText == defName) {
					player.cursorItemIconID = ModContent.ItemType<FaeChest>();
					player.cursorItemIconText = "";
				}
			}
			player.noThrow = 2;
			player.cursorItemIconEnabled = true;
		}

		public override void MouseOverFar(int i, int j) {
			MouseOver(i, j);
			Player player = Main.LocalPlayer;
			if (player.cursorItemIconText == "") { player.cursorItemIconEnabled = false; player.cursorItemIconID = 0; }
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) { r = 0.22f; g = 0.36f; b = 0.34f; }

		public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
			_glow ??= ModContent.Request<Texture2D>(Texture + "_Glow");
			FaeTileVisuals.DrawChestGlowmask(i, j, _glow, spriteBatch, new Color(210, 255, 240));
		}
	}
}
