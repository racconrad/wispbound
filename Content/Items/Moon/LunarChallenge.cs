using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs;

namespace Wispbound.Content.Items.Moon;

// Calls the moon onto the next boss summoned: stronger, and worth more tribute.
public class LunarChallenge : ModItem
{
	private const int Duration = 10 * 60 * 60;

	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.maxStack = Item.CommonMaxStack;
		Item.consumable = true;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.useTime = Item.useAnimation = 30;
		Item.UseSound = SoundID.Item29;
		Item.rare = ItemRarityID.LightPurple;
	}

	// Not a potion: quick buff must never spend it.
	public override bool CanUseItem(Player player) => !player.HasBuff<LunarChallengeBuff>();

	public override bool? UseItem(Player player) {
		if (player.whoAmI == Main.myPlayer) player.AddBuff(ModContent.BuffType<LunarChallengeBuff>(), Duration);
		return true;
	}
}
