using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI;
using Wispbound.Common.Config;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Weapons;

// The flourishes of the staff and tome tricks. Owner side only: they start at the caster.
internal static class MagicCast
{
	// A staff cast with its mana full: the tip flares and sheds sparks along the aim.
	public static void Overflow(Player player, Vector2 velocity) {
		if (!Effects.UseAnimations) return;
		Color color = Color.Lerp(ItemRarity.GetColor(player.HeldItem.rare), Color.White, 0.5f);
		Vector2 aim = velocity.SafeNormalize(Vector2.UnitX), tip = player.MountedCenter + aim * 44f;
		new GlowParticle(tip, Vector2.Zero, color, 1.4f, 14).Emit();
		new RingParticle(tip, color, 4f, 40f, 16).Emit();
		for (int i = 0; i < 10; i++)
			new SparkParticle(tip, aim.RotatedByRandom(0.9f) * Main.rand.NextFloat(3f, 8f), color, 1f, 22, 0.93f).Emit();
	}

	// The tome flips its pages and the echo leaves with them.
	public static void PageFlip(Player player, Vector2 velocity) {
		if (!Effects.UseAnimations) return;
		Color color = Color.Lerp(ItemRarity.GetColor(player.HeldItem.rare), Color.White, 0.6f);
		Vector2 aim = velocity.SafeNormalize(Vector2.UnitX);
		for (int i = -4; i <= 4; i++)
			new ShardParticle(player.MountedCenter + aim * 14f, aim.RotatedBy(i * 0.15f) * Main.rand.NextFloat(3f, 7f), color, 0.7f, 24, 0.94f, 0.06f).Emit();
	}
}
