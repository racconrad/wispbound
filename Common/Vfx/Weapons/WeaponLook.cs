using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Weapons;

internal enum Cast { Arc, Cleave, Twin, Stab, Fan, Flash, Gather, Halo, Column, Notes, Puff, Orbit, Sigil, Drip }

internal enum Mote { Glow, Spark, Shard, Smoke, Ribbon, Bubble }

internal enum Hit { Burst, Cross, Ring, Implode, Rise, Fall, Splash, Cloud, Fork, Pillar, Bloom }

// Width 0 means the weapon leaves no trail.
internal sealed record WeaponLook(Color Primary, Color Secondary, Cast Cast, Mote Mote, Hit Hit,
	VfxTrails.TrailShape Trail, float Width);

// One composition per weapon, never shared.
internal static partial class WeaponLooks
{
	private static readonly Dictionary<string, WeaponLook> Items = new();
	private static readonly Dictionary<string, WeaponLook> Projectiles = new();

	static WeaponLooks() {
		AddForestAndRoot();
		AddBiomes();
		AddLate();
		AddGuardians();
		AddRelics();
	}

	public static WeaponLook For(Item item) =>
		item.ModItem?.Mod is Wispbound && Items.TryGetValue(item.ModItem.Name, out WeaponLook look) ? look : null;

	// The source item is only known to the owner, so other clients fall back to the projectile's name.
	public static WeaponLook For(Projectile p) {
		if (p.hostile || !p.friendly && !p.minion && !p.sentry) return null;
		if (p.TryGetGlobalProjectile(out ResonanceGlobalProjectile source) && source.SourceItemType > 0
			&& ItemLoader.GetItem(source.SourceItemType) is { } item && item.Mod is Wispbound
			&& Items.TryGetValue(item.Name, out WeaponLook look))
			return look;
		return p.ModProjectile != null && Projectiles.TryGetValue(p.ModProjectile.Name, out look) ? look : null;
	}

	private static Color Hex(uint rgb) => new((int)(rgb >> 16), (int)(rgb >> 8 & 0xff), (int)(rgb & 0xff));

	private static void Add(string item, uint primary, uint secondary, Cast cast, Mote mote, Hit hit,
		VfxTrails.TrailShape trail, float width, params string[] projectiles) {
		WeaponLook look = new(Hex(primary), Hex(secondary), cast, mote, hit, trail, width);
		Items[item] = look;
		foreach (string name in projectiles) Projectiles[name] = look;
	}
}
