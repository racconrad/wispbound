using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Resonance;
using Wispbound.Common.Resonance.Runes;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Crystals;

namespace Wispbound.Common.Players;

// Everything about runes that is not gear logic: the view preference, the notice when a slot opens, and the particles
// around the runes of any player in view. All of it is client side.
public class RunePlayer : ModPlayer
{
	private static readonly Rune[] Buffer = new Rune[4];

	// Set from the panel; the viewer's own choice decides what they see, for every player.
	public bool hidden;
	private int announced;
	private int lit = -1;

	// The character menu draws previews before the local player has its mod players, so look it up without throwing.
	public static bool HiddenByViewer => Main.LocalPlayer.TryGetModPlayer(out RunePlayer viewer) && viewer.hidden;

	public override void SaveData(TagCompound tag) {
		if (hidden) tag["runesHidden"] = true;
		if (announced != 0) tag["runesAnnounced"] = announced;
	}

	public override void LoadData(TagCompound tag) {
		hidden = tag.GetBool("runesHidden");
		announced = tag.GetInt("runesAnnounced");
	}

	public override void PostUpdate() {
		if (Main.dedServ || Player.dead) return;
		if (Player.whoAmI == Main.myPlayer) Announce();
		if (HiddenByViewer) { lit = -1; return; }
		int count = RuneOrbit.Collect(Player, Buffer);
		int now = 0;
		for (int i = 0; i < count; i++) now |= 1 << (int)Buffer[i].Role;
		// The first tick only learns what is already worn, so loading a world does not set off a burst.
		if (lit >= 0 && (now & ~lit) != 0) Burst(count);
		lit = now;
		if ((Main.GameUpdateCount + (uint)Player.whoAmI) % 5 != 0) return;
		for (int i = 0; i < count; i++)
			if (Buffer[i].Active) Trail(Buffer[i], RuneOrbit.Position(Player, i, count, out _, out _));
	}

	// The first time a slot is open the player is told, once per character. A slot that already holds a rune stays quiet.
	private void Announce() {
		ResonancePlayer rp = Player.GetModPlayer<ResonancePlayer>();
		for (int r = 0; r < 4; r++) {
			GearRole role = (GearRole)r;
			if ((announced & 1 << r) != 0 || !CrystalSlots.Unlocked(Player, role)) continue;
			announced |= 1 << r;
			if (CrystalSlotFx.Look(rp, role).column > 0) continue;
			Main.NewText(Language.GetTextValue("Mods.Wispbound.Crystals.Unlocked." + role), CrystalSlotFx.Hint[r]);
			CrystalSlotFx.Reveal(role);
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.2f }, Player.Center);
			new RingParticle(Player.Center, CrystalSlotFx.Hint[r], 10f, 90f, 30).Emit();
		}
	}

	private void Burst(int count) {
		if (Player.whoAmI == Main.myPlayer) SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f, Pitch = 0.25f }, Player.Center);
		for (int i = 0; i < count; i++) {
			Color color = RuneOrbit.Tint(Buffer[i]);
			new RingParticle(Player.Center, color, 8f, 64f, 24).Emit();
			for (int k = 0; k < 6; k++)
				new RoundGlowParticle(Player.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(1.5f, 4.5f), color, 0.45f, 28).Emit();
		}
	}

	// Each element leaves its own kind of trail: Haunt rises, Spore drifts, Shard sinks, Static crackles, Void is drawn in.
	private void Trail(Rune rune, Vector2 at) {
		int symbol = rune.Role == GearRole.Lens ? 1 : rune.Symbol;
		float power = 0.25f + 0.08f * rune.Power;
		switch (symbol) {
			case 0: new RoundGlowParticle(at, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -0.7f), rune.Color, power, 30).Emit(); break;
			case 2: new RoundGlowParticle(at, new Vector2(Main.rand.NextFloat(-0.2f, 0.2f), 0.6f), rune.Color, power, 26, 0.97f).Emit(); break;
			case 3: new SparkParticle(at, Main.rand.NextVector2Circular(2.5f, 2.5f), rune.Color, power, 12).Emit(); break;
			case 4: new RoundGlowParticle(at, (Player.Center - at).SafeNormalize(Vector2.Zero) * 1.2f, rune.Color, power, 20).Emit(); break;
			default: new RoundGlowParticle(at, Main.rand.NextVector2Circular(0.5f, 0.5f), rune.Color, power, 28).Emit(); break;
		}
	}
}
