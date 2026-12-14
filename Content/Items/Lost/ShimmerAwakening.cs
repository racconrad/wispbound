using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Lost;

// Watches a relic in the Shimmer: it gathers light while it sinks and shows its awakening when it turns.
public class ShimmerAwakening : GlobalItem
{
	private int left;
	private bool shown;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(Item item, bool lateInstantiation) => lateInstantiation
		&& (item.ModItem is RustedRelic || RustOf(item.type) != ItemID.None);

	private static int RustOf(int awakened) {
		if (awakened == ItemID.EnchantedSword) return ModContent.ItemType<RustedBlade>();
		if (awakened == ModContent.ItemType<EnchantedBow>()) return ModContent.ItemType<RustedBow>();
		if (awakened == ModContent.ItemType<EnchantedStaff>()) return ModContent.ItemType<RustedStaff>();
		return awakened == ModContent.ItemType<EnchantedLash>() ? ModContent.ItemType<RustedLash>() : ItemID.None;
	}

	public override void Update(Item item, ref float gravity, ref float maxFallSpeed) {
		if (Main.dedServ) return;
		if (left > 0) left--;
		if (item.ModItem is RustedRelic) {
			if (item.shimmerWet && !item.shimmered) AwakeningParticle.Gather(item.Center);
			return;
		}
		// The timer is only this high on the instant of the change.
		if (shown || !item.shimmered || item.shimmerTime <= 0.95f) return;
		shown = true;
		left = AwakeningParticle.Life;
		new AwakeningParticle(item, RustOf(item.type)).Emit();
		SoundEngine.PlaySound(SoundID.Item29, item.Center);
	}

	// The new shape stays hidden while the old one is still dissolving.
	public override bool PreDrawInWorld(Item item, Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch,
		Microsoft.Xna.Framework.Color lightColor, Microsoft.Xna.Framework.Color alphaColor, ref float rotation, ref float scale,
		int whoAmI) => left <= AwakeningParticle.Life / 2;
}
