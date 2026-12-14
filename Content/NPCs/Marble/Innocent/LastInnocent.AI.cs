using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Kit = Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Marble.Innocent;

public partial class LastInnocent
{
	private enum Act : byte { Drift, Thrust, Veil, Gaze, Snakes, Weep, Rain, Constellation, Shatter, Form, Spit }

	// On arrival her pieces rise from the floor scattered and turning, and are pulled together by the gold threads.
	private const int FormTicks = 110;

	// Three phases: shy (her guardians only), unveiled (from two thirds: the gaze, her tears and the spear's copies) and
	// shattered (from one third: every attack, faster, and some of them two at once). Each change is a short scene.
	private static readonly Act[][] PhaseActs = {
		new[] { Act.Thrust, Act.Veil, Act.Snakes, Act.Spit, Act.Rain },
		new[] { Act.Thrust, Act.Veil, Act.Snakes, Act.Spit, Act.Weep, Act.Rain, Act.Constellation },
		// The petrifying gaze is kept for the last phase.
		new[] { Act.Thrust, Act.Veil, Act.Gaze, Act.Snakes, Act.Spit, Act.Weep, Act.Rain, Act.Constellation },
	};
	private const int ShatterTicks = 120;

	private const int DriftTicks = 50;
	private const int GazeOpen = 70, GazeStrike = 82, WeepWarn = 40;
	internal const float GazeReach = 1100f;

	private Act State { get => (Act)NPC.ai[0]; set => NPC.ai[0] = (float)value; }
	private ref float Timer => ref NPC.ai[1];
	private ref float Step => ref NPC.ai[2];
	private int Phase { get => (int)NPC.ai[3]; set => NPC.ai[3] = value; }
	private bool Wrath => Phase == 2;
	private int Last { get => (int)NPC.localAI[3]; set => NPC.localAI[3] = value; }
	private Player Target => Main.player[NPC.target];

	private int Length(Act act) {
		if (act == Act.Shatter) return ShatterTicks;
		if (act == Act.Form) return FormTicks + 20;
		// The mirror veil keeps its own slow pace in every phase: one reflection at a time.
		if (act == Act.Veil) return 30 + MirrorCount * MirrorGap + 40;
		int ticks = act switch { Act.Thrust => 20 + InnocentSpearProj.Chase + InnocentSpearProj.Aim + InnocentSpearProj.Dash + 10, Act.Spit => 130, Act.Gaze => 100, Act.Snakes => 130, Act.Weep => 130, Act.Rain => 110,
			Act.Constellation => 120, _ => Phase == 0 ? DriftTicks : DriftTicks / 2 };
		return Phase switch { 2 => ticks * 2 / 3, 1 => ticks * 5 / 6, _ => ticks };
	}

	public override void AI() {
		NPC.TargetClosest(false);
		if (!NPC.HasValidTarget || Target.dead || Vector2.DistanceSquared(Target.Center, NPC.Center) > 3000f * 3000f) {
			NPC.velocity.Y -= 0.25f;
			NPC.EncourageDespawn(10);
			return;
		}
		int wanted = NPC.life < NPC.lifeMax / 3 ? 2 : NPC.life < NPC.lifeMax * 2 / 3 ? 1 : 0;
		if (wanted > Phase && State != Act.Shatter && Main.netMode != NetmodeID.MultiplayerClient) {
			Phase = wanted;
			State = Act.Shatter;
			Timer = 0;
			NPC.netUpdate = true;
		}
		NPC.dontTakeDamage = State is Act.Shatter or Act.Form;
		TickFx();
		Hover();
		Timer++;
		switch (State) {
			case Act.Thrust: Thrust(); break;
			case Act.Veil: VeilSweep(); break;
			case Act.Gaze: Gaze(); break;
			case Act.Snakes: Snakes(); break;
			case Act.Weep: Weep(); break;
			case Act.Rain: Rain(); break;
			case Act.Constellation: Constellation(); break;
			case Act.Shatter: ShatterScene(); break;
			case Act.Form: FormScene(); break;
			case Act.Spit: Spit(); break;
		}
		// In the last phase a second guardian strikes during the spear's thrust.
		if (Wrath && State is Act.Thrust && Timer == 20) Snakes(force: true);
		if (Timer >= Length(State) && Main.netMode != NetmodeID.MultiplayerClient) Next();
		Lighting.AddLight(NPC.Center, 0.9f, 0.75f, 0.4f);
	}

