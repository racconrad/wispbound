using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Moon;

// What some townsfolk only bring out under a starry night.
public class StarNightShops : GlobalNPC
{
	public override void ModifyShop(NPCShop shop) {
		Condition night = new("Mods.Wispbound.Night.StarCondition", () => StarNight.Active);
		void Sell(int type, int gold, params Condition[] extra) =>
			shop.Add(new Item(type) { shopCustomPrice = Item.buyPrice(gold: gold) }, [night, .. extra]);

		switch (shop.NpcType) {
			case NPCID.Merchant:
				shop.Add(new Item(ItemID.FallenStar) { shopCustomPrice = Item.buyPrice(silver: 25) }, night);
				Sell(ItemID.ShinyRedBalloon, 8);
				Sell(ItemID.Starfury, 10);
				break;
			case NPCID.ArmsDealer:
				Sell(ItemID.StarCannon, 40, Condition.DownedSkeletron);
				break;
			case NPCID.Dryad:
				Sell(ItemID.LifeCrystal, 5);
				break;
			case NPCID.GoblinTinkerer:
				Sell(ItemID.LuckyHorseshoe, 8);
				break;
			case NPCID.Wizard:
				Sell(ItemID.ManaCrystal, 3);
				Sell(ItemID.CelestialMagnet, 15);
				break;
		}
	}
}
