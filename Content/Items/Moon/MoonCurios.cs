using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon;

namespace Wispbound.Content.Items.Moon;

// The priestess's own wonders.
public abstract class MoonCurio : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.useTime = Item.useAnimation = 30;
		Item.UseSound = SoundID.Item29;
		Item.rare = ItemRarityID.LightPurple;
		Item.value = Item.sellPrice(gold: 2);
	}
}

// Carries the wielder back to where they last fell.
public class MoonMirror : MoonCurio
{
	public override void SetDefaults() {
		base.SetDefaults();
		Item.value = Item.sellPrice(gold: 1);
	}

	public override bool CanUseItem(Player player) => player.showLastDeath;

	public override bool? UseItem(Player player) {
		if (player.whoAmI != Main.myPlayer) return true;
		Vector2 spot = player.lastDeathPostion - player.Size / 2f;
		player.Teleport(spot, TeleportationStyleID.RodOfDiscord);
		if (Main.netMode == NetmodeID.MultiplayerClient)
			NetMessage.SendData(MessageID.TeleportEntity, number: 0, number2: player.whoAmI, number3: spot.X, number4: spot.Y,
				number5: TeleportationStyleID.RodOfDiscord);
		return true;
	}
}

// Used once: bosses pay a quarter more tributes.
public class TributeLantern : MoonCurio
{
	public override void SetDefaults() {
		base.SetDefaults();
		Item.consumable = true;
	}

	public override bool CanUseItem(Player player) => !player.GetModPlayer<MoonPurchases>().Lantern;

	public override bool? UseItem(Player player) {
		player.GetModPlayer<MoonPurchases>().Lantern = true;
		return true;
	}
}

// Used once: every tide fills a quarter faster.
public class TideSeal : MoonCurio
{
	public override void SetDefaults() {
		base.SetDefaults();
		Item.consumable = true;
	}

	public override bool CanUseItem(Player player) => !player.GetModPlayer<MoonPurchases>().Seal;

	public override bool? UseItem(Player player) {
		player.GetModPlayer<MoonPurchases>().Seal = true;
		return true;
	}
}
