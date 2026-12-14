using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Default;
using Terraria.UI;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Crystals
{
	// The rune section of the inventory: a small panel left of the equipment column. It holds only the slots that are open,
	// so a new character sees one and each unlock adds the next.
	public class CrystalPanel : ModSystem
	{
		private const int Size = CrystalSlotFx.Size, Gap = 20, PadX = 18, SlotTop = 50, MinWidth = 124, Height = SlotTop + Size + 28;

		// tModLoader keeps the modded slot items internal; ItemSlot needs the array itself to click and draw them.
		private static readonly FieldInfo Items = typeof(ModAccessorySlotPlayer).GetField("exAccessorySlot", BindingFlags.Instance | BindingFlags.NonPublic);
		private static readonly Rectangle[] Slots = new Rectangle[4];

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			int index = layers.FindIndex(l => l.Name == "Vanilla: Inventory");
			if (index >= 0) layers.Insert(index + 1, new LegacyGameInterfaceLayer("Wispbound: Resonance Gear", Draw, InterfaceScaleType.UI));
		}

		private static bool Draw() {
			Player player = Main.LocalPlayer;
			if (!Main.playerInventory || Main.mapFullscreen || !player.active) return true;
			int open = 0;
			for (int r = 0; r < 4; r++)
				if (CrystalSlots.Unlocked(player, (GearRole)r)) open++;
			if (open == 0) return true;

			SpriteBatch sb = Main.spriteBatch;
			int row = open * Size + (open - 1) * Gap, width = Math.Max(MinWidth, row + 2 * PadX);
			// Beside the vanilla equipment column, level with its first slot, kept on screen on short windows.
			int y = Math.Clamp(AccessorySlotLoader.DrawVerticalAlignment, 8, Math.Max(8, Main.screenHeight - Height - 12));
			Rectangle panel = new(Main.screenWidth - 200 - width, y, width, Height);
			if (panel.Contains(Main.mouseX, Main.mouseY)) player.mouseInterface = true;
			CrystalPanelArt.Background(sb, panel);
			Utils.DrawBorderString(sb, Language.GetTextValue("Mods.Wispbound.Crystals.Panel"), new Vector2(panel.X + 18, panel.Y + 12), new Color(170, 220, 255), 0.9f);
			DrawToggle(sb, player, panel);

			int x = panel.X + (width - row) / 2;
			for (int r = 0; r < 4; r++) {
				Slots[r] = CrystalSlots.Unlocked(player, (GearRole)r) ? new Rectangle(x, panel.Y + SlotTop, Size, Size) : Rectangle.Empty;
				if (!Slots[r].IsEmpty) x += Size + Gap;
			}
			CrystalSlotFx.Links(sb, Slots);
			Item[] items = (Item[])Items.GetValue(player.GetModPlayer<ModAccessorySlotPlayer>());
			for (int r = 0; r < 4; r++)
				if (!Slots[r].IsEmpty) DrawSlot(sb, items, (GearRole)r, Slots[r]);
			return true;
		}

		// The eye button hides every rune orbiting a player, yours and other players', on this screen only.
		private static void DrawToggle(SpriteBatch sb, Player player, Rectangle panel) {
			RunePlayer runes = player.GetModPlayer<RunePlayer>();
			Rectangle button = new(panel.Right - 16 - 24, panel.Y + 8, 24, 24);
			bool over = button.Contains(Main.mouseX, Main.mouseY) && !PlayerInput.IgnoreMouseInterface;
			if (over) {
				player.mouseInterface = true;
				Main.hoverItemName = Language.GetTextValue(runes.hidden ? "Mods.Wispbound.Crystals.Show" : "Mods.Wispbound.Crystals.Hide");
				if (Main.mouseLeft && Main.mouseLeftRelease) {
					runes.hidden = !runes.hidden;
					SoundEngine.PlaySound(SoundID.MenuTick);
				}
			}
			Color color = runes.hidden ? new Color(120, 120, 150) : new Color(160, 225, 255);
			sb.Draw(CrystalSlotFx.Panel, button.Location.ToVector2(), new Rectangle(runes.hidden ? 72 : 48, 0, 24, 24), over ? Color.White : color * 0.85f);
		}

		private static void DrawSlot(SpriteBatch sb, Item[] items, GearRole role, Rectangle rect) {
			int type = CrystalSlots.TypeFor(role);
			bool empty = items[type].IsAir;
			CrystalSlotFx.Plate(sb, role, rect);

			if (rect.Contains(Main.mouseX, Main.mouseY) && !PlayerInput.IgnoreMouseInterface) {
				Main.LocalPlayer.mouseInterface = true;
				// Contexts mirror AccessorySlotLoader: negative to click, positive to hover.
				ItemSlot.OverrideHover(items, ItemSlot.Context.EquipAccessory, type);
				ItemSlot.LeftClick(items, -ItemSlot.Context.EquipAccessory, type);
				ItemSlot.MouseHover(items, ItemSlot.Context.EquipAccessory, type);
				if (empty) Main.hoverItemName = Language.GetTextValue("Mods.Wispbound.Crystals.Slot." + role) + "\n" + Language.GetTextValue("Mods.Wispbound.Crystals.Hint." + role);
			}

			// Only the icon: the ring frame is the slot, so no square vanilla background shows over it.
			if (!empty) ItemSlot.DrawItemIcon(items[type], ItemSlot.Context.EquipAccessory, sb, rect.Center.ToVector2(), 1f, 34f, Color.White);

			Color label = Color.Lerp(CrystalSlotFx.Look(Main.LocalPlayer.GetModPlayer<ResonancePlayer>(), role).color, Color.White, 0.5f);
			Utils.DrawBorderString(sb, Language.GetTextValue("Mods.Wispbound.Crystals.Role." + role), new Vector2(rect.Center.X, rect.Bottom + 4), label, 0.75f, 0.5f);
		}
	}
}
