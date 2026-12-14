using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Oracle;

namespace Wispbound.Content.NPCs.Bosses;

// The story, chapter by chapter. Each move is timed on Timer; the book reads its line as the move begins.
public partial class UnfinishedTale
{
	private enum Move { Prologue, Rest, Turn, InkRain, Inkwell, PageStorm, Bite, CurseA, CurseB }

	private static Move[] Pool(int chapter) => chapter switch {
		0 => new[] { Move.InkRain, Move.Inkwell },
		1 => new[] { Move.PageStorm, Move.Bite, Move.InkRain },
		2 => new[] { Move.CurseA, Move.CurseB, Move.PageStorm, Move.Inkwell },
		_ => new[] { Move.Bite, Move.PageStorm, Move.Inkwell, Move.CurseA, Move.CurseB, Move.InkRain },
	};

	// Paced for a fight right after the Eye of Cthulhu: long rests, a single wave per move, nothing that fills the screen.
	private int Length(Move move) => move switch {
		Move.Prologue => 150,
		Move.Rest => 85 - Chapter * 10,
		Move.Turn => 160,
		Move.InkRain => 120,
		Move.Inkwell => Chapter >= 2 ? 120 : 90,
		Move.PageStorm => 180,
		Move.Bite => BiteTicks * (Chapter >= 3 ? 2 : 1) + 20,
		_ => 150,
	};

	private const int BiteTicks = 60, BiteWindup = 26;

	private void Run() {
		Player p = Target;
		switch (Current) {
			case Move.Turn: TurnPage(); break;
			case Move.InkRain:
				if (Timer == 1) Charge(30);
				if (Timer == 30) InkRain(p);
				break;
			case Move.Inkwell:
				if (Timer == 1) Charge(50);
				if (Timer == 50 || Timer == 80 && Chapter >= 2) {
					Vector2 aim = NPC.DirectionTo(p.Center + p.velocity * 15f);
					for (int i = -1; i <= 1; i++) Spawn<OracleInk>(NPC.Center, aim.RotatedBy(i * 0.3f) * 7f, 0f, 0f);
					Play(Terraria.ID.SoundID.Item20 with { Pitch = -0.4f }, NPC.Center);
				}
				break;
			case Move.PageStorm:
				if (Timer == 10) {
					int count = Chapter >= 3 ? 7 : 5;
					for (int i = 0; i < count; i++)
						Spawn<OraclePage>(NPC.Center, Vector2.Zero, 70 + i * 16, 0f, p.whoAmI);
					Play(Terraria.ID.SoundID.Item32 with { Pitch = -0.2f }, NPC.Center);
					Burst(12);
				}
				break;
			case Move.Bite: Bite(p); break;
			case Move.CurseA: Thorns(p); break;
			case Move.CurseB: CursedInk(p); break;
		}
	}

	// A few drops hang above the reader, each lane shown, with a wide dry gap.
	private void InkRain(Player p) {
		int count = 7, dry = Main.rand.Next(1, count - 1);
		for (int i = 0; i < count; i++)
			if (Math.Abs(i - dry) > 1)
				Spawn<OracleInk>(p.Center + new Vector2((i - count / 2) * 110f, -420f), new Vector2(0f, 5.5f), 50 + i * 4, 1f);
		Play(Terraria.ID.SoundID.Item21 with { Pitch = -0.6f }, NPC.Center);
	}

	// The book snaps shut and lunges, two or three times; its lane is laid during the wind-up.
	private void Bite(Player p) {
		int t = Timer % BiteTicks;
		if (Timer >= Length(Move.Bite) - 20) { NPC.velocity *= 0.9f; return; }
		if (t < BiteWindup) {
			NPC.velocity *= 0.88f;
			NPC.localAI[2] = NPC.DirectionTo(p.Center + p.velocity * 10f).ToRotation();
			if (t == 1) Play(Terraria.ID.SoundID.Item103 with { Pitch = 0.4f, Volume = 0.6f }, NPC.Center);
		}
		else if (t == BiteWindup) {
			NPC.velocity = NPC.localAI[2].ToRotationVector2() * (13f + Chapter);
			Play(Terraria.ID.SoundID.ForceRoar with { Pitch = 0.3f }, NPC.Center);
			if (!Main.dedServ) VfxShake.Directional(NPC.Center, NPC.velocity, 4f);
		}
		else if (t > BiteTicks - 14) NPC.velocity *= 0.9f;
	}

	// Between chapters: every page is cleared, the book flips through itself and reads the new chapter's title.
	private void TurnPage() {
		if (Timer == 1) {
			if (Main.netMode != NetmodeID.MultiplayerClient)
				foreach (Projectile proj in Main.ActiveProjectiles)
					if (proj.hostile && proj.ModProjectile?.GetType().Namespace == typeof(OracleInk).Namespace) proj.Kill();
			Play(Terraria.ID.SoundID.Item103 with { Pitch = -0.5f, Volume = 1f }, NPC.Center);
			Play(Terraria.ID.SoundID.Roar with { Pitch = 0.4f, Volume = 0.6f }, NPC.Center);
			if (!Main.dedServ) {
				ImpactVfx.Drama(NPC.Center, Tint, 1.3f);
				VfxShake.BossPhase(NPC.Center);
			}
		}
		if (Timer % 12 == 0) {
			Play(Terraria.ID.SoundID.Item32 with { Pitch = 0.2f + Timer * 0.004f, Volume = 0.5f, MaxInstances = 4 }, NPC.Center);
			Burst(3);
		}
	}

	private void Charge(int ticks) {
		if (!Main.dedServ) VfxSheet.Oracle.PlayRow(FxRow.Charge, NPC.Center, ticks);
		Play(Terraria.ID.SoundID.Item8 with { Pitch = -0.4f }, NPC.Center);
	}

	// Loose pages thrown out of the book.
	private void Burst(int count) {
		if (Main.dedServ) return;
		for (int i = 0; i < count; i++)
			new SheetParticle(VfxSheet.Oracle, (int)FxRow.Cast * 6 + Main.rand.Next(6), 1, NPC.Center, Main.rand.NextVector2Circular(7f, 7f), Main.rand.NextFloat(6.28f),
				50, Color.White, 0.95f, 0.08f, spin: Main.rand.NextFloat(-0.15f, 0.15f)).Emit();
	}
}
