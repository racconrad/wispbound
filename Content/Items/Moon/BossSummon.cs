using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Moon;

public abstract class BossSummon : ModItem
{
	protected abstract int Boss { get; }

	protected abstract bool Allowed(Player player);

	public override void SetStaticDefaults() => ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;

	public override void SetDefaults() {
		Item.width = Item.height = 46;
		Item.maxStack = Item.CommonMaxStack;
		Item.rare = ItemRarityID.Orange;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.consumable = true;
	}

	public override bool CanUseItem(Player player) => !NPC.AnyNPCs(Boss) && Allowed(player);

	public override bool? UseItem(Player player) {
		if (player.whoAmI != Main.myPlayer) return true;
		SoundEngine.PlaySound(SoundID.Roar, player.Center);
		if (Main.netMode != NetmodeID.MultiplayerClient)
			NPC.SpawnOnPlayer(player.whoAmI, Boss);
		else
			NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: Boss);
		return true;
	}
}
