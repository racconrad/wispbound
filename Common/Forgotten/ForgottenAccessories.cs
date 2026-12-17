using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Forgotten;

// Accessories nobody keeps, each given a reason to be worn.
public class ForgottenAccessories : GlobalItem
{
	private static readonly Dictionary<int, string> Kept = new() {
		[ItemID.Shackle] = "Shackle", [ItemID.Aglet] = "Aglet", [ItemID.FlowerBoots] = "FlowerBoots",
		[ItemID.Flipper] = "Flipper", [ItemID.JellyfishNecklace] = "JellyfishNecklace",
	};

	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => Kept.ContainsKey(entity.type);

	public override void UpdateAccessory(Item item, Player player, bool hideVisual) {
		if (!WispboundWorldConfig.Now.ForgottenAccessories) return;
		switch (item.type) {
			case ItemID.Shackle when player.statLife <= player.statLifeMax2 / 2:
				player.noKnockback = true;
				player.statDefense += 4;
				break;
			case ItemID.Aglet:
				if (player.GetModPlayer<ForgottenPlayer>().Running >= 180) player.GetDamage(DamageClass.Generic) += 0.12f;
				break;
			case ItemID.FlowerBoots when OnGrass(player):
				player.lifeRegen += 4;
				break;
			case ItemID.Flipper when player.wet:
				player.statDefense += 4;
				player.GetDamage(DamageClass.Generic) += 0.1f;
				break;
			case ItemID.JellyfishNecklace:
				player.thorns += 0.8f;
				break;
		}
	}

	private static bool OnGrass(Player player) {
		Tile under = Framing.GetTileSafely((int)(player.Center.X / 16f), (int)((player.position.Y + player.height + 1f) / 16f));
		return under.HasTile && (under.TileType == TileID.Grass || under.TileType == TileID.HallowedGrass || under.TileType == TileID.JungleGrass);
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (WispboundWorldConfig.Now.ForgottenAccessories) tooltips.Add(new TooltipLine(Mod, "Forgotten", Language.GetTextValue("Mods.Wispbound.Forgotten." + Kept[item.type])));
	}
}

public class ForgottenPlayer : ModPlayer
{
	// Ticks of unbroken running.
	internal int Running;

	public override void PostUpdate() => Running = Math.Abs(Player.velocity.X) > 3f ? Math.Min(Running + 1, 180) : 0;
}
