using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Moon;

// A projectile remembers the weapon that fired it, and so do the projectiles it spawns.
public class MoonBlessedShot : GlobalProjectile
{
	public Item Weapon;

	public override bool InstancePerEntity => true;

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (source is EntitySource_ItemUse use) Weapon = use.Item;
		else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out MoonBlessedShot shot))
			Weapon = shot.Weapon;
	}
}

// Every class fills the tide the same way, by dealing blows and by taking them.
// A full tide waits until the wielder lets it go.
public class MoonTide : ModPlayer
{
	private const float SealBoost = 1.25f, HurtShare = 0.1f;
	private const int Hotbar = 10;

	private int wait;

	public override void PostUpdate() {
		if (wait > 0) wait--;
		Blessing held = MoonBlessing.Of(Player.HeldItem);
		if (held != Blessing.None && !Main.dedServ && !Player.dead && !Player.invis && Main.rand.NextBool(8))
			Mote(Player.Center + new Vector2(Main.rand.NextFloat(-18f, 18f), Main.rand.NextFloat(-14f, 22f)), held);
	}

	public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => Struck(item);

	public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
		if (proj.TryGetGlobalProjectile(out MoonBlessedShot shot)) Struck(shot.Weapon);
	}

	private void Struck(Item weapon) {
		if (wait > 0 || !Chargeable(weapon)) return;
		MoonBlessing blessing = weapon.GetGlobalItem<MoonBlessing>();
		// Slow weapons give more per blow, so speed does not decide who fills first.
		wait = Math.Clamp(weapon.useAnimation, 10, 60);
		Fill(blessing, wait / (60f * Cost(MoonStyles.Of(weapon), blessing.Kind)));
	}

	// Seconds of steady blows each moon asks for: the less it does, the sooner it returns.
	private static float Cost(MoonStyle style, Blessing kind) => style == MoonStyle.Foreign ? 6f : kind switch {
		Blessing.Impulse => 3f,
		Blessing.Guard => 4f,
		Blessing.Harvest or Blessing.Reverie or Blessing.Echo => 5f,
		_ => 6f
	};

	public override void OnHurt(Player.HurtInfo info) {
		Item weapon = Chargeable(Player.HeldItem) ? Player.HeldItem : null;
		for (int i = 0; i < Hotbar && weapon == null; i++)
			if (Chargeable(Player.inventory[i])) weapon = Player.inventory[i];
		if (weapon != null) Fill(weapon.GetGlobalItem<MoonBlessing>(), HurtShare);
	}

	private static bool Chargeable(Item item) =>
		item is { IsAir: false } && item.TryGetGlobalItem(out MoonBlessing b) && b.Kind != Blessing.None && b.Tide < 1f;

	private void Fill(MoonBlessing blessing, float share) {
		// A moon still at work gathers nothing, so no effect can be kept up for good.
		if (Player.GetModPlayer<MoonPowers>().Busy) return;
		blessing.Tide = Math.Min(1f, blessing.Tide + share * (Player.GetModPlayer<MoonPurchases>().Seal ? SealBoost : 1f));
		if (blessing.Tide < 1f) return;
		SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);
		CombatText.NewText(Player.getRect(), Tint(blessing.Kind), MoonBlessing.Name(blessing.Kind));
	}

	// The weapon in hand, or else the first full one on the hotbar, so a summoner need not swap staves.
	internal static Item Full(Player player) {
		if (IsFull(player.HeldItem)) return player.HeldItem;
		for (int i = 0; i < Hotbar; i++)
			if (IsFull(player.inventory[i])) return player.inventory[i];
		return null;
	}

	private static bool IsFull(Item item) =>
		item is { IsAir: false } && item.TryGetGlobalItem(out MoonBlessing b) && b.Kind != Blessing.None && b.Tide >= 1f;

	// Silver light, tinted by the moon that blessed the weapon.
	internal static Color Tint(Blessing kind) => Color.Lerp(new Color(190, 210, 255), Main.hslToRgb((int)kind / 8f, 0.7f, 0.7f), 0.45f);

	internal static void Mote(Vector2 at, Blessing kind) =>
		new SparkParticle(at, new Vector2(Main.rand.NextFloat(-0.2f, 0.2f), -Main.rand.NextFloat(0.4f, 1.1f)), Tint(kind), 0.7f, 30, 0.96f).Emit();
}
