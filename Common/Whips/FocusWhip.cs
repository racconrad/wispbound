using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Config;
using Wispbound.Common.Arsenal;

namespace Wispbound.Common.Whips;

/// <summary>Whips gain a second strike on the right button: one enemy, harder, marked for the minions.
/// The ordinary lash keeps sweeping through many and leaves its element on each.</summary>
public class FocusWhipItem : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
		lateInstantiation && ArsenalRules.Covered(entity) && entity.shoot > ProjectileID.None && ProjectileID.Sets.IsAWhip[entity.shoot];

	public override bool AltFunctionUse(Item item, Player player) => WispboundWorldConfig.Now.Whips;

	// Holding the button keeps lashing, as it does with the left one.
	public override void SetDefaults(Item item) => ItemID.Sets.ItemsThatAllowRepeatedRightClick[item.type] = true;

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (WispboundWorldConfig.Now.Whips) tooltips.Add(new TooltipLine(Mod, "FocusWhip", Language.GetTextValue("Mods.Wispbound.Arsenal.Whip")));
	}
}

public class FocusWhipProjectile : GlobalProjectile
{
	private const float Power = 1.35f;

	private bool focused;
	private int only = -1;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
		lateInstantiation && ProjectileID.Sets.IsAWhip[entity.type];

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (source is not EntitySource_ItemUse use || !ArsenalRules.Covered(use.Item) || use.Player.altFunctionUse != 2) return;
		focused = true;
		projectile.damage = (int)(projectile.damage * Power);
	}

	public override bool? CanHitNPC(Projectile projectile, NPC target) => focused && only >= 0 && target.whoAmI != only ? false : null;

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (!focused) {
			if (!WispboundWorldConfig.Now.Whips) return;
			if (Element(projectile.type) is var element and > 0) target.AddBuff(element, 180);
			return;
		}
		only = target.whoAmI;
		target.AddBuff(ModContent.BuffType<FocusMarkBuff>(), 300);
		new RingParticle(target.Center, new Color(255, 225, 120), 40f, 8f, 18).Emit();
		new GlowParticle(target.Center, Vector2.Zero, Color.White, 1.4f, 12).Emit();
	}

	private static int Element(int whip) => whip switch {
		ProjectileID.BlandWhip => BuffID.Slow,
		ProjectileID.ThornWhip => BuffID.Poisoned,
		ProjectileID.BoneWhip => BuffID.Bleeding,
		ProjectileID.FireWhip => BuffID.OnFire3,
		ProjectileID.CoolWhip => BuffID.Frostburn2,
		ProjectileID.SwordWhip => BuffID.Midas,
		ProjectileID.ScytheWhip => BuffID.ShadowFlame,
		ProjectileID.MaceWhip => BuffID.Ichor,
		ProjectileID.RainbowWhip => BuffID.Confused,
		_ => 0,
	};

	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter) => bitWriter.WriteBit(focused);

	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader) => focused = bitReader.ReadBit();
}

public class FocusMarkBuff : ModBuff
{
	public override string Texture => "Terraria/Images/Buff_" + BuffID.SwordWhipNPCDebuff;

	public override void SetStaticDefaults() => Main.debuff[Type] = true;
}

public class FocusMarkNPC : GlobalNPC
{
	private const float Bonus = 1.12f;

	public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
		bool summoned = projectile.minion || projectile.sentry || ProjectileID.Sets.MinionShot[projectile.type]
			|| ProjectileID.Sets.SentryShot[projectile.type];
		if (summoned && npc.HasBuff<FocusMarkBuff>()) modifiers.FinalDamage *= Bonus;
	}
}
