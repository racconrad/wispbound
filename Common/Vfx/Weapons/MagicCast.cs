using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI;
using Wispbound.Common.Arsenal;
using Wispbound.Common.Config;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Weapons;

// What a charged spell looks like, by the kind of thing casting it: staff, tome or wand.
internal static class MagicCast
{
	private static Vector2 Aim(Player player) => (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);

	// Where the power collects, matching the charge pose.
	private static Vector2 Focus(ArmKind kind, Player player, float share) => player.MountedCenter + kind switch {
		ArmKind.Staff => new Vector2(player.direction * 14f, -28f - 6f * share),
		ArmKind.Tome => new Vector2(player.direction * 14f, 2f - 8f * share),
		_ => Aim(player) * 30f,
	};

	public static void Gather(ArmKind kind, Player player, float share) {
		if (!Effects.UseAnimations) return;
		Color color = ItemRarity.GetColor(player.HeldItem.rare);
		Vector2 focus = Focus(kind, player, share);
		uint time = Main.GameUpdateCount;
		switch (kind) {
			case ArmKind.Staff when time % 3 == 0:
				// Motes pulled in to the tip of the staff.
				Vector2 from = Main.rand.NextVector2CircularEdge(1f, 1f) * (44f - 26f * share);
				new SparkParticle(focus + from, -from / 14f, color, 0.8f + share * 0.4f, 14, 1f).Emit();
				break;
			case ArmKind.Tome when time % 4 == 0:
				// Pages circling the open book.
				Vector2 round = (time * 0.18f).ToRotationVector2() * new Vector2(26f, 14f);
				new ShardParticle(focus + round, round.RotatedBy(MathHelper.PiOver2) * 0.08f, Color.Lerp(color, Color.White, 0.6f), 0.6f, 24, 0.96f, 0f).Emit();
				break;
			case ArmKind.Caster when time % 8 == 0:
				new RingParticle(focus, color, 2f, 8f + 16f * share, 12).Emit();
				break;
		}
	}

	public static void Release(ArmKind kind, Player player) {
		if (!Effects.UseAnimations) return;
		Color color = ItemRarity.GetColor(player.HeldItem.rare);
		Vector2 aim = Aim(player), focus = Focus(kind, player, 1f);
		switch (kind) {
			case ArmKind.Staff:
				// The staff comes down and the ground answers.
				new RingParticle(player.Bottom, color, 8f, 76f, 24).Emit();
				new GlowParticle(focus, Vector2.Zero, color, 1.4f, 12).Emit();
				for (int i = 0; i < 14; i++)
					new SparkParticle(player.Bottom + new Vector2(Main.rand.NextFloat(-30f, 30f), 0f), new Vector2(0f, -Main.rand.NextFloat(3f, 8f)), color, 1f, 26, 0.93f).Emit();
				break;
			case ArmKind.Tome:
				// Pages burst out of the book in a fan.
				for (int i = -7; i <= 7; i++)
					new ShardParticle(focus, aim.RotatedBy(i * 0.11f) * Main.rand.NextFloat(5f, 9f), Color.Lerp(color, Color.White, 0.6f), 0.8f, 28, 0.93f, 0.06f).Emit();
				break;
			default:
				// Three rings leave the wand one inside the other.
				for (int i = 0; i < 3; i++)
					new RingParticle(player.MountedCenter + aim * (26f + 22f * i), color, 3f, 30f - 7f * i, 14 + 4 * i).Emit();
				break;
		}
	}
}
