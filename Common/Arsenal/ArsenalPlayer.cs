using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Arsenal;

// Reloading happens on its own. The right button draws a bow; on a gun it reloads early.
public class ArsenalPlayer : ModPlayer
{
	internal int Drawn, Reloading, Heat, Cooling, Casts, Rhythm;
	// What one use reads. They are set before the game uses the item and cleared at the end of the same tick,
	// so a use that was blocked can never leak into the next one.
	internal float Pull;
	internal bool FullDraw, Crit, Echo, Free, Overflowed, Primed;
	// Accessories worn, read each tick by the owner.
	internal ArsenalGear.Worn Gear;
	internal bool Released => Pull > 0f;
	// Per weapon, so swapping away and back is not a free reload.
	private Dictionary<int, int> spent;
	private int weapon, idle, otherReload, sent = -1;
	private bool heldRight;

	public override void Initialize() => spent = new Dictionary<int, int>();

	internal ArmKind Holding => ArsenalRules.Live(Player.HeldItem);

	internal int Spent {
		get => spent.GetValueOrDefault(Player.HeldItem.type);
		set => spent[Player.HeldItem.type] = value;
	}

	// Only for drawing: how long another player's weapon still takes.
	internal bool Loading => Reloading > 0 || otherReload > 0;

	// How far along the reload is, for whoever draws it.
	internal float ReloadShare {
		get {
			int time = ReloadTime, done = Reloading > 0 ? Reloading : time - otherReload;
			return time == 0 ? 0f : MathHelper.Clamp(done / (float)time, 0f, 1f);
		}
	}

	// The Ammo Box buff is synced by the game, so every client agrees on the length.
	internal int ReloadTime {
		get {
			int time = ArsenalRules.Magazine(Holding, Player.HeldItem).Reload;
			return Player.HasBuff(BuffID.AmmoBox) ? (int)(time * ArsenalRules.BoxReload) : time;
		}
	}

	internal bool Sweet => Reloading > 0 && ArsenalScale.Sweet(Reloading, ReloadTime);

	internal int PerfectTicks => Gear.Quiver ? ArsenalRules.WidePerfect : ArsenalRules.Perfect;

	internal void Refund() {
		Player.statMana = Math.Min(Player.statMana + ArsenalRules.EchoMana, Player.statManaMax2);
		Player.ManaEffect(ArsenalRules.EchoMana);
	}

	internal float DrawShare => Math.Min(1f, Drawn / (float)ArsenalRules.DrawTime(Player.HeldItem));

	internal float HeatShare => Heat / (float)ArsenalRules.Heat;

	internal bool CanFire(Item item) {
		int rounds = ArsenalRules.Magazine(ArsenalRules.Live(item), item).Rounds;
		return Cooling == 0 && (rounds == 0 || (Reloading == 0 && Spent < rounds));
	}

	// What a client learns about another player's weapon.
	internal void Remote(int reload, int draw, int heat, bool overheated) {
		otherReload = reload;
		Drawn = (int)(Math.Clamp(draw, 0, ReloadNet.Steps) / (float)ReloadNet.Steps * ArsenalRules.DrawTime(Player.HeldItem));
		Heat = Math.Clamp(heat, 0, ReloadNet.Steps) * ArsenalRules.Heat / ReloadNet.Steps;
		Cooling = overheated ? 1 : 0;
	}

	public override void OnRespawn() {
		spent.Clear();
		Reset();
	}

	private void Reset() {
		Drawn = Reloading = Heat = Cooling = Casts = Rhythm = otherReload = 0;
		Clear();
	}

	private void Clear() {
		Pull = 0f;
		FullDraw = Crit = Echo = Free = Overflowed = false;
	}

	// True once, on the tick the held weapon changed: nothing of the old one carries over.
	private bool Swapped() {
		if (Player.HeldItem.type == weapon) return false;
		weapon = Player.HeldItem.type;
		Reset();
		return true;
	}

	public override void PostUpdate() {
		Swapped();
		Clear();
		if (otherReload > 0) otherReload--;
		if (!Main.dedServ && Player.whoAmI == Main.myPlayer) Sync();
		if (Cooling > 0 && !Main.dedServ && Main.GameUpdateCount % 3 == 0 && Holding != ArmKind.None) {
			Vector2 way = new(Player.direction, 0f);
			Dust smoke = Dust.NewDustPerfect(Player.MountedCenter + way * 20f + new Vector2(0f, 4f), DustID.Smoke, new Vector2(Player.direction * 0.4f, -1.2f) + Main.rand.NextVector2Circular(0.4f, 0.4f), 120, new Color(90, 90, 90), 1.2f);
			smoke.noGravity = true;
		}
	}

