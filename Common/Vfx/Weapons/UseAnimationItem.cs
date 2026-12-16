using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Arsenal;
using Wispbound.Common.Config;

namespace Wispbound.Common.Vfx.Weapons;

/// <summary>Gives each family of the game's weapons its own motion and flourish when used. Looks only, so it runs
/// for every player this screen can see. The mod's own weapons take the recoil, and its magic the flourish of its kind too.</summary>
public class UseAnimationItem : GlobalItem
{
	private const int Gap = 10;
	private static readonly ulong[] Last = new ulong[Main.maxPlayers + 1];

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && ArsenalRules.Covered(entity)
		&& !ArsenalRules.OldOnesArmy(entity)
		&& entity.damage > 0 && entity.useStyle != 0 && entity.pick == 0 && entity.axe == 0 && entity.hammer == 0;

	public override void UseStyle(Item item, Player player, Rectangle heldItemFrame) {
		if (!Effects.UseAnimations) return;
		ArmKind kind = ArsenalRules.Kind(item);
		// Held weapons are placed anew each frame, so moving them here never drifts.
		if (kind != ArmKind.None && item.useStyle == ItemUseStyleID.Shoot && !item.noUseGraphic) Recoil(player, kind);
		// Unsigned difference: still correct after the update counter restarts in a new world.
		if (item.ModItem != null && kind is not (ArmKind.Staff or ArmKind.Tome or ArmKind.Caster)) return;
		if (!player.ItemAnimationJustStarted || Main.GameUpdateCount - Last[player.whoAmI] < Gap) return;
		Last[player.whoAmI] = Main.GameUpdateCount;
		Vector2 aim = player.whoAmI == Main.myPlayer
			? (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction)
			: player.itemRotation.ToRotationVector2() * player.direction;
		Color color = ItemRarity.GetColor(item.rare);
		if (kind is not (ArmKind.None or ArmKind.Blade)) UseFlourish.Arm(kind, player, aim, color);
		else UseFlourish.Other(item, player, aim, color);
	}

	private static void Recoil(Player player, ArmKind kind) {
		float left = player.itemAnimation / (float)Math.Max(1, player.itemAnimationMax);
		// Pixels back and up at the instant of the shot; a negative push thrusts forward.
		(float push, float lift) = kind switch {
			ArmKind.Shotgun => (20f, 10f),
			ArmKind.Launcher => (24f, 6f),
			ArmKind.Gun => (12f, 6f),
			ArmKind.Auto => (6f, 2f),
			ArmKind.Bow => (14f, 0f),
			ArmKind.Staff => (-16f, 0f),
			ArmKind.Tome => (-6f, 8f),
			_ => (6f, 2f),
		};
		Vector2 aim = player.itemRotation.ToRotationVector2() * player.direction;
		player.itemLocation -= (aim * push + new Vector2(0f, lift * player.gravDir)) * left * left;
		if (kind == ArmKind.Auto) player.itemLocation += Main.rand.NextVector2Circular(1.5f, 1.5f);
	}
}
