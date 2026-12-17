using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Events;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Wispbound.Common.Ui;

namespace Wispbound.Common.VanillaEvents.Eternia;

// Right click on the stand during the event: the crystal's spells and upgrades float above it as slots.
// Its mana bar is always there.
public class EterniaMenu : ModSystem
{
	private const int Size = 44, Gap = 4, Reach = 400, BarWidth = 102;

	private static bool open, skipping;
	private static Point stand;
	private static readonly Color Gold = new(255, 214, 130);
	private static readonly UiSparks Sparks = new();

	public override void Load() => On_DD2Event.RequestToSkipWaitTime += Intercept;

	public override void Unload() => On_DD2Event.RequestToSkipWaitTime -= Intercept;

	public override void ClearWorld() {
		open = false;
		Sparks.Clear();
	}

	private static void Intercept(On_DD2Event.orig_RequestToSkipWaitTime orig, int x, int y) {
		if (skipping) {
			orig(x, y);
			return;
		}
		stand = new Point(x, y);
		Toggle(!open);
	}

	private static void Toggle(bool value) {
		open = value;
		Sparks.Clear();
		SoundEngine.PlaySound(value ? SoundID.MenuOpen : SoundID.MenuClose);
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		int at = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
		if (at >= 0) layers.Insert(at, new LegacyGameInterfaceLayer("Wispbound: Eternia Crystal", Draw, InterfaceScaleType.UI));
	}

	private static bool Draw() {
		if (!DD2Event.Ongoing) {
			open = false;
			return true;
		}
		if (Main.mapFullscreen) return true;
		SpriteBatch sb = Main.spriteBatch;
		Taken(sb);
		int index = NPC.FindFirstNPC(NPCID.DD2EterniaCrystal);
		if (index < 0) return true;
		NPC crystal = Main.npc[index];
		Vector2 top = Vector2.Transform(crystal.Top - Main.screenPosition, Main.GameViewMatrix.ZoomMatrix) / Main.UIScale;
		Rectangle bar = new((int)top.X - BarWidth / 2, (int)top.Y - 30, BarWidth, 12);
		EterniaWidgets.ManaBar(sb, bar, EterniaPower.Mana, EterniaPower.MaxMana,
			EventHud.Text("Mana", (int)EterniaPower.Mana, EterniaPower.MaxMana));
		if (!open) return true;
		Player player = Main.LocalPlayer;
		if (player.dead || player.Distance(stand.ToWorldCoordinates()) > Reach || PlayerInput.Triggers.JustPressed.Inventory) {
			Toggle(false);
			return true;
		}
		int spells = bar.Y - Size - 8, upgrades = spells - Size - Gap;
		Spells(sb, (int)top.X, spells, bar);
		Actions(sb, (int)top.X, upgrades, crystal);
		if (EterniaPower.Picks > 0)
			EterniaWidgets.Label(sb, EventHud.Text("Picks", EterniaPower.Picks), new Vector2(top.X, upgrades - 22), Gold);
		Sparks.Draw(sb);
		return true;
	}

	private static Rectangle Row(int center, int y, int count, int i) =>
		new(center - (count * (Size + Gap) - Gap) / 2 + i * (Size + Gap), y, Size, Size);

	private static void Hint(Rectangle area, string text) {
		if (area.Contains(Main.mouseX, Main.mouseY)) Main.instance.MouseText(text);
	}

