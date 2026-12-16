using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance;
using Wispbound.Common.Systems;

namespace Wispbound.Content.Items.Crystals
{
	// Four gear slots, one per role. They stay out of the vanilla accessory column (IsHidden skips only the drawing, the
	// effects still run) and are drawn by CrystalPanel instead.
	public abstract class CrystalSlot : ModAccessorySlot
	{
		protected abstract GearRole Role { get; }

		public override string FunctionalBackgroundTexture => "Terraria/Images/Inventory_Back8";
		public override bool DrawVanitySlot => false;
		public override bool DrawDyeSlot => false;

		public override bool IsHidden() => true;
		public override bool IsEnabled() => CrystalSlots.Unlocked(Player, Role);
		public override void BackgroundDrawColor(AccessorySlotType context, ref Color color) => color = Color.Transparent;

		public override bool CanAcceptItem(Item checkItem, AccessorySlotType context) =>
			context == AccessorySlotType.FunctionalSlot && IsEnabled() && CrystalSlots.RoleOf(checkItem) == Role;

		public override bool ModifyDefaultSwapSlot(Item item, int accSlotToSwapTo) =>
			CrystalSlots.RoleOf(item) == Role && FunctionalItem.IsAir;
	}

	public class CrystalSlot1 : CrystalSlot { protected override GearRole Role => GearRole.Form; }
	public class CrystalSlot2 : CrystalSlot { protected override GearRole Role => GearRole.Lens; }
	public class CrystalSlot3 : CrystalSlot { protected override GearRole Role => GearRole.Sigil; }
	public class CrystalSlot4 : CrystalSlot { protected override GearRole Role => GearRole.Shard; }

	public static class CrystalSlots
	{
		// The one unlock table, per world. Every slot needs the Guide's gift (GearGiftPlayer, the Form slot needs nothing else);
		// the rest also need a boss flag. The panel shows a slot only once it is open. A fifth gate (Lunatic Cultist) is one more row:
		// (role, () => NPC.downedAncientCultist).
		private static readonly (GearRole Role, Func<bool> Open)[] Unlocks = {
			(GearRole.Form, () => true),
			(GearRole.Lens, () => Main.hardMode),
			(GearRole.Sigil, () => DownedBossSystem.downedHollowSovereign),
			// The first boss shard drops from the Eye, so the slot opens with it.
			(GearRole.Shard, () => NPC.downedBoss1),
		};

		public static bool Unlocked(Player player, GearRole role) => GearGiftPlayer.Has(player) && Array.Find(Unlocks, u => u.Role == role).Open();

		public static GearRole? RoleOf(Item item) => item.ModItem switch { GearItem gear => gear.Role, ShardItem => GearRole.Shard, _ => null };

		public static int TypeFor(GearRole role) => role switch {
			GearRole.Form => ModContent.GetInstance<CrystalSlot1>().Type,
			GearRole.Lens => ModContent.GetInstance<CrystalSlot2>().Type,
			GearRole.Shard => ModContent.GetInstance<CrystalSlot4>().Type,
			_ => ModContent.GetInstance<CrystalSlot3>().Type
		};
	}
}