	// A weapon that has been firing for long glows red in the hand.
	public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo) {
		if (ArsenalRules.Heats(Holding) && HeatShare > 0.3f)
			drawInfo.itemColor = Color.Lerp(drawInfo.itemColor, new Color(255, 80, 50), (HeatShare - 0.3f) * 1.1f);
	}

	// Sends what others draw, but only when it changed in a way they would see.
	private void Sync() {
		int reload = Reloading > 0 ? ReloadTime : 0, draw = (int)(DrawShare * ReloadNet.Steps),
			heat = (int)(HeatShare * ReloadNet.Steps), state = reload | draw << 8 | heat << 16 | (Cooling > 0 ? 1 : 0) << 24;
		if (state == sent) return;
		sent = state;
		ReloadNet.Send(reload, draw, heat, Cooling > 0);
	}

	public override void SetControls() {
		if (Main.dedServ || Player.whoAmI != Main.myPlayer) return;
		Swapped();
		if (Player.dead) Reset();
		// A chest or a shop in the way cancels what was under way.
		bool busy = Player.dead || Player.chest != -1;
		if (busy) Reloading = Drawn = 0;
		ArmKind kind = Holding;
		// The right button also opens chests and talks: those come first. Weapons with a right button of their own keep it.
		bool free = !busy && kind != ArmKind.None && !Player.mouseInterface && !Player.CCed && !Player.tileInteractionHappened
			&& !Main.HoveringOverAnNPC && !Main.SmartInteractShowingGenuine && Player.talkNPC < 0 && !ItemLoader.AltFunctionUse(Player.HeldItem, Player);
		bool press = free && Player.controlUseTile && !heldRight;
		heldRight = Player.controlUseTile;
		Gear = ArsenalGear.Scan(Player);
		Primed = Player.statMana >= Player.statManaMax2 * (Gear.Flower ? ArsenalRules.FlowerFull : ArsenalRules.ManaFull);
		if (Rhythm > 0) Rhythm--;
		idle++;
		if (Cooling > 0) {
			if (--Cooling == 0) Heat = ArsenalRules.Heat / 3;
		}
		else if (idle > 20 && Heat > 0) Heat = Math.Max(0, Heat - 3);
		if (busy) return;
		if (ArsenalRules.Magazine(kind, Player.HeldItem).Rounds > 0) Magazine(kind, press || ArsenalKeys.Reload.JustPressed);
		if (ArsenalRules.Draws(kind)) Draw(free);
	}

	private void Draw(bool free) {
		bool still = free && Player.itemAnimation == 0;
		int full = ArsenalRules.DrawTime(Player.HeldItem);
		if (still && Player.controlUseTile && !Player.controlUseItem) {
			if (++Drawn == full) Ready(SoundID.MaxMana);
			return;
		}
		// Let go: one ordinary shot, stronger by how long it was drawn.
		if (still && Drawn >= 10 && !Player.controlUseTile) {
			Pull = Math.Min(Drawn, full) / (float)full;
			FullDraw = Drawn >= full;
			Crit = FullDraw && Drawn < full + PerfectTicks;
			Player.controlUseItem = true;
		}
		Drawn = 0;
	}

	private void Magazine(ArmKind kind, bool press) {
		int rounds = ArsenalRules.Magazine(kind, Player.HeldItem).Rounds, time = ReloadTime;
		if (Reloading == 0) {
			if ((Spent < rounds && !(press && Spent > 0)) || Player.itemAnimation > 0) return;
			Reloading = 1;
			SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.6f, Pitch = -0.2f }, Player.Center);
			for (int i = 0; i < 4; i++)
				Dust.NewDustPerfect(Player.MountedCenter, DustID.Copper, new Vector2(-Player.direction * Main.rand.NextFloat(1f, 3f), -2f), 0, default, 1.1f);
			return;
		}
		// A press inside the sweet spot finishes it there and then; outside it costs a little time.
		if (press) Reloading = ArsenalScale.Sweet(Reloading, time) ? time : ArsenalScale.Fumble(Reloading, time);
		if (++Reloading < time) return;
		Reloading = Spent = 0;
		Ready(SoundID.Item149 with { Pitch = 0.5f });
	}

	private void Ready(SoundStyle sound) {
		SoundEngine.PlaySound(sound, Player.Center);
		new RingParticle(Player.MountedCenter, Color.White, 6f, 40f, 16).Emit();
	}

	internal void Fired() {
		idle = 0;
		if (!ArsenalRules.Heats(Holding)) return;
		Heat = Math.Min(ArsenalRules.Heat, Heat + Math.Max(1, (int)(Player.HeldItem.useTime * (Gear.Warmer ? ArsenalRules.Warmed : 1f))));
		if (Heat < ArsenalRules.Heat) return;
		Cooling = ArsenalRules.Overheat;
		SoundEngine.PlaySound(SoundID.Item13 with { Volume = 0.7f, Pitch = -0.3f }, Player.Center);
	}
}
