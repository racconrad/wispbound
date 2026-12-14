using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon;

namespace Wispbound.Common.Vanilla;

/// <summary>A secret: the raccoon plush thrown into the shimmer bursts into confetti.</summary>
public class RaccoonEgg : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstantiation) => item.type == ItemID.SpiffoPlush;

	public override void Update(Item item, ref float gravity, ref float maxFallSpeed) {
		if (!item.shimmerWet || Main.netMode == NetmodeID.MultiplayerClient) return;
		int stack = item.stack;
		item.SetDefaults(ItemID.Confetti);
		item.stack = stack;
		// The burst is a projectile so every player sees it.
		Projectile.NewProjectile(item.GetSource_FromThis(), item.Center, Vector2.Zero, ProjectileID.ConfettiGun, 0, 0f, Main.myPlayer);
		BlueMoon.Announce("Mods.Wispbound.Easter.Raccooned", new Color(255, 170, 220));
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncItem, number: item.whoAmI);
	}
}
