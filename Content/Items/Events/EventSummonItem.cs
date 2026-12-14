using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Content.Items.Events;

public abstract class EventSummonItem : ModItem
{
	protected abstract EventId Event { get; }

	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.maxStack = Item.CommonMaxStack;
		Item.consumable = true;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.useTime = Item.useAnimation = 30;
		Item.rare = ItemRarityID.Blue;
	}

	public override bool CanUseItem(Player player) =>
		EventSystem.CanSummon(Event, player) && player.ownedProjectileCounts[ModContent.ProjectileType<EventSignal>()] == 0;

	public override bool? UseItem(Player player) {
		if (player.whoAmI == Main.myPlayer) {
			SoundEngine.PlaySound(SoundID.Roar, player.position);
			Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, Vector2.Zero,
				ModContent.ProjectileType<EventSignal>(), 0, 0f, player.whoAmI, (float)Event);
		}
		return true;
	}
}
