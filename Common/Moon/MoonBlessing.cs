using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Moon.Ui;

namespace Wispbound.Common.Moon;

// The eight blessings, in the order of Main.moonPhase.
public enum Blessing : byte { None, Fullness, Harvest, Edge, Reverie, Eclipse, Impulse, Guard, Echo }

// One blessing per weapon, kept on the item. Filling and releasing its tide lives in MoonTide.
public class MoonBlessing : GlobalItem
{
	public Blessing Kind;
	// This weapon's own tide, 0 to 1: hits fill it and the next one lets it go.
	public float Tide;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
		lateInstantiation && entity.damage > 0 && entity.maxStack == 1 && !entity.accessory && entity.ammo == 0;

	public static Blessing Of(Item item) => item != null && !item.IsAir && item.TryGetGlobalItem(out MoonBlessing b) ? b.Kind : Blessing.None;

	public static string Name(Blessing kind) => Language.GetTextValue("Mods.Wispbound.Moon.Name." + kind);

	// Protective moons read the same for everyone; the others depend on the weapon that bears them.
	public static string Effect(Blessing kind, Item weapon) {
		MoonStyle? style = weapon is { IsAir: false } ? MoonStyles.Of(weapon) : null;
		string key = style == MoonStyle.Foreign ? "Foreign"
			: kind is Blessing.Eclipse or Blessing.Impulse or Blessing.Guard or Blessing.Echo ? kind.ToString()
			: kind + "." + (style?.ToString() ?? "Any");
		return Language.GetTextValue("Mods.Wispbound.Moon.Effect." + key);
	}

	// A blade sheds moon motes along its swing; the wielder's own are in MoonTide.
	public override void MeleeEffects(Item item, Player player, Rectangle hitbox) {
		if (Kind != Blessing.None && Main.rand.NextBool(3))
			MoonTide.Mote(Main.rand.NextVector2FromRectangle(hitbox), Kind);
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (Kind == Blessing.None) return;
		string tide = Language.GetTextValue("Mods.Wispbound.Moon.Tide", (int)(Tide * 100f));
		tooltips.Add(new TooltipLine(Mod, "MoonBlessing", Name(Kind) + " (" + tide + "): " + Effect(Kind, item)) { OverrideColor = new Color(190, 210, 255) });
	}

	public override void PostDrawInInventory(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor,
		Color itemColor, Vector2 origin, float scale) {
		// A small moon in the corner of the slot, clear of the weapon.
		if (Kind != Blessing.None) MoonDial.Draw(spriteBatch, position + new Vector2(13f, 13f) * Main.inventoryScale, 3, Tide, MoonTide.Tint(Kind));
	}

	public override void SaveData(Item item, TagCompound tag) {
		if (Kind == Blessing.None) return;
		tag["moonBlessing"] = (byte)Kind;
		tag["moonTide"] = Tide;
	}

	public override void LoadData(Item item, TagCompound tag) {
		Kind = (Blessing)tag.GetByte("moonBlessing");
		Tide = tag.GetFloat("moonTide");
	}

	public override void NetSend(Item item, BinaryWriter writer) {
		writer.Write((byte)Kind);
		writer.Write((byte)(Tide * 255f));
	}

	public override void NetReceive(Item item, BinaryReader reader) {
		Kind = (Blessing)reader.ReadByte();
		Tide = reader.ReadByte() / 255f;
	}
}
