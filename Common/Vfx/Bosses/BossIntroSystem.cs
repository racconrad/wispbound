using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Wispbound.Common.Config;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Vanilla.Bosses;

namespace Wispbound.Common.Vfx.Bosses;

// The entrance of a boss, seen only on this client. Each boss has its own (BossIntroTable): a scene acted out
// around it (IntroScenes), how the screen is framed, how its name arrives, and its epithet.
public sealed class BossIntroSystem : ModSystem
{
	// The boss's separate parts stay hidden until Reveal, a moment before its entrance and its harmlessness end.
	private const int Duration = BossIntroGrace.Ticks, Reveal = 120;
	private const ulong Cooldown = 600;
	private const float Range = 2400f;

	private sealed class Intro
	{
		public int Who, Type, Age;
		public IntroProfile Look;
		public string Name, Epithet;
	}

	private static readonly List<Intro> Active = new();
	private static readonly Dictionary<int, ulong> LastByType = new();
	// The frame goes under the scene and the name over it; only the scene follows the world zoom.
	private static readonly GameInterfaceLayer[] Layers = {
		new LegacyGameInterfaceLayer("Wispbound: Boss Intro Frame", () => Draw(Config.BossIntroAnimation, (i, look) => BossIntroScreen.Frame(look, i.Age, Duration)), InterfaceScaleType.UI),
		new LegacyGameInterfaceLayer("Wispbound: Boss Intro Scene", () => Draw(Config.BossIntroAnimation, Scene), InterfaceScaleType.Game),
		new LegacyGameInterfaceLayer("Wispbound: Boss Intro Title", () => Draw(Config.BossIntroTitle, (i, look) => BossIntroScreen.Title(look, i.Name, i.Epithet, i.Age, Duration)), InterfaceScaleType.UI),
	};

	// The boss whose entrance is on screen, if any.
	public static NPC Showing => Active.Count > 0 ? Main.npc[Active[^1].Who] : null;

	// Asked for every NPC drawn each frame: no allocation and no config lookup unless an entrance is playing.
	public static bool Conceals(int type) {
		if (Active.Count == 0) return false;
		for (int i = 0; i < Active.Count; i++)
			if (Active[i].Type == type && Active[i].Age < Reveal) return Config.BossIntroAnimation;
		return false;
	}

	private static WispboundClientConfig Config => ModContent.GetInstance<WispboundClientConfig>();

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override void OnWorldLoad() => Reset();

	public override void OnWorldUnload() => Reset();

	private static void Reset() {
		Active.Clear();
		LastByType.Clear();
	}

	// The cooldown keeps the Eater's split heads and late-arriving clients from replaying it.
	public static void Start(NPC npc, Color color) {
		if (Main.dedServ || npc.IsABestiaryIconDummy || Active.Exists(i => i.Type == npc.type)) return;
		// A boss summoned across the world does not take over the screen of someone far from it.
		if (Main.LocalPlayer.Distance(npc.Center) > Range) return;
		if (LastByType.TryGetValue(npc.type, out ulong last) && Main.GameUpdateCount - last < Cooldown) return;
		LastByType[npc.type] = Main.GameUpdateCount;
		string key = "Mods.Wispbound.Intro." + BossIntroTable.Key(npc);
		Active.Add(new Intro {
			Who = npc.whoAmI, Type = npc.type, Look = BossIntroTable.For(npc, color), Name = npc.FullName,
			Epithet = Language.Exists(key) ? Language.GetTextValue(key) : "",
		});
	}

	public override void PostUpdateEverything() {
		for (int n = Active.Count - 1; n >= 0; n--) {
			Intro intro = Active[n];
			NPC npc = Main.npc[intro.Who];
			if (!npc.active || npc.type != intro.Type || intro.Age >= Duration) {
				Active.RemoveAt(n);
				continue;
			}
			Step(npc, intro);
		}
	}

	private static void Step(NPC npc, Intro intro) {
		int t = intro.Age++;
		Vector2 c = npc.Center;
		if (!Config.BossIntroAnimation || !VfxArt.Visible(c, 700f)) return;
		if (t == 0) VfxShake.At(c, 3f, 0.5f);
		if (t == Reveal) ImpactVfx.Drama(c, intro.Look.Color, 0.9f);
		if (t != intro.Look.Hit) return;
		SoundEngine.PlaySound(intro.Look.Sound, c);
		ImpactVfx.Drama(c, intro.Look.Color, 1.1f);
		VfxShake.BossIntro(c);
		for (int i = 0; i < 40; i++) {
			// Only the rainbow dust takes a colour; the others keep their own.
			Dust dust = Dust.NewDustPerfect(c, intro.Look.Dust, (i * MathHelper.TwoPi / 40f).ToRotationVector2() * Main.rand.NextFloat(5f, 12f),
				60, intro.Look.Dust == DustID.RainbowMk2 ? intro.Look.Color : default, 1.9f);
			dust.noGravity = true;
		}
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		int idx = layers.FindIndex(l => l.Name.Equals("Vanilla: Mouse Text"));
		if (idx >= 0) layers.InsertRange(idx, Layers);
	}

	private static bool Draw(bool enabled, Action<Intro, IntroProfile> part) {
		if (enabled && !Main.gameMenu && Active.Count > 0) part(Active[^1], Active[^1].Look);
		return true;
	}

	private static void Scene(Intro intro, IntroProfile look) =>
		look.Scene?.Invoke(new IntroStage(Main.spriteBatch, Main.npc[intro.Who], intro.Age, look.Color));
}
