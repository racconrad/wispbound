using Microsoft.Xna.Framework;
using Terraria.GameContent.UI;
using Terraria.ModLoader;
using Wispbound.Content.Items.Moon;

namespace Wispbound.Common.Moon;

public class LunarCurrency : ModSystem
{
	public static int Id { get; private set; }

	// Before shops are built, which happens during content setup.
	public override void OnModLoad() =>
		Id = CustomCurrencyManager.RegisterCurrency(new Coin(ModContent.ItemType<LunarTribute>()));

	private sealed class Coin : CustomCurrencySingleCoin
	{
		public Coin(int item) : base(item, 9999L) {
			CurrencyTextKey = "Mods.Wispbound.Moon.Currency";
			CurrencyTextColor = new Color(190, 210, 255);
		}
	}
}
