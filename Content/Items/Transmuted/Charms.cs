using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Moon;

namespace Wispbound.Content.Items.Transmuted;

public class GaleAnklet : TransmutedItem
{
	public override void SetDefaults() => Reshape(ItemID.AnkletoftheWind, 0);

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.moveSpeed += 0.15f;
		player.GetModPlayer<TransmutedCharms>().Gale = true;
	}
}

public class MoonGlimmer : TransmutedItem
{
	protected override int Origin => ItemID.Magiluminescence;
	protected override Color Tint => new(190, 215, 255);

	public override void SetDefaults() => Reshape(Origin, 0);

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.hasMagiluminescence = true;
		if (!Main.dayTime) player.moveSpeed += 0.15f;
		Lighting.AddLight(player.Center, 1f, 1.05f, 1.3f);
		player.GetModPlayer<TransmutedCharms>().Glimmer = true;
	}
}

public class FrostWarmer : TransmutedItem
{
	protected override int Origin => ItemID.HandWarmer;
	protected override Color Tint => new(170, 235, 255);

	public override void SetDefaults() => Reshape(Origin, 0);

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.buffImmune[BuffID.Chilled] = player.buffImmune[BuffID.Frozen] = player.buffImmune[BuffID.Frostburn] = true;
		player.GetModPlayer<TransmutedCharms>().Frost = true;
	}
}

public class MoonBand : TransmutedItem
{
	protected override int Origin => ItemID.BandofRegeneration;
	protected override Color Tint => new(255, 130, 120);

	public override void SetDefaults() => Reshape(Origin, 0);

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.lifeRegen += Main.dayTime ? 2 : 6;
		player.GetModPlayer<TransmutedCharms>().Band = true;
	}
}
