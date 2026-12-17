using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Gems;
using Wispbound.Content.Items.Weapons.Gems;

namespace Wispbound.Common.Arsenal;

internal enum ArmKind { None, Bow, Repeater, Gun, Shotgun, Auto, Launcher, Flamer, Staff, Tome, Caster, Charger }

// Which weapons of the game and of this mod get which extra, and what each is worth.
// Holding the fire button always works as in the base game; the right button only draws a bow or reloads early.
internal static class ArsenalRules
{
	// Heat counts ticks of sustained fire. A rhythm cast is free for this long after a hit.
	public const int Perfect = 12, WidePerfect = 18, Heat = 600, Overheat = 45, RhythmWindow = 60, PointBlankReach = 160, EchoMana = 5;
	public const float HeatBonus = 0.15f, SpinBonus = 0.08f, LastBolt = 0.4f, FirstRocket = 0.25f, PointBlank = 0.15f;
	public const float BowDraw = 0.5f, Overflow = 0.3f, Echo = 0.6f, ManaFull = 0.9f, FlowerFull = 0.8f, Warmed = 0.75f, BoxReload = 0.75f, Cap = 1.6f;

	// Weapons whose own behaviour must stay as the game made it: bursts, channels, barrages and spreads.
	private static readonly HashSet<int> Vanilla = [
		ItemID.Tsunami, ItemID.Phantasm, ItemID.FireworksLauncher, ItemID.Celeb2, ItemID.ClockworkAssaultRifle,
		ItemID.VortexBeater, ItemID.PiranhaGun, ItemID.Toxikarp, ItemID.LastPrism, ItemID.ChargedBlasterCannon,
	];

	// Other mods' weapons are left as their authors made them.
	public static bool Covered(Item item) => item.ModItem == null || item.ModItem.Mod is Wispbound;

	public static ArmKind Kind(Item item) {
		if (!Covered(item) || OldOnesArmy(item) || Vanilla.Contains(item.type) || item.damage <= 0 || item.consumable || item.channel) return ArmKind.None;
		if (item.shoot <= ProjectileID.None) return ArmKind.None;
		if (item.CountsAsClass(DamageClass.Magic)) return Magic(item);
		if (!item.CountsAsClass(DamageClass.Ranged)) return ArmKind.None;
		if (item.useAmmo == AmmoID.Arrow || item.useAmmo == AmmoID.Stake)
			return Repeats(item.type) ? ArmKind.Repeater : ArmKind.Bow;
		if (item.useAmmo == AmmoID.Gel) return ArmKind.Flamer;
		if (item.useAmmo == AmmoID.Rocket) return ArmKind.Launcher;
		if (item.useAmmo != AmmoID.Bullet) return item.ModItem != null ? ArmKind.Charger : ArmKind.None;
		if (item.type is ItemID.Boomstick or ItemID.Shotgun or ItemID.OnyxBlaster or ItemID.TacticalShotgun
			or ItemID.QuadBarrelShotgun or ItemID.Xenopopper) return ArmKind.Shotgun;
		return item.useTime <= 9 ? ArmKind.Auto : ArmKind.Gun;
	}

	// The kind, unless the host switched that part off.
	public static ArmKind Live(Item item) {
		ArmKind kind = Kind(item);
		bool enabled = kind is ArmKind.Staff or ArmKind.Tome or ArmKind.Caster ? WispboundWorldConfig.Now.Magic : WispboundWorldConfig.Now.Ranged;
		return enabled ? kind : ArmKind.None;
	}

	// The Old One's Army staves stay exactly as the game made them.
	public static bool OldOnesArmy(Item item) => item.DD2Summon
		|| item.type is ItemID.MonkStaffT1 or ItemID.MonkStaffT2 or ItemID.MonkStaffT3 or ItemID.ApprenticeStaffT3 or ItemID.BookStaff;

	private static bool Repeats(int type) => type is ItemID.CobaltRepeater or ItemID.PalladiumRepeater or ItemID.MythrilRepeater
		or ItemID.OrichalcumRepeater or ItemID.AdamantiteRepeater or ItemID.TitaniumRepeater or ItemID.HallowedRepeater
		or ItemID.ChlorophyteShotbow or ItemID.StakeLauncher;

	private static ArmKind Magic(Item item) {
		if (item.mana <= 0) return ArmKind.None;
		// The gem staves have a trick of their own.
		if (GemTraits.StaffOf(item.type) >= 0 || item.ModItem is GemStaffBase) return ArmKind.None;
		if (Item.staff[item.type]) return ArmKind.Staff;
		if (item.type is ItemID.WaterBolt or ItemID.BookofSkulls or ItemID.DemonScythe or ItemID.CrystalStorm or ItemID.CursedFlames
			or ItemID.GoldenShower or ItemID.MagnetSphere or ItemID.RazorbladeTyphoon or ItemID.LunarFlareBook) return ArmKind.Tome;
		return item.useStyle == ItemUseStyleID.Shoot || item.ModItem != null ? ArmKind.Caster : ArmKind.None;
	}

	public static bool Draws(ArmKind kind) => kind == ArmKind.Bow;

	public static bool Heats(ArmKind kind) => kind is ArmKind.Auto or ArmKind.Flamer;

	// Shots before the weapon reloads by itself, and how long that takes.
	public static (int Rounds, int Reload) Magazine(ArmKind kind, Item item) => kind switch {
		ArmKind.Gun => ArsenalScale.Magazine(item.useTime, 200, 4, 20, 45, 12),
		ArmKind.Repeater => ArsenalScale.Magazine(item.useTime, 200, 5, 14, 40, 8),
		ArmKind.Shotgun => ArsenalScale.Magazine(item.useTime, 240, 2, 10, 60, 6),
		ArmKind.Launcher => ArsenalScale.Magazine(item.useTime, 120, 2, 8, 75, 4),
		ArmKind.Charger => ArsenalScale.Magazine(item.useTime, 180, 4, 12, 45, 6),
		// Bows and magic have none, autos and flamers heat up instead.
		_ => (0, 0),
	};

	public static int DrawTime(Item item) => ArsenalScale.Charge(item.useTime);
}
