using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Arsenal;

public class ArsenalItem : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && ArsenalRules.Kind(entity) != ArmKind.None;

	// Holding fire through a reload simply resumes when it ends.
	public override bool CanUseItem(Item item, Player player) {
		if (player.whoAmI != Main.myPlayer) return true;
		int rounds = ArsenalRules.Magazine(ArsenalRules.Live(item), item).Rounds;
		ArsenalPlayer arms = player.GetModPlayer<ArsenalPlayer>();
		return rounds == 0 || (arms.Reloading == 0 && arms.Spent < rounds);
	}

	// Bows, staves and tomes are a touch slower; autofire is untouched.
	public override float UseSpeedMultiplier(Item item, Player player) => 1f / ArsenalRules.Slow(ArsenalRules.Live(item));

	public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage) {
		ArsenalPlayer arms = player.GetModPlayer<ArsenalPlayer>();
		if (arms.Charged > 0f && item == player.HeldItem) damage *= arms.Charged;
	}

	public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) {
		ArsenalPlayer arms = player.GetModPlayer<ArsenalPlayer>();
		ArmKind kind = ArsenalRules.Live(item);
		if (kind == ArmKind.None) return;
		// What the slower use costs comes back here, so the ammunition's share is paid too.
		(int rounds, int reload) = ArsenalRules.Magazine(kind, item);
		float slow = ArsenalRules.Slow(kind), power = slow > 1f ? slow * (rounds > 0 ? 1f : ArsenalRules.Edge) : 1f;
		if (arms.Release > 0f) {
			power *= arms.Release;
			velocity *= 1.25f;
			knockback *= 1.3f;
			Flash(player, velocity, new Color(255, 230, 150));
			arms.Release = 0f;
		}
		if (rounds > 0) {
			power *= ArsenalRules.Repay(rounds, (int)(item.useTime * slow), reload);
			bool first = kind == ArmKind.Launcher && arms.Spent == 0, last = kind == ArmKind.Repeater && arms.Spent == rounds - 1;
			if (first) power *= 1f + ArsenalRules.FirstRocket;
			if (last) power *= 1f + ArsenalRules.LastBolt;
			if (first || last) Flash(player, velocity, new Color(255, 160, 80));
			arms.Spent++;
		}
		float heat = kind == ArmKind.Auto ? ArsenalRules.SpinBonus : ArsenalRules.Heats(kind) ? ArsenalRules.HeatBonus : 0f;
		power *= 1f + heat * arms.Heat / ArsenalRules.Heat;
		if (kind == ArmKind.Tome && ++arms.Casts >= 4) {
			arms.Casts = 0;
			power *= 1f + ArsenalRules.FourthCast;
			Flash(player, velocity, new Color(180, 150, 255));
		}
		damage = (int)(damage * power);
		arms.Fired();
	}

	private static void Flash(Player player, Vector2 velocity, Color color) {
		Vector2 way = velocity.SafeNormalize(Vector2.UnitX), muzzle = player.MountedCenter + way * 30f;
		new GlowParticle(muzzle, Vector2.Zero, color, 0.9f, 10).Emit();
		new RingParticle(muzzle, color, 4f, 34f, 14).Emit();
		for (int i = 0; i < 8; i++)
			new SparkParticle(muzzle, way.RotatedByRandom(0.6f) * Main.rand.NextFloat(3f, 9f), color, 1f, 20, 0.92f).Emit();
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		ArmKind kind = ArsenalRules.Live(item);
		if (kind != ArmKind.None) tooltips.Add(new TooltipLine(Mod, "Arsenal", Language.GetTextValue("Mods.Wispbound.Arsenal." + kind)));
	}
}
