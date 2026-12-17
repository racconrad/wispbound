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
	// Whoever threw it: the game names them in ownIgnore for the first moments after a throw.
	private int thrower = -1;

	public override bool InstancePerEntity => true;

	// A copy in a pack or on the ground starts fresh, so a star taken out of a pool is not still an offering.
	public override GlobalItem Clone(Item from, Item to) {
		var copy = (MoonPetOffering)base.Clone(from, to);
		(copy.offered, copy.thrower) = (false, -1);
		return copy;
	}

	public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
		lateInstantiation && (entity.type == ItemID.FallenStar || ItemID.Sets.Torches[entity.type]);

	public override void Update(Item item, ref float gravity, ref float maxFallSpeed) {
		if (item.ownIgnore >= 0) thrower = item.ownIgnore;
		if (!WispboundWorldConfig.Now.MoonSecret || Main.netMode == NetmodeID.MultiplayerClient || !item.wet || item.lavaWet
			|| item.honeyWet || item.shimmerWet || !MoonShines(item)) return;
		if (!offered) {
			// Only what a player threw, and a well keeps its own stars.
			if (item.noGrabDelay <= 0 || WishingWell.Holds(item)) return;
			offered = true;
			item.noGrabDelay = Rest;
			NetMessage.SendData(MessageID.SyncItem, -1, -1, null, item.whoAmI);
		}
		Gather(item, thrower);
	}

	private static bool MoonShines(Item item) =>
		!Main.dayTime && Main.GetMoonPhase() != MoonPhase.Empty && item.Center.Y < Main.worldSurface * 16.0;

	private static bool Near(Item other, Item item) =>
		other.active && other.TryGetGlobalItem(out MoonPetOffering mark) && mark.offered && other.Distance(item.Center) < Around;

	private static void Gather(Item item, int thrower) {
		int stars = 0, torches = 0;
		foreach (Item other in Main.item) {
			if (!Near(other, item)) continue;
			if (other.type == ItemID.FallenStar) stars += other.stack;
			else torches += other.stack;
		}
		if (MoonPetNight.Answered || !SecretRules.Offering(stars, torches)) return;
		Player giver = thrower >= 0 && Main.player[thrower].active ? Main.player[thrower] : Main.player[Player.FindClosest(item.position, item.width, item.height)];
		if (!giver.active || giver.dead) return;
		Take(item, SecretRules.Stars, SecretRules.Torches);
		MoonPetNight.Answered = true;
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
