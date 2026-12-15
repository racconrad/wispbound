using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx;

/// <summary>Shadow orbs, crimson hearts and altars do not just vanish: they crack, draw in and burst.</summary>
public class BreakShow : ModSystem
{
	private const int Gather = 34, Life = 70;

	private struct Show
	{
		public Vector2 At;
		public Color Color;
		public bool Altar;
		public int Age;
	}

	private static readonly List<Show> shows = new();

	internal static void Add(Vector2 at, Color color, bool altar) {
		shows.Add(new Show { At = at, Color = color, Altar = altar });
		SoundEngine.PlaySound(SoundID.Item103 with { Pitch = -0.5f, Volume = 0.8f }, at);
		if (altar) GroundCrack.Open(at, color, true);
	}

	public override void OnWorldUnload() => shows.Clear();

	public override void PostUpdateEverything() {
		for (int i = shows.Count - 1; i >= 0; i--) {
			Show show = shows[i];
			if (show.Age < Gather) Draw(show);
			else if (show.Age == Gather) Burst(show);
			else if (show.Age % 3 == 0) Linger(show);
			if (++show.Age >= Life) shows.RemoveAt(i);
			else shows[i] = show;
		}
	}

	// Motes and shards are dragged in, closer and faster, around a shrinking ring.
	private static void Draw(in Show show) {
		float close = show.Age / (float)Gather;
		for (int i = 0; i < 3; i++) {
			Vector2 way = Main.rand.NextVector2CircularEdge(1f, 1f);
			float radius = MathHelper.Lerp(110f, 30f, close);
			new GlowParticle(show.At + way * radius, -way * (2f + 5f * close), show.Color, 0.55f, 12, 1f).Emit();
		}
		if (show.Age % 11 == 0) new RingParticle(show.At, show.Color, 90f * (1f - close) + 20f, 4f, 11).Emit();
		if (show.Age % 8 == 0) VfxShake.At(show.At, 1f + 2f * close);
	}

	private static void Burst(in Show show) {
		SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.3f }, show.At);
		SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = -0.4f, Volume = 0.6f }, show.At);
		VfxShake.At(show.At, show.Altar ? 9f : 7f);
		new GlowParticle(show.At, Vector2.Zero, Color.White, 2.8f, 10).Emit();
		new RingParticle(show.At, show.Color, 10f, 190f, 24).Emit();
		new RingParticle(show.At, Color.White, 6f, 110f, 18).Emit();
		for (int i = 0; i < 26; i++)
			new ShardParticle(show.At, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 9f) - Vector2.UnitY * 2f,
				show.Color, Main.rand.NextFloat(0.6f, 1.2f), 40, 0.95f, 0.18f).Emit();
		for (int i = 0; i < 14; i++)
			new SmokeParticle(show.At, Main.rand.NextVector2Circular(3f, 3f), Color.Lerp(show.Color, Color.Black, 0.6f), 0.6f, 2.2f, 50, 0.93f, -0.03f).Emit();
		if (show.Altar) GroundCrack.Open(show.At, show.Color, true);
	}

	// What was inside keeps rising for a moment.
	private static void Linger(in Show show) {
		Vector2 from = show.At + new Vector2(Main.rand.NextFloat(-22f, 22f), Main.rand.NextFloat(-6f, 10f));
		new SmokeParticle(from, new Vector2(0f, -1.6f), show.Color, 0.3f, 1f, 34, 0.96f, -0.02f, true).Emit();
	}
}

public class BreakShowTiles : GlobalTile
{
	public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem) {
		if (fail || effectOnly || Main.dedServ || Main.gameMenu || WorldGen.gen || type is not (TileID.ShadowOrbs or TileID.DemonAltar)) return;
		bool altar = type == TileID.DemonAltar;
		Tile tile = Main.tile[i, j];
		// Every cell of the piece breaks; only its top left one starts the show.
		if (tile.TileFrameX % (altar ? 54 : 36) != 0 || tile.TileFrameY % 36 != 0) return;
		// The second look of each is the crimson one.
		bool crimson = tile.TileFrameX >= (altar ? 54 : 36);
		Color color = crimson ? new Color(235, 60, 70) : new Color(165, 90, 255);
		if (altar && Main.hardMode) color = Blessed(WorldGen.altarCount % 3);
		BreakShow.Add(new Vector2(i * 16f + (altar ? 24f : 16f), j * 16f + 16f), color, altar);
	}

	// Cobalt or palladium, mythril or orichalcum, adamantite or titanium: the colour of the ore this altar gives.
	private static Color Blessed(int turn) => turn switch {
		0 => WorldGen.SavedOreTiers.Cobalt == TileID.Palladium ? new Color(255, 130, 70) : new Color(70, 140, 255),
		1 => WorldGen.SavedOreTiers.Mythril == TileID.Orichalcum ? new Color(255, 100, 220) : new Color(90, 220, 140),
		_ => WorldGen.SavedOreTiers.Adamantite == TileID.Titanium ? new Color(170, 190, 220) : new Color(255, 70, 90)
	};
}
