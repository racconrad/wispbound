using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Vfx.Weapons;

namespace Wispbound.Common.Arsenal;

// What each kind adds to the shot being made. Every shot of the arsenal passes here, owner only.
internal static class ArsenalTricks
{
	public static void Shoot(Item item, Player player, ArmKind kind, ref Vector2 velocity, ref int damage, ref float knockback) {
		ArsenalPlayer arms = player.GetModPlayer<ArsenalPlayer>();
		float power = 1f;
		if (arms.Pull > 0f) {
			power += ArsenalRules.BowDraw * arms.Pull;
			velocity *= 1f + 0.25f * arms.Pull;
			knockback *= 1f + 0.3f * arms.Pull;
			if (arms.Crit) Flash(player, velocity, new Color(255, 230, 150));
		}
		int rounds = ArsenalRules.Magazine(kind, item).Rounds;
		if (rounds > 0) {
			bool first = kind == ArmKind.Launcher && arms.Spent == 0, last = arms.Spent == rounds - 1;
			if (first) power += ArsenalRules.FirstRocket;
			if (last && kind == ArmKind.Repeater) power += ArsenalRules.LastBolt;
			if (last && kind == ArmKind.Gun) arms.Crit = true;
			if (first || last) Flash(player, velocity, new Color(255, 160, 80));
			arms.Spent++;
		}
		if (ArsenalRules.Heats(kind)) power += (kind == ArmKind.Auto ? ArsenalRules.SpinBonus : ArsenalRules.HeatBonus) * arms.HeatShare;
		switch (kind) {
			case ArmKind.Staff when arms.Primed:
				// Cast with a full reservoir of mana.
				power += ArsenalRules.Overflow;
				arms.Overflowed = true;
				MagicCast.Overflow(player, velocity);
				break;
			case ArmKind.Tome when ++arms.Casts >= 4:
				arms.Casts = 0;
				arms.Echo = true;
				break;
			case ArmKind.Caster when arms.Rhythm > 0:
				arms.Rhythm = 0;
				arms.Free = true;
				new RingParticle(player.MountedCenter + velocity.SafeNormalize(Vector2.UnitX) * 30f, new Color(150, 255, 200), 3f, 26f, 14).Emit();
				break;
		}
		damage = (int)(damage * Math.Min(power, ArsenalRules.Cap));
		arms.Fired();
	}

	private static void Flash(Player player, Vector2 velocity, Color color) {
		Vector2 way = velocity.SafeNormalize(Vector2.UnitX), muzzle = player.MountedCenter + way * 30f;
		new GlowParticle(muzzle, Vector2.Zero, color, 0.9f, 10).Emit();
		new RingParticle(muzzle, color, 4f, 34f, 14).Emit();
		for (int i = 0; i < 8; i++)
			new SparkParticle(muzzle, way.RotatedByRandom(0.6f) * Main.rand.NextFloat(3f, 9f), color, 1f, 20, 0.92f).Emit();
	}
}
