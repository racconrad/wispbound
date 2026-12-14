using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Items.Lost;

// A relic that woke: it gives light in the hand and on the ground.
public abstract class AwakenedRelic : ModItem
{
	protected abstract Color Glow { get; }

	public override void HoldItem(Player player) {
		if (Main.dedServ) return;
		Lighting.AddLight(player.Center, Glow.ToVector3() * 0.6f);
		if (Main.rand.NextBool(8))
			new SparkParticle(player.Center + Main.rand.NextVector2Circular(24f, 30f), new Vector2(0f, -0.6f), Glow, 0.8f, 36, 0.98f).Emit();
	}

	public override void PostUpdate() => Lighting.AddLight(Item.Center, Glow.ToVector3() * 0.5f);
}
