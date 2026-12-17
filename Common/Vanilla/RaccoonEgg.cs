using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon;

namespace Wispbound.Common.Vanilla;

/// <summary>A secret: the raccoon plush thrown into the shimmer rises in a far too dramatic rite and comes back a prismatic raccoon.</summary>
public class RaccoonEgg : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstantiation) => item.type == ItemID.SpiffoPlush;

	public override void Update(Item item, ref float gravity, ref float maxFallSpeed) {
		if (!item.shimmerWet || Main.netMode == NetmodeID.MultiplayerClient) return;
		int stack = item.stack;
		item.TurnToAir();
		item.active = false;
		// The rite is a projectile so every player sees it; it hands the new pet over when it ends.
		Projectile.NewProjectile(item.GetSource_FromThis(), item.Center, Vector2.Zero,
			ModContent.ProjectileType<Content.Projectiles.Pets.RaccoonAscension>(), 0, 0f, Main.myPlayer, stack);
		BlueMoon.Announce("Mods.Wispbound.Easter.Ascending", new Color(255, 170, 220));
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncItem, number: item.whoAmI);
	}
}
