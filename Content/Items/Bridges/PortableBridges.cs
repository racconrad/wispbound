using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Prism;
using Wispbound.Content.Tiles.Bridges;

namespace Wispbound.Content.Items.Bridges;

// One use lays a bridge from your feet toward the cursor, up to 60 tiles, and stops at the first wall on the way.
public abstract class PortableBridge : PlaceholderItem
{
	private const int Reach = 60;
	protected abstract int Tile { get; }

	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.maxStack = 20;
		Item.consumable = true;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.UseSound = SoundID.Item23;
		Item.rare = ItemRarityID.Green;
	}

	public override bool CanUseItem(Player player) => Lay(player, false) > 0;

	public override bool? UseItem(Player player) {
		if (player.whoAmI == Main.myPlayer) Lay(player, true);
		return true;
	}

	private int Lay(Player player, bool place) {
		int dir = Main.MouseWorld.X >= player.Center.X ? 1 : -1, row = (int)(player.Bottom.Y / 16f), from = (int)(player.Center.X / 16f), count = 0, last = from;
		for (int i = 1; i <= Reach; i++) {
			int x = from + dir * i;
			if (!WorldGen.InWorld(x, row, 10)) break;
			Tile tile = Main.tile[x, row];
			if (tile.HasTile && Main.tileSolid[tile.TileType]) break;
			if (tile.HasTile) continue;
			if (place) WorldGen.PlaceTile(x, row, Tile, true, true);
			count++;
			last = x;
		}
		if (place && count > 0 && Main.netMode != NetmodeID.SinglePlayer)
			NetMessage.SendTileSquare(-1, System.Math.Min(from, last), row, System.Math.Abs(last - from) + 1, 1);
		return count;
	}
}

public class PortableRopeBridge : PortableBridge
{
	protected override int Look => ItemID.RopeCoil;
	protected override int Tile => ModContent.TileType<RopeBridgeTile>();

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Wood, 40).AddIngredient(ItemID.Rope, 40).AddTile(TileID.WorkBenches).Register();
}

public class PortableObsidianBridge : PortableBridge
{
	protected override int Look => ItemID.ObsidianPlatform;
	protected override int Tile => ModContent.TileType<ObsidianBridgeTile>();

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Obsidian, 60).AddIngredient(ItemID.Rope, 40)
		.AddIngredient(ItemID.HellstoneBar, 4).AddTile(TileID.Anvils).Register();
}
