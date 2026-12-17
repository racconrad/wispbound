using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Prism;

public class VerdantHeart : PlaceholderItem
{
	protected override int Look => ItemID.NaturesGift;

	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.accessory = true;
		Item.expert = true;
		Item.rare = ItemRarityID.Expert;
		Item.value = Item.sellPrice(gold: 8);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.lifeRegen += 4;
		player.GetModPlayer<VerdantPlayer>().Heart = true;
	}
}

// Under 30 % life a cocoon shields the wearer for two seconds, once a minute.
public class VerdantPlayer : ModPlayer
{
	private const int Shield = 120, Recharge = 3600;
	public bool Heart;
	private int cooldown;

	public override void ResetEffects() => Heart = false;

	public override void PostUpdate() {
		if (cooldown > 0) cooldown--;
		if (!Heart || cooldown > 0 || Player.statLife >= Player.statLifeMax2 * 0.3f) return;
		cooldown = Recharge;
		Player.SetImmuneTimeForAllTypes(Shield);
		SoundEngine.PlaySound(SoundID.Item29, Player.Center);
		VfxArt.DustBurst(Player.Center, new Microsoft.Xna.Framework.Color(120, 255, 90), 24, 40f, 5f, 1.3f);
	}
}
