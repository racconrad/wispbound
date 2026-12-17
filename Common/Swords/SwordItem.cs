using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Arsenal;
using Wispbound.Common.Config;

namespace Wispbound.Common.Swords;

/// <summary>Swords fight in threes, and the start of every cut turns small shots aside.</summary>
public class SwordItem : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && SwordRules.IsSword(entity);

	private static bool On => WispboundWorldConfig.Now.Swords;

	// The game calls this before it times the swing, so the speed below already knows which cut this is.
	public override void UseAnimation(Item item, Player player) {
		if (!On) return;
		SwordPlayer combo = player.GetModPlayer<SwordPlayer>();
		combo.Swing(item);
		if (!Main.dedServ && combo.Finishing) SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.1f, Volume = 0.7f }, player.Center);
	}

	public override float UseSpeedMultiplier(Item item, Player player) =>
		!On ? 1f : 1f / (player.GetModPlayer<SwordPlayer>().Finishing ? SwordRules.FinisherTime : SwordRules.CutTime);

	public override void UseItemHitbox(Item item, Player player, ref Rectangle hitbox, ref bool noHitbox) {
		if (!On) return;
		if (player.GetModPlayer<ArsenalPlayer>().Charged > 0f) hitbox.Inflate(32, 32);
		else if (player.GetModPlayer<SwordPlayer>().Finishing) hitbox.Inflate(16, 16);
	}

	public override void ModifyHitNPC(Item item, Player player, NPC target, ref NPC.HitModifiers modifiers) {
		SwordPlayer combo = player.GetModPlayer<SwordPlayer>();
		if (On && combo.Finishing) modifiers.SourceDamage *= 1f + combo.Bonus;
	}

	// An arc sword's finisher strikes through what it throws.
	public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) {
		SwordPlayer combo = player.GetModPlayer<SwordPlayer>();
		if (On && SwordRules.Arc(item) && combo.Finishing) damage = (int)(damage * (1f + combo.Bonus));
	}

	// Only the first third of the swing parries.
	public override void MeleeEffects(Item item, Player player, Rectangle hitbox) {
		if (On && player.whoAmI == Main.myPlayer && player.itemAnimation > player.itemAnimationMax * 2 / 3) SwordDeflect.Sweep(hitbox);
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (On) tooltips.Add(new TooltipLine(Mod, "SwordCombo", Language.GetTextValue("Mods.Wispbound.Swords.Combo")));
	}
}
