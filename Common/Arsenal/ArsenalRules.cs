using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Arsenal;

internal enum ArmKind { None, Bow, Repeater, Gun, Shotgun, Auto, Launcher, Flamer, Staff, Tome, Caster }

// Which of the game's ranged and magic weapons get which extra, and what each is worth.
// All of it works by holding the fire button; the right button only ever adds something.
internal static class ArsenalRules
{
	public const int Draw = 45, Perfect = 12, Heat = 100, PointBlankReach = 160;
	public const float HeatBonus = 0.15f, SpinBonus = 0.08f, FourthCast = 0.4f, LastBolt = 0.4f, FirstRocket = 0.25f, PointBlank = 0.15f, Edge = 1.05f;

	public static ArmKind Kind(Item item) {
		if (OldOnesArmy(item) || item.ModItem != null || item.damage <= 0 || item.consumable || item.channel || item.shoot <= ProjectileID.None) return ArmKind.None;
		if (item.CountsAsClass(DamageClass.Magic)) return Magic(item);
		if (!item.CountsAsClass(DamageClass.Ranged)) return ArmKind.None;
		if (item.useAmmo == AmmoID.Arrow || item.useAmmo == AmmoID.Stake)
			return Repeats(item.type) ? ArmKind.Repeater : ArmKind.Bow;
		if (item.useAmmo == AmmoID.Gel) return ArmKind.Flamer;
		if (item.useAmmo == AmmoID.Rocket) return ArmKind.Launcher;
		if (item.useAmmo != AmmoID.Bullet) return ArmKind.None;
		if (item.type is ItemID.Boomstick or ItemID.Shotgun or ItemID.OnyxBlaster or ItemID.TacticalShotgun
			or ItemID.QuadBarrelShotgun or ItemID.Xenopopper) return ArmKind.Shotgun;
		return item.useTime <= 9 ? ArmKind.Auto : ArmKind.Gun;
	}

	// The kind, unless the host switched that half off.
	public static ArmKind Live(Item item) {
		ArmKind kind = Kind(item);
		bool magic = kind is ArmKind.Staff or ArmKind.Tome or ArmKind.Caster;
		return (magic ? WispboundWorldConfig.Now.Magic : WispboundWorldConfig.Now.Ranged) ? kind : ArmKind.None;
	}

	// The Old One's Army staves stay exactly as the game made them.
	public static bool OldOnesArmy(Item item) => item.DD2Summon
		|| item.type is ItemID.MonkStaffT1 or ItemID.MonkStaffT2 or ItemID.MonkStaffT3 or ItemID.ApprenticeStaffT3 or ItemID.BookStaff;

	private static bool Repeats(int type) => type is ItemID.CobaltRepeater or ItemID.PalladiumRepeater or ItemID.MythrilRepeater
		or ItemID.OrichalcumRepeater or ItemID.AdamantiteRepeater or ItemID.TitaniumRepeater or ItemID.HallowedRepeater
		or ItemID.ChlorophyteShotbow or ItemID.StakeLauncher;

	private static ArmKind Magic(Item item) {
		if (item.mana <= 0) return ArmKind.None;
		if (Item.staff[item.type]) return ArmKind.Staff;
		if (item.type is ItemID.WaterBolt or ItemID.BookofSkulls or ItemID.DemonScythe or ItemID.CrystalStorm or ItemID.CursedFlames
			or ItemID.GoldenShower or ItemID.MagnetSphere or ItemID.RazorbladeTyphoon or ItemID.LunarFlareBook) return ArmKind.Tome;
		return item.useStyle == ItemUseStyleID.Shoot ? ArmKind.Caster : ArmKind.None;
	}

	// How much longer a use takes. Whatever is slowed is paid back in damage, so the class loses nothing.
	public static float Slow(ArmKind kind) => kind switch { ArmKind.Bow => 1.15f, ArmKind.Staff => 1.2f, ArmKind.Tome => 1.3f, _ => 1f };

	public static bool Draws(ArmKind kind) => kind is ArmKind.Bow or ArmKind.Staff;

	public static bool Heats(ArmKind kind) => kind is ArmKind.Auto or ArmKind.Flamer or ArmKind.Caster;

	// Shots before the weapon reloads by itself, and how long that takes.
	public static (int Rounds, int Reload) Magazine(ArmKind kind) => kind switch {
		ArmKind.Gun => (12, 45),
		ArmKind.Repeater => (8, 40),
		ArmKind.Shotgun => (6, 60),
		ArmKind.Launcher => (4, 75),
		ArmKind.Auto => (50, 80),
		_ => (0, 0),
	};

	// What the time spent preparing would have dealt is given back, plus a little.
	public static float Repay(int shots, int useTime, int waited) => Edge * (shots * useTime + waited) / (float)(shots * useTime);
}
