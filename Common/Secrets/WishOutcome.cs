using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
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
		if (item != ItemID.None) Item.NewItem(wisher.GetSource_FromThis(), well - new Vector2(0f, 96f), item, count);
		if (wish == Wish.Confused) Curse(wisher, BuffID.Confused, 480);
		if (wish == Wish.Dark) Curse(wisher, BuffID.Darkness, 1200);
		if (wish == Wish.Slimes)
			for (int i = 0; i < 4; i++)
				NPC.NewNPC(wisher.GetSource_FromThis(), (int)wisher.Center.X + (i - 2) * 48, (int)wisher.Center.Y - 320,
					hard ? NPCID.ToxicSludge : NPCID.BlueSlime);
		SoundEngine.PlaySound(wish >= Wish.Shoe ? SoundID.Item16 : SoundID.Item29, well);
		Tell(wisher, wish.ToString());
		// The well gave nothing: sometimes somebody finds that very funny.
		if (wish == Wish.Burp && Main.rand.NextBool(MockeryRules.WellOdds)) MockeryScreen.LaughAt(wisher);
	}

	private static void Curse(Player player, int buff, int time) {
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.AddPlayerBuff, -1, -1, null, player.whoAmI, buff, time);
		else player.AddBuff(buff, time);
	}

	public static void Tell(Player wisher, string key) {
		NetworkText text = NetworkText.FromKey("Mods.Wispbound.Well." + key);
		if (Main.netMode == NetmodeID.Server) ChatHelper.SendChatMessageToClient(text, new Color(150, 210, 255), wisher.whoAmI);
		else Main.NewText(text.ToString(), new Color(150, 210, 255));
	}
}
