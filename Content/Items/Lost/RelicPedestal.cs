using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Items.Lost;

// An old plinth holding a lost hero's weapon over it. Styles 0 to 3 hold one each, style 4 is bare.
public class RelicPedestal : ModTile
{
	public const int Bare = 4;
	private const int Wide = 36;

	public override void SetStaticDefaults() {
		Main.tileFrameImportant[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileLighted[Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x1);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.addTile(Type);
		AddMapEntry(new Color(200, 160, 100), CreateMapEntryName());
		DustType = DustID.Stone;
	}

	protected virtual int[] Held => LostRelics.Rusted;

	private static int Style(int i, int j) => Main.tile[i, j].TileFrameX / Wide;

	public override bool CanExplode(int i, int j) => false;

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
		if (Style(i, j) != Bare) (r, g, b) = (0.35f, 0.27f, 0.14f);
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j) {
		int style = Style(i, j);
		if (style != Bare) yield return new Item(Held[style]);
	}

	public override void MouseOver(int i, int j) {
		int style = Style(i, j);
		if (style == Bare) return;
		Player player = Main.LocalPlayer;
		player.noThrow = 2;
		player.cursorItemIconEnabled = true;
		player.cursorItemIconID = Held[style];
	}

	// Taking the weapon leaves the plinth standing.
	public override bool RightClick(int i, int j) {
		int style = Style(i, j);
		if (style == Bare) return false;
		int left = i - Main.tile[i, j].TileFrameX % Wide / 18;
		for (int x = left; x < left + 2; x++) Main.tile[x, j].TileFrameX = (short)(Bare * Wide + (x - left) * 18);
		if (Main.netMode == NetmodeID.MultiplayerClient) NetMessage.SendTileSquare(-1, left, j, 2, 1);
		Main.LocalPlayer.QuickSpawnItem(new EntitySource_TileInteraction(Main.LocalPlayer, i, j), Held[style]);
		SoundEngine.PlaySound(SoundID.Item37, new Vector2(i, j) * 16f);
		return true;
	}

	public override void NearbyEffects(int i, int j, bool closer) {
		if (closer && Style(i, j) != Bare && Main.rand.NextBool(40))
			new GlowParticle(new Vector2(i * 16f + Main.rand.NextFloat(16f), j * 16f - Main.rand.NextFloat(34f)),
				new Vector2(0f, -0.4f), new Color(255, 210, 130), 0.3f, 40).Emit();
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
		int style = Style(i, j);
		if (style == Bare || Main.tile[i, j].TileFrameX % Wide != 0) return;
		int type = Held[style];
		Main.instance.LoadItem(type);
		Texture2D item = TextureAssets.Item[type].Value;
		Vector2 offScreen = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
		float bob = MathF.Sin(Main.GameUpdateCount * 0.04f + i) * 2f;
		Vector2 at = new Vector2(i * 16f + 16f, j * 16f - item.Height / 2f - 6f + bob) - Main.screenPosition + offScreen;
		spriteBatch.Draw(item, at.Floor(), null, Lighting.GetColor(i, j - 1), 0f, item.Size() / 2f, 1f, SpriteEffects.None, 0f);
	}
}
