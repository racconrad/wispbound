using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems;

// Writes every hitch to client.log with what was going on, so a stutter can be traced instead of guessed.
// Off until /event lagmeter.
public class LagMeter : ModSystem
{
	private const double Hitch = 80.0, Quiet = 1000.0;
	private const int MaxReports = 200;

	internal static bool Enabled;

	private static readonly Stopwatch Clock = Stopwatch.StartNew();
	private double lastFrame, lastReport, update, draw;
	private int gen0, gen2, reports, frames, assets;
	private long read;
	private TimeSpan paused;

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override void Load() {
		On_Main.DoUpdate += TimeUpdate;
		On_Main.DoDraw += TimeDraw;
	}

	public override void Unload() {
		On_Main.DoUpdate -= TimeUpdate;
		On_Main.DoDraw -= TimeDraw;
	}

	private void TimeUpdate(On_Main.orig_DoUpdate orig, Main self, ref GameTime gameTime) {
		if (!Enabled) {
			orig(self, ref gameTime);
			return;
		}
		double start = Clock.Elapsed.TotalMilliseconds;
		orig(self, ref gameTime);
		update = Clock.Elapsed.TotalMilliseconds - start;
	}

	private void TimeDraw(On_Main.orig_DoDraw orig, Main self, GameTime gameTime) {
		if (!Enabled) {
			orig(self, gameTime);
			return;
		}
		double start = Clock.Elapsed.TotalMilliseconds;
		orig(self, gameTime);
		double now = Clock.Elapsed.TotalMilliseconds;
		draw = now - start;
		Report(now);
	}

	// Bytes this process has asked the disks for; zero where the system does not say.
	private static long BytesRead() {
		const string Counters = "/proc/self/io";
		if (!File.Exists(Counters)) return 0;
		foreach (string line in File.ReadLines(Counters))
			if (line.StartsWith("rchar: ", StringComparison.Ordinal)) return long.Parse(line.AsSpan(7));
		return 0;
	}

	private void Report(double now) {
		double frame = now - lastFrame;
		lastFrame = now;
		int new0 = GC.CollectionCount(0), new2 = GC.CollectionCount(2);
		bool playing = !Main.gameMenu && !Main.gamePaused && Main.hasFocus;
		bool hitch = playing && frame > Hitch && reports < MaxReports && now - lastReport > Quiet;
		// Read a few times a second, and on a hitch: what was loaded while the frame stalled.
		int loaded = assets;
		long bytes = read;
		TimeSpan stopped = paused;
		if (hitch || ++frames % 15 == 0) {
			assets = Main.Assets.LoadedAssets;
			read = BytesRead();
			paused = GC.GetTotalPauseDuration();
		}
		if (hitch) {
			reports++;
			int npcs = 0, shots = 0;
			foreach (NPC _ in Main.ActiveNPCs) npcs++;
			foreach (Projectile _ in Main.ActiveProjectiles) shots++;
			Mod.Logger.Info($"Hitch {frame:0} ms (update {update:0}, draw {draw:0}), {(now - lastReport) / 1000:0}s after the last, "
				+ $"GC +{new0 - gen0}/+{new2 - gen2}, heap {GC.GetTotalMemory(false) >> 20} MB, npcs {npcs}, shots {shots}, "
				+ $"hardmode {Main.hardMode}, chat {Main.LocalPlayer.talkNPC}, game assets loaded +{assets - loaded}, "
				+ $"read {(read - bytes) / 1024} KB, GC paused {(paused - stopped).TotalMilliseconds:0} ms");
			lastReport = now;
		}
		gen0 = new0;
		gen2 = new2;
	}
}
