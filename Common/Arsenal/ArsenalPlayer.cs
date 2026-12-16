using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Arsenal;

// Reloading happens on its own. The right button draws a bow or staff, or reloads a gun early.
public class ArsenalPlayer : ModPlayer
{
	internal int Drawn, Reloading, Heat, Casts;
	internal float Release;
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

	public override void PostUpdate() {
		if (otherReload > 0) otherReload--;
	}

	public override void SetControls() {
		if (Player.whoAmI != Main.myPlayer) return;
		if (Player.HeldItem.type != weapon) {
			weapon = Player.HeldItem.type;
			Drawn = Reloading = Heat = Casts = releasing = 0;
		}
		if (releasing > 0 && --releasing == 0) (Release, PerfectShot) = (0f, false);
		ArmKind kind = Holding;
		// The right button also opens chests and talks: those come first.
		bool free = kind != ArmKind.None && !Player.mouseInterface && !Player.dead && !Player.CCed && !Player.tileInteractionHappened
			&& !Main.HoveringOverAnNPC && !Main.SmartInteractShowingGenuine && Player.talkNPC < 0;
		bool press = free && Player.controlUseTile && !heldRight;
		heldRight = Player.controlUseTile;
		if (ArsenalRules.Draws(kind)) Draw(free && Player.controlUseTile && !Player.controlUseItem && Player.itemAnimation == 0);
		else if (ArsenalRules.Magazine(kind).Rounds > 0) Magazine(kind, press);
		if (++idle > 30 && Heat > 0) Heat = Math.Max(0, Heat - 2);
	}

	private void Draw(bool preparing) {
		if (preparing) {
			if (++Drawn == ArsenalRules.Draw) Ready(SoundID.MaxMana);
			return;
		}
		// Let go: one ordinary use, stronger by how long it was drawn.
		if (Drawn >= 10 && !Player.controlUseTile && Player.itemAnimation == 0) {
			float share = Math.Min(Drawn, ArsenalRules.Draw) / (float)ArsenalRules.Draw;
			int time = (int)(Player.HeldItem.useTime * ArsenalRules.Slow(Holding));
			Release = 1f + (ArsenalRules.Repay(1, time, ArsenalRules.Draw) - 1f) * share * share;
			PerfectShot = Drawn >= ArsenalRules.Draw && Drawn < ArsenalRules.Draw + ArsenalRules.Perfect;
			releasing = 10;
			Player.controlUseItem = true;
		}
		Drawn = 0;
	}

	private void Magazine(ArmKind kind, bool press) {
		(int rounds, int time) = ArsenalRules.Magazine(kind);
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
