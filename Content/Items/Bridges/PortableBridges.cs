using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Bridges;
using Wispbound.Content.Items.Prism;

namespace Wispbound.Content.Items.Bridges;

// The first use anchors the start, the second lays the bridge to the cursor; right-click or another item cancels.
public abstract class PortableBridge : PlaceholderItem
{
	public abstract bool Rope { get; }

	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.maxStack = 20;
		Item.consumable = true;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.UseSound = SoundID.Item23;
		Item.rare = ItemRarityID.Green;
		Item.value = Rope ? Item.sellPrice(silver: 1) : Item.sellPrice(silver: 80);
	}

	public override bool CanUseItem(Player player) {
		if (player.whoAmI != Main.myPlayer) return true;
		BridgePlayer bridge = player.GetModPlayer<BridgePlayer>();
		Point at = BridgePlan.Snap(Main.MouseWorld.ToTileCoordinates(), player);
		return bridge.Active
			? BridgePlan.Check(player, bridge.Start, at, BridgePlan.Path(bridge.Start, at, Rope)) == BridgeFault.None
			: BridgePlan.Anchor(player, at) == BridgeFault.None;
	}

	public override bool? UseItem(Player player) {
		if (player.whoAmI != Main.myPlayer) return true;
		BridgePlayer bridge = player.GetModPlayer<BridgePlayer>();
		Point at = BridgePlan.Snap(Main.MouseWorld.ToTileCoordinates(), player);
		if (!bridge.Active) {
			bridge.Begin(Item.type, at);
			return true;
		}
		BridgeNet.Confirm(Rope, bridge.Start, at);
		bridge.Active = false;
		bridge.Built = true;
		return true;
	}

	// The first click keeps the item; on a server the server takes it after checking the bridge.
	public override bool ConsumeItem(Player player) {
		BridgePlayer bridge = player.GetModPlayer<BridgePlayer>();
		bool built = bridge.Built;
		bridge.Built = false;
		return built && Main.netMode == NetmodeID.SinglePlayer;
	}
}

public class PortableRopeBridge : PortableBridge
{
	public override bool Rope => true;

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Wood, 40).AddIngredient(ItemID.Rope, 40).AddTile(TileID.WorkBenches).Register();
}

public class PortableObsidianBridge : PortableBridge
{
	public override bool Rope => false;

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Obsidian, 60).AddIngredient(ItemID.Rope, 40)
		.AddIngredient(ItemID.HellstoneBar, 4).AddTile(TileID.Anvils).Register();
}
