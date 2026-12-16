using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Config;

namespace Wispbound.Common.Spears;

/// <summary>A spear rewards reach: the point hits hard, the shaft a little less, and every third point goes through armour.</summary>
public class SpearStrike : GlobalProjectile
{
	private const float Point = 1.35f, Shaft = 0.85f, Lunge = 1.5f;

	private bool tip;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
		lateInstantiation && entity.ModProjectile == null && entity.aiStyle == ProjAIStyleID.Spear;

	public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
		tip = false;
		if (!WispboundWorldConfig.Now.Spears) return;
		Player player = Main.player[projectile.owner];
		SpearPlayer spear = player.GetModPlayer<SpearPlayer>();
		// The point is the far end of the thrust: whatever hugs the holder only meets the shaft.
		float reach = Vector2.Distance(player.MountedCenter, projectile.Center);
		float near = Vector2.Distance(player.MountedCenter, Vector2.Clamp(player.MountedCenter, target.TopLeft, target.BottomRight));
		tip = near >= Math.Max(48f, reach * 0.7f);
		modifiers.SourceDamage *= tip ? Point : Shaft;
		if (spear.Lunging > 0) modifiers.SourceDamage *= Lunge;
		if (tip && spear.Tips >= 2) {
			modifiers.DefenseEffectiveness *= 0f;
			modifiers.Knockback *= 2f;
		}
	}

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (!tip) return;
		SpearPlayer spear = Main.player[projectile.owner].GetModPlayer<SpearPlayer>();
		bool pierce = spear.Tips >= 2;
		spear.Tips = pierce ? 0 : spear.Tips + 1;
		Vector2 way = projectile.velocity.SafeNormalize(Vector2.UnitX);
		new RingParticle(projectile.Center, pierce ? Color.White : new Color(255, 215, 110), 4f, pierce ? 70f : 30f, 14).Emit();
		for (int i = 0; i < (pierce ? 16 : 6); i++)
			new SparkParticle(projectile.Center, way.RotatedByRandom(pierce ? 0.35f : 0.9f) * Main.rand.NextFloat(3f, pierce ? 14f : 6f), new Color(255, 230, 160), 1f, 20, 0.9f).Emit();
		if (pierce) SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.5f, Pitch = 0.5f }, projectile.Center);
	}
}

public class SpearItem : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
		lateInstantiation && SpearRules.Is(entity);

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (WispboundWorldConfig.Now.Spears) tooltips.Add(new TooltipLine(Mod, "Spear", Language.GetTextValue("Mods.Wispbound.Arsenal.Spear")));
	}
}
