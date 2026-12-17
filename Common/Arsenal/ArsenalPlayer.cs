using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Swords;
using Wispbound.Common.Vfx.Weapons;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Arsenal;

// Reloading happens on its own. The right button charges a blade, bow or spell; on a gun it reloads early.
public class ArsenalPlayer : ModPlayer
{
	internal int Drawn, Reloading, Heat, Casts;
	internal float Release;
	// A charged cut boosts the whole swing, blade and whatever it throws.
	internal float Charged;
	// True for the moment in which a charged use comes out.
	internal bool Released => releasing > 0;
	internal bool PerfectShot;
	// Per weapon, so swapping away and back is not a free reload.
	private Dictionary<int, int> spent;
	private int weapon, idle, releasing, otherReload;
	private bool heldRight;

	public override void Initialize() => spent = new Dictionary<int, int>();

	internal ArmKind Holding => ArsenalRules.Live(Player.HeldItem);

	internal int Spent {
		get => spent.GetValueOrDefault(Player.HeldItem.type);
		set => spent[Player.HeldItem.type] = value;
	}

	// Only for drawing: how long another player's weapon still takes.
	internal bool Loading => Reloading > 0 || otherReload > 0;

	internal void OtherReloads(int ticks) => otherReload = ticks;

	// How far along the reload is, for whoever draws it.
	internal float ReloadShare {
		get {
			int time = ArsenalRules.Magazine(Holding, Player.HeldItem).Reload, done = Reloading > 0 ? Reloading : time - otherReload;
			return time == 0 ? 0f : MathHelper.Clamp(done / (float)time, 0f, 1f);
		}
	}

	public override void PostUpdate() {
		if (otherReload > 0) otherReload--;
		if (!Main.dedServ && Drawn > 0 && Holding is ArmKind.Staff or ArmKind.Tome or ArmKind.Caster)
			MagicCast.Gather(Holding, Player, Math.Min(1f, Drawn / (float)ArsenalRules.ChargeTime(Player.HeldItem)));
	}

	public override void SetControls() {
		if (Player.whoAmI != Main.myPlayer) return;
		if (Player.HeldItem.type != weapon) {
			weapon = Player.HeldItem.type;
			Drawn = Reloading = Heat = Casts = releasing = 0;
			Charged = 0f;
		}
		if (releasing > 0 && --releasing == 0) (Release, PerfectShot) = (0f, false);
		if (releasing == 0 && Player.itemAnimation == 0) Charged = 0f;
		ArmKind kind = Holding;
		// The right button also opens chests and talks: those come first.
		bool free = kind != ArmKind.None && !Player.mouseInterface && !Player.dead && !Player.CCed && !Player.tileInteractionHappened
			&& !Main.HoveringOverAnNPC && !Main.SmartInteractShowingGenuine && Player.talkNPC < 0;
		bool press = free && Player.controlUseTile && !heldRight;
		heldRight = Player.controlUseTile;
		bool draws = ArsenalRules.Draws(kind);
		// A weapon that charges keeps the right button for that; the reload key works for all.
		bool key = !Player.dead && ArsenalKeys.Reload.JustPressed;
		if (ArsenalRules.Magazine(kind, Player.HeldItem).Rounds > 0) Magazine(kind, (press && !draws) || key);
		if (draws) Draw(free && Player.controlUseTile && !Player.controlUseItem && Player.itemAnimation == 0 && Reloading == 0);
		if (++idle > 30 && Heat > 0) Heat = Math.Max(0, Heat - 2);
	}

	private void Draw(bool preparing) {
		int full = ArsenalRules.ChargeTime(Player.HeldItem);
		if (preparing) {
			if (++Drawn == full) Ready(SoundID.MaxMana);
			return;
		}
		// Let go: one ordinary use, stronger by how long it was drawn.
		if (Drawn >= 10 && !Player.controlUseTile && Player.itemAnimation == 0) {
			float share = Math.Min(Drawn, full) / (float)full;
			int time = (int)(Player.HeldItem.useTime * ArsenalRules.Slow(Holding));
			if (Holding == ArmKind.Blade) Charged = 1f + SwordRules.Heavy * share * share;
			else {
				Release = 1f + (ArsenalRules.Repay(1, time, full) - 1f) * share * share;
				PerfectShot = Drawn >= full && Drawn < full + ArsenalRules.Perfect;
			}
			releasing = 10;
			if (Holding is ArmKind.Staff or ArmKind.Tome or ArmKind.Caster) MagicCast.Release(Holding, Player);
			Player.controlUseItem = true;
		}
		Drawn = 0;
	}

	private void Magazine(ArmKind kind, bool press) {
		(int rounds, int time) = ArsenalRules.Magazine(kind, Player.HeldItem);
		if (Reloading == 0) {
			if ((Spent < rounds && !(press && Spent > 0)) || Player.itemAnimation > 0) return;
			Reloading = 1;
			SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.6f, Pitch = -0.2f }, Player.Center);
			for (int i = 0; i < 4; i++)
				Dust.NewDustPerfect(Player.MountedCenter, DustID.Copper, new Vector2(-Player.direction * Main.rand.NextFloat(1f, 3f), -2f), 0, default, 1.1f);
			ReloadNet.Send(time);
			return;
		}
		// A second press inside the marked stretch finishes it there and then.
		bool quick = press && Reloading >= time / 2 && Reloading <= time * 3 / 4;
		if (++Reloading < time && !quick) return;
		Reloading = Spent = 0;
		Ready(SoundID.Item149 with { Pitch = 0.5f });
		ReloadNet.Send(0);
	}

	private void Ready(SoundStyle sound) {
		SoundEngine.PlaySound(sound, Player.Center);
		new RingParticle(Player.MountedCenter, Color.White, 6f, 40f, 16).Emit();
	}

	internal void Fired() {
		idle = 0;
		if (ArsenalRules.Heats(Holding)) Heat = Math.Min(ArsenalRules.Heat, Heat + 4);
	}
}
