using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Wispbound.Common.Ui;
using Wispbound.Content.Items.Crystals;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Common.Moon.Ui;

// The blessing circle, under the inventory: the weapon at its heart, the eight moons around it.
public class MoonPanel : ModSystem
{
	private const int Width = 360, Height = 460, Left = 40, Top = 256, MoonRadius = 112, RefusalTicks = 60;
	private static readonly Color Silver = new(190, 210, 255), Dim = new(110, 115, 175), Gold = new(255, 214, 130), Red = new(235, 90, 80);

	private const int AnswerTicks = 150;
	private static readonly UiSparks Sparks = new();
	private static bool riding;
	private static int answered;

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		int index = layers.FindIndex(l => l.Name == "Vanilla: Inventory");
		if (index >= 0) layers.Insert(index + 1, new LegacyGameInterfaceLayer("Wispbound: Moon Blessing", Draw, InterfaceScaleType.UI));
	}

	private static bool Draw() {
		Player player = Main.LocalPlayer;
		MoonAltarPlayer altar = player.GetModPlayer<MoonAltarPlayer>();
		if (!altar.Open || !Main.playerInventory || Main.mapFullscreen) {
			Sparks.Clear();
			riding = false;
			answered = 0;
			return true;
		}
		SpriteBatch sb = Main.spriteBatch;

		float refusal = altar.RefusedTicks / (float)RefusalTicks;
		int shake = (int)(MathF.Sin(altar.RefusedTicks * 1.4f) * 8f * refusal * refusal);
		Rectangle panel = new(Left + shake, Top, Width, Height);
		if (panel.Contains(Main.mouseX, Main.mouseY)) player.mouseInterface = true;
		CrystalPanelArt.Background(sb, panel);
		Centred(sb, Get("PanelTitle"), new Vector2(panel.Center.X, panel.Y + 20), Silver, 1f);

		int age = Rite(player);
		float rite = age < 0 ? 0f : age / (float)MoonRiteProj.Duration;
		Vector2 heart = new(panel.Center.X, panel.Y + 182);
		Color light = refusal > 0f ? Red : age >= 0 ? Gold : Silver;
		float turn = Main.GameUpdateCount * 0.006f + rite * rite * 14f;
		MoonRunes.Circle(sb, heart, 62f, 14, turn, refusal > 0f ? Red * 0.7f : Dim, light,
			age < 0 ? 0f : age / (float)MoonRiteProj.LightEnd);
		MoonRunes.Circle(sb, heart, 154f, 24, -turn * 0.4f, Dim * 0.45f, light, rite);

		for (int i = 0; i < 8; i++) DrawMoon(sb, altar, (Blessing)(i + 1), heart, age, rite);
		DrawHeart(sb, player, altar, heart, light);
		if (age >= MoonRiteProj.LightEnd)
			MoonRunes.Burst(sb, heart, Gold, (age - MoonRiteProj.LightEnd) / (float)(MoonRiteProj.Duration - MoonRiteProj.LightEnd));
		if (refusal > 0f) MoonRunes.Ashes(sb, heart, 62f, 1f - refusal);
		DrawFooter(sb, player, altar, panel, age, refusal);
		Afterglow(altar, heart, age);
		Sparks.Draw(sb);
		return true;
	}

	// The panel stays alive after the rite: a burst as the moon answers, then motes around the blessed weapon.
	private static void Afterglow(MoonAltarPlayer altar, Vector2 heart, int age) {
		bool blessed = !altar.Offered.IsAir && altar.Offered.TryGetGlobalItem(out MoonBlessing worn) && worn.Kind != Blessing.None;
		Color tint = blessed ? MoonTide.Tint(altar.Offered.GetGlobalItem<MoonBlessing>().Kind) : Silver;
		if (riding && age < 0 && blessed) {
			answered = AnswerTicks;
			Sparks.Burst(heart, tint, 70, 9f);
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.2f });
		}
		riding = age >= 0;
		if (answered > 0) answered--;
		if (!blessed || age >= 0) return;
		float turn = Main.GameUpdateCount * 0.07f;
		for (int side = 0; side < 2; side++) {
			Vector2 ring = (turn + side * MathHelper.Pi).ToRotationVector2();
			Sparks.Add(heart + ring * 36f, ring.RotatedBy(MathHelper.PiOver2) * 0.6f, tint, 22);
		}
		if (Main.rand.NextBool(5))
			Sparks.Add(heart + new Vector2(Main.rand.NextFloat(-24f, 24f), 24f), new Vector2(0f, -Main.rand.NextFloat(1f, 2.4f)), tint, 36);
	}

	// How long the running rite has lasted, or -1 when there is none.
	private static int Rite(Player player) {
		int type = ModContent.ProjectileType<MoonRiteProj>();
		foreach (Projectile p in Main.ActiveProjectiles)
			if (p.type == type && p.owner == player.whoAmI) return MoonRiteProj.Duration - p.timeLeft;
		return -1;
	}

	private static void DrawHeart(SpriteBatch sb, Player player, MoonAltarPlayer altar, Vector2 heart, Color light) {
		Texture2D frames = ModContent.Request<Texture2D>("Wispbound/Common/Resonance/Ui/Slots/Frames").Value;
		Rectangle area = new((int)heart.X - 30, (int)heart.Y - 30, 60, 60);
		sb.Draw(frames, area, new Rectangle(altar.Offered.IsAir ? 0 : 120, 60, 60, 60), Color.Lerp(Color.White, light, 0.6f));
		if (!altar.Offered.IsAir)
			ItemSlot.DrawItemIcon(altar.Offered, ItemSlot.Context.InventoryItem, sb, heart, 1f, 36f, Color.White);
		if (!area.Contains(Main.mouseX, Main.mouseY) || PlayerInput.IgnoreMouseInterface) return;
		player.mouseInterface = true;
		// Only weapons and, after the Moon Lord, mirrors go in the circle, and nothing moves while the rite holds one.
		if (altar.RiteRunning) return;
		if (Main.mouseItem.IsAir || Main.mouseItem.TryGetGlobalItem(out MoonBlessing _) || MoonTransmutation.Offers(Main.mouseItem, out _, out _))
			ItemSlot.Handle(ref altar.Offered, ItemSlot.Context.BankItem);
	}

	private static void DrawMoon(SpriteBatch sb, MoonAltarPlayer altar, Blessing kind, Vector2 heart, int age, float rite) {
		int i = (int)kind - 1;
		Vector2 at = heart + (-MathHelper.PiOver2 + i * MathHelper.PiOver4 + rite * rite * MathHelper.TwoPi).ToRotationVector2() * MoonRadius;
		bool over = Vector2.Distance(at, Main.MouseScreen) < 26f && !PlayerInput.IgnoreMouseInterface;
		bool chosen = altar.Chosen == kind;
		bool current = !altar.Offered.IsAir && altar.Offered.TryGetGlobalItem(out MoonBlessing worn) && worn.Kind == kind;
		if (age >= 0) MoonRunes.Stream(sb, at, heart, chosen ? Gold : Dim, chosen ? 12 : 3, chosen ? 0.02f : 0.012f);
		else if (chosen) MoonRunes.Stream(sb, at, heart, Silver, 6, 0.008f);
		MoonArt.Draw(sb, i, at, chosen || over ? Color.White : Color.White * 0.65f);
		if (current) MoonRunes.Glyph(sb, i, at + new Vector2(0f, 30f), Gold);
		if (MoonOffering.Cost(kind) < MoonOffering.Cost(Blessing.None))
			Utils.DrawBorderString(sb, "1/2", at + new Vector2(14f, 12f), Gold, 0.65f, 0.5f);
		if (!over || age >= 0) return;
		Main.hoverItemName = MoonBlessing.Name(kind) + "\n" + MoonBlessing.Effect(kind, altar.Offered);
		if (Main.mouseLeft && Main.mouseLeftRelease) {
			// Touching the chosen moon again lets it go, which brings back the transmutation.
			altar.Chosen = chosen ? Blessing.None : kind;
			altar.RefusedTicks = 0;
			SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f, Pitch = -0.4f + i * 0.1f });
		}
	}

	private static void DrawFooter(SpriteBatch sb, Player player, MoonAltarPlayer altar, Rectangle panel, int age, float refusal) {
		if (age < 0 && MoonTransmuteFooter.Applies(altar)) {
			MoonTransmuteFooter.Draw(sb, player, altar, panel, Sparks);
			return;
		}
		float middle = panel.Center.X, y = panel.Y + 328;
		Blessing kind = altar.Chosen;
		MoonBlessing worn = null;
		bool blessed = !altar.Offered.IsAir && altar.Offered.TryGetGlobalItem(out worn) && worn.Kind != Blessing.None;
		if (age >= 0) Centred(sb, Get("Rite"), new Vector2(middle, y + 20), Gold, 0.95f);
		else if (answered > 0) Centred(sb, Get("Done"), new Vector2(middle, y + 20), Gold, 0.95f);
		else if (refusal > 0f) Centred(sb, Get(altar.Refused), new Vector2(middle, y + 20), Red, 0.95f);
		else if (kind == Blessing.None) Centred(sb, Get("PanelHint"), new Vector2(middle, y + 20), Color.LightGray, 0.75f);
		else {
			Centred(sb, MoonBlessing.Name(kind), new Vector2(middle, y), Silver, 0.95f);
			Centred(sb, MoonBlessing.Effect(kind, altar.Offered), new Vector2(middle, y + 26), Color.White, 0.72f);
			Centred(sb, Language.GetTextValue("Mods.Wispbound.Moon.PriceLine", MoonOffering.Cost(kind)), new Vector2(middle, y + 60), Gold, 0.72f);
		}
		if (blessed && age < 0)
			Centred(sb, Language.GetTextValue("Mods.Wispbound.Moon.Current", MoonBlessing.Name(worn.Kind)), new Vector2(middle, panel.Y + 46), Gold, 0.7f);
		if (age < 0) DrawButton(sb, player, altar, new Rectangle(panel.Center.X - 80, panel.Bottom - 52, 160, 40), blessed);
	}

	private static void DrawButton(SpriteBatch sb, Player player, MoonAltarPlayer altar, Rectangle button, bool blessed) {
		bool can = !altar.RiteRunning && MoonOffering.CanBless(player, altar.Offered, altar.Chosen);
		bool over = button.Contains(Main.mouseX, Main.mouseY) && !PlayerInput.IgnoreMouseInterface;
		CrystalPanelArt.Background(sb, button);
		Color color = can ? over ? Gold : Silver : Color.Gray;
		MoonRunes.Glyph(sb, 3, new Vector2(button.X + 18, button.Center.Y), color);
		MoonRunes.Glyph(sb, 7, new Vector2(button.Right - 18, button.Center.Y), color);
		Centred(sb, Get(blessed ? "Rebless" : "Bless"), button.Center.ToVector2(), color, 0.85f);
		if (!over || !Main.mouseLeft || !Main.mouseLeftRelease || altar.RiteRunning) return;
		string refused = MoonOffering.Refusal(player, altar.Offered, altar.Chosen);
		if (refused == null) {
			Color tint = MoonTide.Tint(altar.Chosen);
			Vector2 heart = new(button.Center.X, Top + 182);
			Sparks.Burst(button.Center.ToVector2(), Gold, 30);
			Sparks.Flow(button.Center.ToVector2(), heart, tint, 36);
			MoonOffering.Bless(player, altar.Offered, altar.Chosen, Main.npc[altar.Priestess]);
			return;
		}
		altar.Refused = refused;
		altar.RefusedTicks = RefusalTicks;
		SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.4f, Pitch = -0.7f });
	}

	private static string Get(string key) => Language.GetTextValue("Mods.Wispbound.Moon." + key);

	// Wrapped to the panel and centred on the given point.
	internal static void Centred(SpriteBatch sb, string text, Vector2 at, Color color, float scale) {
		string wrapped = FontAssets.MouseText.Value.CreateWrappedText(text, (Width - 40) / scale);
		Utils.DrawBorderString(sb, wrapped, at, color, scale, 0.5f, 0.4f);
	}
}
