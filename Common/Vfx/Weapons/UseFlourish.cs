using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Arsenal;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Weapons;

// The burst each family throws at the start of a use.
internal static class UseFlourish
{
	private static readonly Color Fire = new(255, 200, 110);

	public static void Arm(ArmKind kind, Player player, Vector2 aim, Color color) {
		Vector2 hand = player.MountedCenter, muzzle = hand + aim * 34f;
		switch (kind) {
			case ArmKind.Gun or ArmKind.Repeater:
				Glow(muzzle, Fire, 0.6f);
				Smoke(muzzle, aim, 2);
				Casing(player);
				break;
			case ArmKind.Auto:
				Glow(muzzle, Fire, 0.45f);
				Casing(player);
				break;
			case ArmKind.Shotgun:
				Glow(muzzle, Fire, 1.1f);
				Cone(muzzle, aim, Fire, 10, 0.7f);
				Smoke(muzzle, aim, 6);
				Casing(player);
				Casing(player);
				break;
			case ArmKind.Launcher:
				new RingParticle(muzzle, Fire, 6f, 44f, 14).Emit();
				// The blast leaves by the back too.
				Smoke(hand - aim * 24f, -aim, 12);
				break;
			case ArmKind.Flamer:
				Glow(muzzle, new Color(255, 130, 40), 0.5f);
				break;
			case ArmKind.Bow:
				// The string snaps at both limbs.
				Vector2 side = aim.RotatedBy(MathHelper.PiOver2) * 16f;
				Cone(hand + aim * 14f + side, side.SafeNormalize(Vector2.UnitY), color, 3, 0.4f);
				Cone(hand + aim * 14f - side, -side.SafeNormalize(Vector2.UnitY), color, 3, 0.4f);
				break;
			case ArmKind.Staff:
				Vector2 tip = hand + aim * 48f;
				Glow(tip, color, 0.8f);
				new RingParticle(tip, color, 20f, 4f, 16).Emit();
				for (int i = 0; i < 6; i++) {
					Vector2 way = (i * MathHelper.TwoPi / 6f).ToRotationVector2();
					new SparkParticle(tip + way * 4f, way.RotatedBy(1.2f) * 3f, color, 0.8f, 18, 0.9f).Emit();
				}
				break;
			case ArmKind.Tome:
				new RingParticle(hand + aim * 26f, color, 6f, 30f, 20).Emit();
				// Loose pages of light lifting off the book.
				for (int i = 0; i < 5; i++)
					new ShardParticle(hand + aim * 16f, new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-3f, -1f)), Color.Lerp(color, Color.White, 0.6f), 0.6f, 30, 0.95f, 0.05f).Emit();
				break;
			case ArmKind.Caster:
				new RingParticle(muzzle, color, 2f, 22f, 10).Emit();
				new RingParticle(muzzle + aim * 10f, color, 2f, 14f, 14).Emit();
				break;
		}
	}

	// Spears, whips, summoning staves and whatever leaves the hand.
	public static void Other(Item item, Player player, Vector2 aim, Color color) {
		Vector2 hand = player.MountedCenter;
		if (ItemID.Sets.Spears[item.type]) {
			for (int i = -1; i <= 1; i++)
				new SparkParticle(hand + aim.RotatedBy(MathHelper.PiOver2) * (i * 8f) + aim * 20f, aim * (12f - System.Math.Abs(i) * 3f), color, 1.2f, 12, 0.88f).Emit();
		}
		else if (item.shoot > ProjectileID.None && ProjectileID.Sets.IsAWhip[item.shoot])
			Cone(hand + aim * 12f, aim, color, 5, 0.5f);
		else if (item.CountsAsClass(DamageClass.Summon)) {
			new RingParticle(player.Bottom, color, 6f, 46f, 22).Emit();
			for (int i = 0; i < 10; i++)
				new SparkParticle(player.Bottom + new Vector2(Main.rand.NextFloat(-24f, 24f), 0f), new Vector2(0f, -Main.rand.NextFloat(1f, 4f)), color, 0.8f, 28, 0.95f).Emit();
		}
		else if (item.noUseGraphic) {
			new RingParticle(hand + aim * 18f, color, 4f, 20f, 10).Emit();
			Cone(hand + aim * 18f, aim, color, 4, 0.3f);
		}
	}

	private static void Glow(Vector2 at, Color color, float scale) => new GlowParticle(at, Vector2.Zero, color, scale, 7).Emit();

	private static void Cone(Vector2 at, Vector2 aim, Color color, int count, float spread) {
		for (int i = 0; i < count; i++)
			new SparkParticle(at, aim.RotatedByRandom(spread) * Main.rand.NextFloat(2f, 8f), color, 0.8f, 14, 0.9f).Emit();
	}

	private static void Smoke(Vector2 at, Vector2 way, int count) {
		for (int i = 0; i < count; i++)
			Dust.NewDustPerfect(at, DustID.Smoke, way.RotatedByRandom(0.5f) * Main.rand.NextFloat(0.5f, 3f), 120, default, 1.2f).noGravity = true;
	}

	private static void Casing(Player player) =>
		Dust.NewDustPerfect(player.MountedCenter, DustID.Copper, new Vector2(-player.direction * Main.rand.NextFloat(1f, 2.5f), -2.5f), 0, default, 1f);
}
