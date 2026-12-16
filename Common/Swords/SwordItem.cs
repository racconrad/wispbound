using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Config;

namespace Wispbound.Common.Swords;

/// <summary>Swords fight in threes, and the start of every cut turns small shots aside.</summary>
public class SwordItem : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && SwordRules.IsSword(entity);

	private static bool On => WispboundWorldConfig.Now.Swords;

	public override void UseAnimation(Item item, Player player) {
		if (!On) return;
		SwordPlayer combo = player.GetModPlayer<SwordPlayer>();
		combo.Swing(item);
		if (Main.dedServ || !Effects.Weapons) return;
		Color color = ItemRarity.GetColor(item.rare);
		float reach = item.Size.Length() * player.GetAdjustedItemScale(item) + 6f;
		if (!combo.Finishing) {
			SlashParticle.Spawn(player, color, reach, 10, 1);
			return;
		}
		SlashParticle.Spawn(player, color, reach + 16f, 18, 3);
		SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.1f, Volume = 0.7f }, player.Center);
		for (int i = 0; i < 14; i++)
			new SparkParticle(player.MountedCenter + new Vector2(player.direction * reach, Main.rand.NextFloat(-30f, 30f)),
				new Vector2(player.direction * Main.rand.NextFloat(2f, 8f), Main.rand.NextFloat(-3f, 3f)), color, 1f, 22, 0.93f).Emit();
	}

	public override void UseItemHitbox(Item item, Player player, ref Rectangle hitbox, ref bool noHitbox) {
		if (On && player.GetModPlayer<SwordPlayer>().Finishing) hitbox.Inflate(16, 16);
	}

	public override void ModifyHitNPC(Item item, Player player, NPC target, ref NPC.HitModifiers modifiers) {
		SwordPlayer combo = player.GetModPlayer<SwordPlayer>();
		if (On && combo.Finishing) modifiers.SourceDamage *= 1f + combo.Bonus;
	}

	// Only the first third of the swing parries.
	public override void MeleeEffects(Item item, Player player, Rectangle hitbox) {
		if (On && player.whoAmI == Main.myPlayer && player.itemAnimation > player.itemAnimationMax * 2 / 3) SwordDeflect.Sweep(hitbox);
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (On) tooltips.Add(new TooltipLine(Mod, "SwordCombo", Language.GetTextValue("Mods.Wispbound.Swords.Combo")));
	}
}
