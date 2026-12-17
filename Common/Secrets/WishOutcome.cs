using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Mockery;

namespace Wispbound.Common.Secrets;

// What a wish brings: a prize fit for the world's stage, a joke or a small punishment.
internal static class WishOutcome
{
	public static void Grant(Wish wish, Player wisher, Vector2 well) {
		bool hard = Main.hardMode;
		var (item, count) = wish switch {
			Wish.Change => (ItemID.SilverCoin, 1),
			Wish.Potions => (hard ? ItemID.GreaterHealingPotion : ItemID.HealingPotion, 3),
			Wish.Cake => (ItemID.SliceOfCake, 2),
			Wish.Crate => (hard ? ItemID.IronCrateHard : ItemID.IronCrate, 1),
			Wish.Coins => (ItemID.GoldCoin, hard ? 5 : 1),
			Wish.Heart => (ItemID.LifeCrystal, 1),
			Wish.Golden => (hard ? ItemID.GoldenCrateHard : ItemID.GoldenCrate, 1),
			Wish.Treasure => (Main.rand.NextFromList(hard ? [ItemID.CoinRing, ItemID.LuckyCoin, ItemID.DiscountCard]
				: new int[] { ItemID.CloudinaBottle, ItemID.LuckyHorseshoe, ItemID.MagicMirror }), 1),
			Wish.Shoe => (ItemID.OldShoe, 1),
			Wish.Bunny => (ItemID.Bunny, 1),
			_ => (ItemID.None, 0),
		};
		Vector2 surface = Surface(well);
		if (item != ItemID.None) Pop(wisher, surface, item, count);
		if (wish == Wish.Confused) Curse(wisher, BuffID.Confused, 480);
		if (wish == Wish.Dark) Curse(wisher, BuffID.Darkness, 1200);
		if (wish == Wish.Slimes)
			for (int i = 0; i < 4; i++)
				NPC.NewNPC(wisher.GetSource_FromThis(), (int)wisher.Center.X + (i - 2) * 48, (int)wisher.Center.Y - 320,
					hard ? NPCID.ToxicSludge : NPCID.BlueSlime);
		Speak(wish.ToString(), surface, wish >= Wish.Shoe ? WellBreath.Joke : WellBreath.Prize);
		// The well gave nothing: sometimes somebody finds that very funny.
		if (wish == Wish.Burp && Main.rand.NextBool(MockeryRules.WellOdds)) MockeryScreen.LaughAt(wisher);
	}

	private static void Curse(Player player, int buff, int time) {
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.AddPlayerBuff, -1, -1, null, player.whoAmI, buff, time);
		else player.AddBuff(buff, time);
	}

	// Where the water ends over a thrown star.
	private static Vector2 Surface(Vector2 at) {
		Point tile = at.ToTileCoordinates();
		while (WorldGen.InWorld(tile.X, tile.Y - 1, 10) && Main.tile[tile.X, tile.Y - 1].LiquidAmount > 0) tile.Y--;
		return new Vector2(tile.X * 16f + 8f, tile.Y * 16f);
	}

	// The prize is thrown out of the hollow in an arc, to land among the roots.
	private static void Pop(Player wisher, Vector2 from, int type, int count) {
		int index = Item.NewItem(wisher.GetSource_FromThis(), from - new Vector2(0f, 12f), type, count);
		if (index >= Main.maxItems) return;
		Main.item[index].velocity = new Vector2(Main.rand.NextFloat(-1.6f, 1.6f), -6.5f);
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncItem, -1, -1, null, index);
	}

	// The tree's answer, shown on every screen that is near: the projectile is synced, so its effects and its text need no packet.
	public static void Speak(string key, Vector2 at, int mood) =>
		Projectile.NewProjectile(new EntitySource_WorldEvent(), at, Vector2.Zero, ModContent.ProjectileType<WellBreath>(), 0, 0f, Main.myPlayer, WellBreath.Keys.IndexOf(key), mood);

	// Chat, for the moon's easter egg only.
	public static void Tell(Player wisher, string key) {
		NetworkText text = NetworkText.FromKey("Mods.Wispbound.Well." + key);
		if (Main.netMode == NetmodeID.Server) ChatHelper.SendChatMessageToClient(text, new Color(150, 210, 255), wisher.whoAmI);
		else Main.NewText(text.ToString(), new Color(150, 210, 255));
	}
}
