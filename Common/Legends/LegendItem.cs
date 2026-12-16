using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Arsenal;
using Wispbound.Common.Swords;
using Wispbound.Content.Projectiles.Legends;

namespace Wispbound.Common.Legends;

// The part of each trick that lives on the weapon. Everything starts at the player or at an enemy already hit.
public class LegendItem : GlobalItem
{
	private const int Stars = 6, Bees = 6;

	public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
		lateInstantiation && entity.ModItem == null && LegendRules.Light(entity.type) != null;

	// The finisher of the combo, or a cut charged with the right button.
	private static bool Heavy(Player player) =>
		player.GetModPlayer<SwordPlayer>().Finishing || player.GetModPlayer<ArsenalPlayer>().Charged > 0f;

	public override void UseStyle(Item item, Player player, Rectangle heldItemFrame) {
		if (player.whoAmI != Main.myPlayer || !player.ItemAnimationJustStarted || !LegendRules.Is(item.type)) return;
		LegendPlayer legend = player.GetModPlayer<LegendPlayer>();
		var source = player.GetSource_ItemUse(item);
		int damage = player.GetWeaponDamage(item);
		if (item.type == ItemID.EnchantedSword && Heavy(player)) {
			for (int i = 0; i < 3; i++)
				if (!LegendEffect.Hovering(player, i))
					LegendEffect.Spawn(source, player, LegendEffect.Kind.Sword, player.Center, Vector2.Zero, damage * 2 / 3, i);
		}
		else if (item.type == ItemID.Starfury && player.GetModPlayer<ArsenalPlayer>().Charged > 0f) Rain(player, source, legend, damage);
		else if (item.type == ItemID.NightsEdge && legend.ThirdSwing()) {
			Vector2 aim = (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);
			SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.4f }, player.Center);
			LegendEffect.Spawn(source, player, LegendEffect.Kind.Shadow, player.MountedCenter + aim * 30f, aim * 13f, damage, legend.Shadows);
		}
	}

	private static void Rain(Player player, IEntitySource source, LegendPlayer legend, int damage) {
		if (legend.Marked < 0 || Main.npc[legend.Marked] is not { active: true } npc || npc.friendly || npc.Distance(player.Center) > 900f) return;
		for (int i = 0; i < Stars; i++) {
			Vector2 from = npc.Center + new Vector2(Main.rand.NextFloat(-140f, 140f), -520f - i * 45f);
			// The second value is the height below which a fallen star starts to collide.
			int index = Projectile.NewProjectile(source, from, (npc.Center - from).SafeNormalize(Vector2.UnitY) * 17f,
				ProjectileID.Starfury, damage / 2, 2f, player.whoAmI, 0f, npc.position.Y);
			if (index >= Main.maxProjectiles) continue;
			Main.projectile[index].GetGlobalProjectile<LegendShot>().Weapon = ItemID.Starfury;
			Main.projectile[index].netUpdate = true;
		}
	}

	public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		if (!LegendRules.Is(item.type)) return;
		LegendPlayer legend = player.GetModPlayer<LegendPlayer>();
		legend.Hit(target);
		var source = player.GetSource_ItemUse(item);
		if (item.type == ItemID.Starfury) legend.Marked = target.whoAmI;
		else if (item.type == ItemID.FieryGreatsword && Heavy(player))
			LegendEffect.Spawn(source, player, LegendEffect.Kind.Pillar, target.Bottom, Vector2.Zero, damageDone / 2, 0);
		else if (item.type == ItemID.BladeofGrass && legend.Third(target))
			Projectile.NewProjectile(source, target.Center, Vector2.Zero, ProjectileID.SporeCloud, damageDone / 2, 0f, player.whoAmI);
	}

	public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (!LegendRules.Is(item.type)) return true;
		ArsenalPlayer arms = player.GetModPlayer<ArsenalPlayer>();
		int rounds = ArsenalRules.Magazine(ArsenalRules.Live(item), item).Rounds;
		bool charged = arms.Released, last = rounds > 0 && arms.Spent == rounds;
		Vector2 aim = velocity.SafeNormalize(Vector2.UnitX * player.direction);
		switch (item.type) {
			case ItemID.BeesKnees when charged:
				for (int i = 0; i < Bees; i++)
					Projectile.NewProjectile(source, player.MountedCenter, aim.RotatedByRandom(0.9f) * Main.rand.NextFloat(4f, 7f),
						ProjectileID.Bee, damage / 4, 0f, player.whoAmI);
				break;
			case ItemID.PhoenixBlaster when last:
				SoundEngine.PlaySound(SoundID.Item45, position);
				Projectile.NewProjectile(source, position, aim * 14f, ProjectileID.DD2PhoenixBowShot, damage * 2, knockback, player.whoAmI);
				break;
			case ItemID.Boomstick when last:
				Blast(player, aim);
				break;
			case ItemID.WaterBolt when charged:
				for (int side = -1; side <= 1; side += 2)
					Projectile.NewProjectile(source, position, velocity.RotatedBy(side * 0.22f), type, damage * 2 / 3, knockback, player.whoAmI);
				break;
		}
		return true;
	}

	// Both barrels' worth: the shooter is thrown back and whatever stands close in front catches fire.
	private static void Blast(Player player, Vector2 aim) {
		player.velocity -= aim * 8f;
		SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.8f }, player.Center);
		foreach (NPC npc in Main.ActiveNPCs)
			if (!npc.friendly && npc.Distance(player.Center) < 190f && Vector2.Dot(aim, (npc.Center - player.Center).SafeNormalize(Vector2.Zero)) > 0.6f)
				npc.AddBuff(BuffID.OnFire3, 240);
		for (int i = 0; i < 36; i++)
			Dust.NewDustPerfect(player.MountedCenter + aim * 24f, i % 3 == 0 ? DustID.Smoke : DustID.Torch,
				aim.RotatedByRandom(0.6f) * Main.rand.NextFloat(3f, 13f), 60, default, 2f).noGravity = true;
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (LegendRules.Is(item.type))
			tooltips.Add(new TooltipLine(Mod, "Legend", Language.GetTextValue("Mods.Wispbound.Legends." + ItemID.Search.GetName(item.type))));
	}
}