	private static void Spells(SpriteBatch sb, int center, int y, Rectangle bar) {
		int count = 0, shown = 0;
		foreach (EterniaSpell spell in EterniaSpells.All)
			if (spell.Unlocked) count++;
		for (int i = 0; i < EterniaSpells.All.Length; i++) {
			EterniaSpell spell = EterniaSpells.All[i];
			if (!spell.Unlocked) continue;
			EventRequest request = (EventRequest)((int)EventRequest.Stars + i);
			int wait = EterniaPower.Cooldowns[i];
			bool noTarget = request == EventRequest.Laser && !EterniaSpells.BossPresent;
			Rectangle area = Row(center, y, count, shown++);
			bool ready = !noTarget && wait == 0 && EterniaPower.Mana >= spell.Cost;
			string name = EventHud.Text(spell.Key);
			Hint(area, noTarget ? EventHud.Text("NoBoss", name) : wait > 0 ? EventHud.Text("Cooling", name, wait / 60 + 1) : EventHud.Text("Cost", name, spell.Cost));
			if (!EterniaWidgets.Slot(sb, area, spell.Icon, ready, spell.Tint, wait / (float)spell.Cooldown, Running(request), spell.Cost.ToString())) continue;
			// The mana visibly leaves the bar for the spell, which then bursts.
			Vector2 spent = new(bar.X + bar.Width * MathHelper.Clamp(EterniaPower.Mana / EterniaPower.MaxMana, 0f, 1f), bar.Center.Y);
			Sparks.Flow(spent, area.Center.ToVector2(), spell.Tint, 24);
			Sparks.Burst(area.Center.ToVector2(), spell.Tint, 30, 7f);
			EventRequests.Send(request);
		}
	}

	// The four upgrades, then the break skip and the way out.
	private static void Actions(SpriteBatch sb, int center, int y, NPC crystal) {
		int count = EterniaUpgrades.All.Length + 2;
		for (int i = 0; i < EterniaUpgrades.All.Length; i++) {
			(EventRequest request, int icon, Color tint) = EterniaUpgrades.All[i];
			Rectangle area = Row(center, y, count, i);
			Hint(area, EterniaUpgrades.Describe(request));
			if (!EterniaWidgets.Slot(sb, area, icon, EterniaPower.Picks > 0, tint, corner: EterniaUpgrades.Taken(request).ToString())) continue;
			Sparks.Burst(area.Center.ToVector2(), tint, 28);
			EventRequests.Send(request);
		}
		Rectangle skip = Row(center, y, count, count - 2), close = Row(center, y, count, count - 1);
		Hint(skip, EventHud.Text("Skip"));
		Hint(close, EventHud.Text("Close"));
		if (EterniaWidgets.Slot(sb, skip, ItemID.GoldWatch, DD2Event.TimeLeftBetweenWaves > 60, Gold)) {
			// The game only takes the request from a tile beside the crystal's base, whichever tile opened this.
			Point at = crystal.Bottom.ToTileCoordinates();
			skipping = true;
			DD2Event.RequestToSkipWaitTime(at.X, at.Y);
			skipping = false;
			Toggle(false);
		}
		if (EterniaWidgets.Slot(sb, close, 0, true, Gold)) Toggle(false);
		EterniaWidgets.Label(sb, "X", close.Center.ToVector2() - new Vector2(0f, 10f), Color.White, 1f);
	}

	// Under the event title: each upgrade taken, at a glance.
	private static void Taken(SpriteBatch sb) {
		int count = 0, shown = 0;
		foreach ((EventRequest request, _, _) in EterniaUpgrades.All)
			if (EterniaUpgrades.Taken(request) > 0) count++;
		foreach ((EventRequest request, int icon, Color tint) in EterniaUpgrades.All) {
			int taken = EterniaUpgrades.Taken(request);
			if (taken == 0) continue;
			Rectangle area = new(Main.screenWidth / 2 - count * 18 + shown++ * 36, 134, 34, 34);
			Hint(area, EterniaUpgrades.Describe(request));
			EterniaWidgets.Slot(sb, area, icon, true, tint, corner: taken.ToString());
		}
	}

	// What is left of a lasting spell, from 1 to 0.
	private static float Running(EventRequest spell) => spell switch {
		EventRequest.Shield => EterniaPower.Shield > 0 ? EterniaPower.ShieldTime / (float)EterniaLevel.ShieldTicks : 0f,
		EventRequest.Stasis => EterniaPower.Stasis / (float)EterniaLevel.StasisTicks,
		EventRequest.Fury => EterniaPower.Fury / (float)EterniaLevel.FuryTicks,
		EventRequest.Aegis => EterniaPower.Aegis / (float)EterniaLevel.AegisTicks,
		_ => 0f,
	};
}