	// A random guardian each time, never the same twice in a row; after the gaze the spear always follows from phase 2.
	private void Next() {
		Act done = State;
		if (done == Act.Drift) {
			Act[] pool = PhaseActs[Phase];
			Act pick;
			do pick = pool[Main.rand.Next(pool.Length)]; while (pool.Length > 1 && (int)pick == Last);
			State = pick;
			Last = (int)pick;
			Step++;
		}
		else State = done == Act.Gaze ? Act.Thrust : Act.Drift;
		Timer = 0;
		NPC.netUpdate = true;
	}

	public override void OnSpawn(Terraria.DataStructures.IEntitySource source) {
		State = Act.Form;
		Timer = 0;
	}

	private void FormScene() {
		NPC.velocity *= 0.85f;
		if (Timer == 1 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Item69 with { Pitch = -0.4f, Volume = 0.7f }, NPC.Center);
		if (Timer < FormTicks) {
			Gather(NPC.Center, 220f);
			if (!Main.dedServ && Timer % 20 == 0) SoundEngine.PlaySound(SoundID.Tink with { Pitch = -0.3f + Timer / (float)FormTicks }, NPC.Center);
		}
		if (Timer == FormTicks && !Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.2f }, NPC.Center);
			SoundEngine.PlaySound(SoundID.Item122 with { Pitch = 0.2f, Volume = 0.6f }, NPC.Center);
			Kit.ImpactVfx.Drama(NPC.Center, GoldLight, 1.2f);
			Kit.VfxShake.BossIntro(NPC.Center);
			Cue(NPC.Center, 150f);
			Echo();
			flash = 1f;
		}
	}

	// The phase change: she cries out, her pieces burst apart and the threads pull them back further than before.
	private void ShatterScene() {
		NPC.velocity *= 0.9f;
		if (Timer == 1 && !Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.3f }, NPC.Center);
			SoundEngine.PlaySound(SoundID.NPCDeath43 with { Pitch = 0.4f, Volume = 0.8f }, NPC.Center);
			global::Wispbound.Common.Vfx.Kit.ImpactVfx.Drama(NPC.Center, GoldLight, 1.4f);
			global::Wispbound.Common.Vfx.Kit.VfxShake.At(NPC.Center, 9f);
			Shatter(30);
			Echo();
			Cue(NPC.Center, 160f);
		}
		if (Timer == 1) Announce(Phase == 1 ? "Mods.Wispbound.Marble.InnocentUnveiled" : "Mods.Wispbound.Marble.InnocentWrath");
		if (!Main.dedServ && Timer % 20 == 10)
			new global::Wispbound.Common.Vfx.Kit.RingParticle(NPC.Center, GoldLight, 20f, 260f, 26).Emit();
	}

	// She keeps above and a little to the side of her prey, swaying like something held up by threads.
	private void Hover() {
		float t = Main.GameUpdateCount * 0.02f;
		float side = MathF.Sin(t * 0.7f) * 220f;
		Vector2 goal = Target.Center + new Vector2(side, -220f + MathF.Sin(t * 1.9f) * 30f);
		if (State is Act.Veil or Act.Spit) goal = Target.Center + new Vector2(Math.Sign(NPC.Center.X - Target.Center.X + 0.1f) * 460f, -300f);
		float speed = State is Act.Gaze or Act.Weep ? 2f : State is Act.Veil or Act.Spit ? 11f : Wrath ? 9f : 7f;
		Vector2 delta = goal - NPC.Center;
		NPC.velocity = Vector2.Lerp(NPC.velocity, delta.SafeNormalize(Vector2.Zero) * Math.Min(speed, delta.Length() * 0.05f), 0.08f);
		NPC.direction = NPC.spriteDirection = Target.Center.X >= NPC.Center.X ? 1 : -1;
	}

	private void Spawn<T>(Vector2 at, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f) where T : ModProjectile {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		Projectile.NewProjectile(NPC.GetSource_FromAI(), at, velocity, ModContent.ProjectileType<T>(), damage, 0f, Main.myPlayer, ai0, ai1, NPC.whoAmI);
	}

	// The spear aims at the prey, then lunges out along that line and comes back to her.
	// The spear leaves her hand and whirls on itself after the prey, then stops, aims and dashes through.
	private void Thrust() {
		if (Timer < 20) Gather(SpearRest, 90f);
		if (Timer < 20 && !Main.dedServ) Kit.PartVfx.Charge(SpearRest, global::Wispbound.Common.Vfx.VfxStyle.Shard, GoldLight, Timer / 20f, 50f);
		if (Timer != 20) return;
		Spawn<InnocentSpearProj>(SpearRest, (Target.Center - SpearRest).SafeNormalize(Vector2.UnitY) * 4f, 36, 3f, Phase);
		if (Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.5f, Volume = 0.5f }, SpearRest);
		Cue(SpearRest);
		Echo(0.7f);
	}

	// Mirror veil: she draws back and her veil settles over her. One gold reflection of her appears beside the prey at a
	// time, shows its lane, lunges and fades before the next appears, always from a side, never from above or below.
	private const int MirrorGap = 75;
	private int MirrorCount => Phase >= 1 ? 3 : 2;

	private void VeilSweep() {
		if (Timer < 30 && !Main.dedServ) Kit.PartVfx.Charge(HeadPos, global::Wispbound.Common.Vfx.VfxStyle.Shard, GoldLight, Timer / 30f, 70f);
		if (Timer < 30 || (Timer - 30) % MirrorGap != 0 || (Timer - 30) / MirrorGap >= MirrorCount) return;
		int i = (int)(Timer - 30) / MirrorGap;
		float side = (i % 2 == 0 ? 1f : -1f) * (Main.rand.NextBool() ? 1f : -1f);
		Vector2 spot = Target.Center + new Vector2(side * 320f, Main.rand.NextFloat(-60f, 20f));
		Spawn<InnocentEcho>(spot, Vector2.Zero, 36, 55);
		if (!Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item122 with { Pitch = 0.4f, Volume = 0.5f }, NPC.Center);
			Echo(0.5f);
		}
	}

	// She draws back and spits snakes in volleys of three; each bursts up from the floor where it lands.
	private void Spit() {
		if (Timer < 30 && !Main.dedServ) Kit.PartVfx.Charge(HeadPos, global::Wispbound.Common.Vfx.VfxStyle.Shard, GoldLight, Timer / 30f, 60f);
		if (Timer < 30 || Timer > 115 || Timer % (Wrath ? 16 : 24) != 6) return;
		Vector2 mouth = HeadPos + new Vector2(0f, 30f);
		float vx = Math.Clamp((Target.Center.X - mouth.X) / 45f, -10f, 10f);
		for (int k = -1; k <= 1; k++)
			Spawn<InnocentSnakeSpit>(mouth, new Vector2(vx + k * 3f, -4.5f - Math.Abs(k) * 1.5f), 32);
		if (Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.NPCHit41 with { Pitch = 0.6f, Volume = 0.5f, MaxInstances = 3 }, mouth);
		Echo(0.3f);
	}

	// The veil is drawn back: whoever is looking at her when her eyes open is turned to stone for a moment.
	private void Gaze() {
		if (Timer == 1 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.4f, Volume = 0.8f }, NPC.Center);
		if (Timer < GazeOpen) { Gather(HeadPos, 140f); Gather(HeadPos, 260f); }
		if (!Main.dedServ && Timer < GazeOpen && Timer % 20 == 0) SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.6f + Timer / (float)GazeOpen, Volume = 0.6f }, NPC.Center);
		if (Timer < GazeOpen && !Main.dedServ) Kit.PartVfx.Charge(HeadPos, global::Wispbound.Common.Vfx.VfxStyle.Shard, GoldLight, Timer / (float)GazeOpen, 110f);
		if (Timer == GazeOpen && !Main.dedServ) {
			Kit.ImpactVfx.Drama(HeadPos, GoldLight, 1.1f);
			Cue(HeadPos, 90f);
			Echo();
			Kit.VfxShake.Cue(NPC.Center);
			global::Wispbound.Common.Resonance.ResonanceVisualSystem.AddRing(HeadPos, GoldLight, 260f, pixel: true);
			SoundEngine.PlaySound(SoundID.Item122 with { Pitch = 0.3f, Volume = 0.6f }, NPC.Center);
		}
		if (Timer != GazeStrike || Main.dedServ) return;
		Player me = Main.LocalPlayer;
		bool facing = me.direction == Math.Sign(NPC.Center.X - me.Center.X);
		if (!me.dead && facing && Vector2.DistanceSquared(me.Center, NPC.Center) < GazeReach * GazeReach)
			me.AddBuff(BuffID.Stoned, Wrath ? 120 : 80);
	}

	// A fist of snakes bursts from the floor under the prey; more fists in later phases.
	private void Snakes(bool force = false) {
		if (force) { Fist(35f); return; }
		if (Timer == 20 || Timer == 60 && Phase >= 1 || Timer == 100 && Wrath) Fist(Phase >= 1 ? 34f : 42f);
	}

	private void Fist(float warn) {
		Vector2 floor = Floor(Target.Bottom + new Vector2(Target.velocity.X * 12f, 0f));
		Spawn<InnocentSnakeBite>(floor - new Vector2(0f, 28f), Vector2.Zero, 40, 1f, warn);
	}

	// The first solid floor at or below a point.
	private static Vector2 Floor(Vector2 at) {
		int x = (int)(at.X / 16f), y = (int)(at.Y / 16f);
		for (int j = y; j < y + 30 && WorldGen.InWorld(x, j, 2); j++) {
			Tile tile = Main.tile[x, j];
			if (tile.HasUnactuatedTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType])) return new Vector2(at.X, j * 16f);
		}
		return at;
	}

	// She weeps: her pieces drift apart and shed a turning ring of marble shards.
	private void Weep() {
		// A longer wind-up with the four lanes of the first volley shown (drawn in LastInnocent.Draw.cs).
		if (Timer < WeepWarn) Gather(NPC.Center, 160f);
		if (Timer < WeepWarn && !Main.dedServ) Kit.PartVfx.Charge(NPC.Center, global::Wispbound.Common.Vfx.VfxStyle.Shard, GoldLight, Timer / (float)WeepWarn, 90f);
		if (Timer == WeepWarn && !Main.dedServ) {
			SoundEngine.PlaySound(SoundID.NPCDeath43 with { Pitch = 0.6f, Volume = 0.6f }, NPC.Center);
			Kit.PartVfx.Cast(NPC.Center, Vector2.UnitY, global::Wispbound.Common.Vfx.VfxStyle.Shard, GoldLight, 1.2f);
			Echo(0.8f);
		}
		if (Timer < WeepWarn || Timer > Length(Act.Weep) - 20 || Timer % (Wrath ? 6 : 9) != 0) return;
		float turn = Timer * 0.11f;
		for (int i = 0; i < 4; i++) {
			Vector2 dir = (turn + i * MathHelper.PiOver2).ToRotationVector2();
			Spawn<InnocentShardProj>(NPC.Center + dir * 40f, dir * 5f, 28);
		}
	}

	// Copies of the spear fall from above onto marked lanes.
	private void Rain(bool force = false) {
		if (force) {
			for (int i = -2; i <= 2; i++) Spawn<InnocentSpearProj>(new Vector2(Target.Center.X + i * 90f, Target.Center.Y - 520f), Vector2.UnitY, 36, 1f);
			return;
		}
		if (Timer is not (15 or 35 or 55 or 75)) return;
		float x = Target.Center.X + ((int)Timer - 45) * 4f + Target.velocity.X * 30f;
		Spawn<InnocentSpearProj>(new Vector2(x, Target.Center.Y - 520f), Vector2.UnitY, 36, 1f);
	}

	private static void Announce(string key) {
		if (Main.netMode == NetmodeID.Server)
			Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey(key), GoldLight);
		else if (Main.netMode == NetmodeID.SinglePlayer)
			Main.NewText(Terraria.Localization.Language.GetTextValue(key), GoldLight);
	}

	// Phantom copies of her spear ring the prey, each marked by its line, and strike inward one after another.
	private void Constellation() {
		if (Timer < 10 && !Main.dedServ) Kit.PartVfx.Charge(SpearRest, global::Wispbound.Common.Vfx.VfxStyle.Shard, GoldLight, Timer / 10f, 80f);
		if (Timer != 10) return;
		int count = Wrath ? 8 : 6;
		for (int i = 0; i < count; i++) {
			Vector2 dir = (i * MathHelper.TwoPi / count + Main.rand.NextFloat(0.3f)).ToRotationVector2();
			Spawn<InnocentSpearProj>(Target.Center + dir * 320f, -dir, 36, 2f, i * 8f);
		}
		if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item105 with { Pitch = 0.3f }, Target.Center);
	}
}
