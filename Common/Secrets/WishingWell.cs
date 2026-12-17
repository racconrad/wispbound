using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Secrets;

// A fallen star thrown down the water shaft of a built well buys a wish, once a day and once a night.
public class WishingWell : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ItemID.FallenStar;

	// Only a star a player threw: those that fall on their own carry no grab delay.
	public override void Update(Item item, ref float gravity, ref float maxFallSpeed) {
		if (!WispboundWorldConfig.Now.WishingWell || Main.netMode == NetmodeID.MultiplayerClient
			|| item.noGrabDelay <= 0 || !item.wet || item.lavaWet || item.honeyWet) return;
		if (!Holds(item)) return;
		Player wisher = Main.player[Player.FindClosest(item.position, item.width, item.height)];
		if (!wisher.active || wisher.dead) return;
		item.noGrabDelay = 0;
		if (!WellDays.Take(wisher.name)) WishOutcome.Speak(Main.dayTime ? "RestDay" : "RestNight", item.Center, WellBreath.Quiet);
		else {
			if (--item.stack <= 0) item.TurnToAir();
			WishOutcome.Grant(SecretRules.Draw(Main.rand.Next(100)), wisher, item.Center);
		}
		NetMessage.SendData(MessageID.SyncItem, -1, -1, null, item.whoAmI);
	}

	internal static bool Holds(Item item) {
		Point at = item.Center.ToTileCoordinates();
		return WellSite.Contains(at) && SecretRules.Well(Wall(at, -1), Wall(at, 1));
	}

	private static int Wall(Point at, int side) {
		for (int step = 1; step <= 4; step++)
			if (WorldGen.SolidTile(at.X + side * step, at.Y)) return step;
		return 0;
	}
}
