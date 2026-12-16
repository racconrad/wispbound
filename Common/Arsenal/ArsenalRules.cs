using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Swords;
using Wispbound.Content.Items.Weapons.Storm;
using Wispbound.Content.Items.Weapons.Veil;

namespace Wispbound.Common.Arsenal;

internal enum ArmKind { None, Bow, Repeater, Gun, Shotgun, Auto, Launcher, Flamer, Staff, Tome, Caster, Blade, Charger }

// Which weapons of the game and of this mod get which extra, and what each is worth.
// All of it works by holding the fire button; the right button only ever adds something.
internal static class ArsenalRules
{
	public const int Perfect = 12, Heat = 100, PointBlankReach = 160;
	public const float HeatBonus = 0.15f, SpinBonus = 0.08f, FourthCast = 0.4f, LastBolt = 0.4f, FirstRocket = 0.25f, PointBlank = 0.15f, Edge = 1.05f;

	// Other mods' weapons are left as their authors made them.
	public static bool Covered(Item item) => item.ModItem == null || item.ModItem.Mod is Wispbound;

	public static ArmKind Kind(Item item) {
		if (!Covered(item) || OldOnesArmy(item) || item.damage <= 0 || item.consumable || item.channel) return ArmKind.None;
		if (IsBlade(item)) return ArmKind.Blade;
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

	// Whips count as melee too, and the two weapons with a right button of their own keep it.
	private static bool IsBlade(Item item) => item.ModItem == null ? SwordRules.IsSword(item)
		: item.CountsAsClass(DamageClass.Melee) && item.pick == 0 && item.axe == 0 && item.hammer == 0
			&& !(item.shoot > ProjectileID.None && ProjectileID.Sets.IsAWhip[item.shoot])
			&& item.ModItem is not (KamaitachiSickle or KarakasaParasol);

	// The kind, unless the host switched that part off.
	public static ArmKind Live(Item item) {
		ArmKind kind = Kind(item);
		bool enabled = kind switch {
			ArmKind.Staff or ArmKind.Tome or ArmKind.Caster => WispboundWorldConfig.Now.Magic,
			ArmKind.Blade => WispboundWorldConfig.Now.Swords,
			_ => WispboundWorldConfig.Now.Ranged,
		};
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
		if (Item.staff[item.type]) return ArmKind.Staff;
		if (item.type is ItemID.WaterBolt or ItemID.BookofSkulls or ItemID.DemonScythe or ItemID.CrystalStorm or ItemID.CursedFlames
			or ItemID.GoldenShower or ItemID.MagnetSphere or ItemID.RazorbladeTyphoon or ItemID.LunarFlareBook) return ArmKind.Tome;
		return item.useStyle == ItemUseStyleID.Shoot || item.ModItem != null ? ArmKind.Caster : ArmKind.None;
	}

	// How much longer a use takes. Whatever is slowed is paid back in damage, so the class loses nothing.
	public static float Slow(ArmKind kind) => kind switch {
		ArmKind.Bow => 1.35f, ArmKind.Staff => 1.4f, ArmKind.Tome => 1.5f, ArmKind.Shotgun or ArmKind.Launcher or ArmKind.Caster => 1.25f, _ => 1f,
	};

	public static bool Draws(ArmKind kind) =>
		kind is ArmKind.Bow or ArmKind.Staff or ArmKind.Tome or ArmKind.Caster or ArmKind.Blade or ArmKind.Charger;

	public static bool Heats(ArmKind kind) => kind is ArmKind.Auto or ArmKind.Flamer or ArmKind.Caster;

	// Shots before the weapon reloads by itself, and how long that takes.
	public static (int Rounds, int Reload) Magazine(ArmKind kind, Item item) => kind switch {
		ArmKind.Gun => ArsenalScale.Magazine(item.useTime, 200, 4, 20, 45, 12),
		ArmKind.Repeater => ArsenalScale.Magazine(item.useTime, 200, 5, 14, 40, 8),
		ArmKind.Shotgun => ArsenalScale.Magazine(item.useTime, 240, 2, 10, 60, 6),
		ArmKind.Launcher => ArsenalScale.Magazine(item.useTime, 120, 2, 8, 75, 4),
		ArmKind.Auto => ArsenalScale.Magazine(item.useTime, 400, 25, 100, 80, 50),
		// Magic has no magazine: mana already limits it.
		ArmKind.Bow => ArsenalScale.Magazine(item.useTime, 300, 5, 16, 40, 10),
		ArmKind.Charger => ArsenalScale.Magazine(item.useTime, 180, 4, 12, 45, 6),
		ArmKind.Flamer => ArsenalScale.Magazine(item.useTime, 480, 40, 120, 90, 80),
		_ => (0, 0),
	};

	// How long the right button takes to fill. A blade is timed by its swing.
	public static int ChargeTime(Item item) => ArsenalScale.Charge(Kind(item) == ArmKind.Blade ? item.useAnimation : item.useTime);

	// What the time spent preparing would have dealt is given back, plus a little.
	public static float Repay(int shots, int useTime, int waited) => Edge * (shots * useTime + waited) / (float)(shots * useTime);
}
