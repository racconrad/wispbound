using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Content.Items.Secrets;

namespace Wispbound.Common.Secrets;

// Five fallen stars and two torches given to open water under a visible moon bring down the little one.
public class MoonPetOffering : GlobalItem
{
	private const float Around = 320f;
	// Long enough to gather the rest before the thrower can take it back.
	private const int Rest = 600;

	private bool offered;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
		lateInstantiation && (entity.type == ItemID.FallenStar || ItemID.Sets.Torches[entity.type]);

	public override void Update(Item item, ref float gravity, ref float maxFallSpeed) {
		if (!WispboundWorldConfig.Now.MoonSecret || Main.netMode == NetmodeID.MultiplayerClient || !item.wet || item.lavaWet
			|| item.honeyWet || item.shimmerWet || !MoonShines(item)) return;
		if (!offered) {
			// Only what a player threw, and a well keeps its own stars.
			if (item.noGrabDelay <= 0 || WishingWell.Holds(item)) return;
			offered = true;
			item.noGrabDelay = Rest;
			NetMessage.SendData(MessageID.SyncItem, -1, -1, null, item.whoAmI);
		}
		Gather(item);
	}

	private static bool MoonShines(Item item) =>
		!Main.dayTime && Main.GetMoonPhase() != MoonPhase.Empty && item.Center.Y < Main.worldSurface * 16.0;

	private static bool Near(Item other, Item item) =>
		other.active && other.TryGetGlobalItem(out MoonPetOffering mark) && mark.offered && other.Distance(item.Center) < Around;

	private static void Gather(Item item) {
		int stars = 0, torches = 0;
		foreach (Item other in Main.item) {
			if (!Near(other, item)) continue;
			if (other.type == ItemID.FallenStar) stars += other.stack;
			else torches += other.stack;
		}
		if (!SecretRules.Offering(stars, torches)) return;
		Player giver = Main.player[Player.FindClosest(item.position, item.width, item.height)];
		if (!giver.active || giver.dead) return;
		Take(item, SecretRules.Stars, SecretRules.Torches);
		Item.NewItem(giver.GetSource_FromThis(), giver.Hitbox, ModContent.ItemType<MoonPebble>());
		SoundEngine.PlaySound(SoundID.Item4, item.Center);
		WishOutcome.Tell(giver, "Moon");
	}

	private static void Take(Item item, int stars, int torches) {
		for (int i = 0; i < Main.maxItems; i++) {
			Item other = Main.item[i];
			if (!Near(other, item)) continue;
			bool star = other.type == ItemID.FallenStar;
			int taken = System.Math.Min(other.stack, star ? stars : torches);
			if (taken == 0) continue;
			if (star) stars -= taken;
			else torches -= taken;
			if ((other.stack -= taken) <= 0) other.TurnToAir();
			NetMessage.SendData(MessageID.SyncItem, -1, -1, null, i);
		}
	}
}
