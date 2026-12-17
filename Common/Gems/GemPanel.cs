using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Wispbound.Content.Items.Crystals;
using Wispbound.Content.Items.Weapons.Gems;

namespace Wispbound.Common.Gems;

// Any weapon with gem sockets opened by right-clicking in the inventory.
public interface IGemSocketed
{
	int Packed { get; set; }
	int Sockets { get; }
	bool Hard { get; }
}

// The socketed item opened with a right click in the inventory.
public class GemPanelPlayer : ModPlayer
{
	public Item Staff;
}

// Three sockets under the inventory: click one with a gem on the cursor to set it, click a full one with nothing to take the gem out.
public class GemPanel : ModSystem
{
	private const int Height = 116, Left = 40, Top = 256, Cell = 52;

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		int index = layers.FindIndex(l => l.Name == "Vanilla: Inventory");
		if (index >= 0) layers.Insert(index + 1, new LegacyGameInterfaceLayer("Wispbound: Gem Staff", Draw, InterfaceScaleType.UI));
	}

	private static bool Draw() {
		Player player = Main.LocalPlayer;
		GemPanelPlayer state = player.GetModPlayer<GemPanelPlayer>();
		if (state.Staff == null) return true;
		if (!Main.playerInventory || Main.mapFullscreen || state.Staff.ModItem is not IGemSocketed staff || Array.IndexOf(player.inventory, state.Staff) < 0) {
			state.Staff = null;
			return true;
		}
		SpriteBatch sb = Main.spriteBatch;
		Rectangle panel = new(Left, Top, 48 + staff.Sockets * (Cell + 8) - 8, Height);
		if (panel.Contains(Main.mouseX, Main.mouseY)) player.mouseInterface = true;
		CrystalPanelArt.Background(sb, panel);
		Utils.DrawBorderString(sb, Language.GetTextValue("Mods.Wispbound.Gems.Panel"), new Vector2(panel.Center.X, panel.Y + 14), Color.White, 0.9f, 0.5f);
		for (int i = 0; i < staff.Sockets; i++) {
			Rectangle cell = new(panel.X + 24 + i * (Cell + 8), panel.Y + 44, Cell, Cell);
			sb.Draw(TextureAssets.InventoryBack.Value, cell, Color.White * 0.85f);
			int gem = GemPack.Get(staff.Packed, i);
			if (gem >= 0) ItemSlot.DrawItemIcon(ContentSamples.ItemsByType[GemTraits.ItemOf(gem)], ItemSlot.Context.InventoryItem, sb, cell.Center.ToVector2(), 1f, 36f, Color.White);
			if (!cell.Contains(Main.mouseX, Main.mouseY)) continue;
			Main.hoverItemName = gem < 0 ? Language.GetTextValue("Mods.Wispbound.Gems.Empty")
				: Lang.GetItemNameValue(GemTraits.ItemOf(gem)) + "\n" + Language.GetTextValue("Mods.Wispbound.Gems." + (staff.Hard ? "Hard." : "Effect.") + gem);
			if (Main.mouseLeft && Main.mouseLeftRelease) Click(player, staff, i);
		}
		return true;
	}

	private static void Click(Player player, IGemSocketed staff, int slot) {
		int current = GemPack.Get(staff.Packed, slot), held = GemTraits.GemOf(Main.mouseItem.type);
		if (held < 0 && !Main.mouseItem.IsAir) return;
		if (held >= 0) {
			// One gem leaves the cursor for the socket; the one that was there goes back to the player, never lost.
			if (Main.mouseItem.stack > 1) {
				Main.mouseItem.stack--;
				if (current >= 0) player.QuickSpawnItem(player.GetSource_Misc("GemStaff"), GemTraits.ItemOf(current));
			}
			else if (current >= 0) Main.mouseItem = new Item(GemTraits.ItemOf(current));
			else Main.mouseItem.TurnToAir();
			staff.Packed = GemPack.Put(staff.Packed, slot, held);
		}
		else if (current >= 0) {
			Main.mouseItem = new Item(GemTraits.ItemOf(current));
			staff.Packed = GemPack.Put(staff.Packed, slot, -1);
		}
		SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.6f, Pitch = 0.3f });
	}
}
