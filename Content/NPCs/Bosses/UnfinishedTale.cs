using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;

namespace Wispbound.Content.NPCs.Bosses;

// The Oracle, after the Eye of Cthulhu: a cursed book that reads the fight aloud as a story in four chapters (Ink,
// Pages, the Curse, the Ending). Every chapter adds its own attacks; between chapters the book turns its pages.
// The internal name predates the redesign. ai[0]: chapter, ai[1]: move, ai[2]: ticks into the move, ai[3]: moves made.
[AutoloadBossHead]
public partial class UnfinishedTale : ModNPC
{
	internal const int ShotDamage = 9;
	private static readonly float[] ChapterEnds = { 0.72f, 0.45f, 0.18f };

	private int Chapter { get => (int)NPC.ai[0]; set => NPC.ai[0] = value; }
	private Move Current { get => (Move)(int)NPC.ai[1]; set => NPC.ai[1] = (int)value; }
	private int Timer { get => (int)NPC.ai[2]; set => NPC.ai[2] = value; }
	private int Step { get => (int)NPC.ai[3]; set => NPC.ai[3] = value; }
	private Player Target => Main.player[NPC.target];
	private Color Tint => WorldGen.crimson ? new Color(235, 80, 90) : new Color(165, 115, 240);

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = 8;
		NPCID.Sets.MPAllowedEnemies[Type] = true;
		NPCID.Sets.BossBestiaryPriority.Add(Type);
		NPCID.Sets.TrailCacheLength[Type] = 8;
		NPCID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		NPC.width = 86;
		NPC.height = 78;
		NPC.lifeMax = 3600;
		NPC.defense = 8;
		NPC.damage = 24;
		NPC.knockBackResist = 0f;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.aiStyle = -1;
		NPC.boss = true;
		NPC.npcSlots = 10f;
		NPC.value = Item.buyPrice(gold: 3);
		NPC.HitSound = SoundID.NPCHit15 with { Pitch = 0.3f };
		NPC.DeathSound = SoundID.NPCDeath6;
		NPC.SpawnWithHigherTime(30);
		Music = MusicID.Boss2;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
		NPC.lifeMax = (int)(NPC.lifeMax * 0.7f * bossAdjustment * balance);
		NPC.damage = (int)(NPC.damage * 0.75f);
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
		bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement($"Mods.Wispbound.Bestiary.{Name}"));

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
		cooldownSlot = ImmunityCooldownID.Bosses;
		return Current == Move.Bite;
	}

	public override void OnKill() => DownedBossSystem.MarkDowned(Name);

	public override void OnSpawn(Terraria.DataStructures.IEntitySource source) {
		Current = Move.Prologue;
		Timer = 0;
	}

	public override void AI() {
		NPC.TargetClosest(false);
		if (!NPC.HasValidTarget || Target.dead || Vector2.Distance(NPC.Center, Target.Center) > 5000f) {
			NPC.velocity.Y -= 0.4f;
			NPC.EncourageDespawn(60);
			return;
		}
		NPC.spriteDirection = NPC.direction = Target.Center.X > NPC.Center.X ? 1 : -1;
		Timer++;
		NPC.dontTakeDamage = Current is Move.Prologue or Move.Turn;
		if (Current != Move.Bite) Hover();
		Lighting.AddLight(NPC.Center, Tint.ToVector3() * 0.6f);
		Ambience();

		if (Current is not (Move.Turn or Move.Prologue) && Chapter < ChapterEnds.Length && NPC.life < NPC.lifeMax * ChapterEnds[Chapter]) {
			Chapter++;
			Begin(Move.Turn);
			return;
		}
		if (Current == Move.Prologue && Timer == 1 && !Main.dedServ) TaleNarration.Say("Opening");
		Run();
		if (Timer >= Length(Current)) Next();
	}

	// It keeps above and to the side of the reader, swaying like a page in a draught; faster in later chapters.
	private void Hover() {
		float side = NPC.Center.X < Target.Center.X ? -1f : 1f;
		float sway = MathF.Sin(Main.GameUpdateCount * 0.03f + NPC.whoAmI);
		Vector2 spot = Target.Center + new Vector2(side * 320f + sway * 90f, -200f + sway * 30f);
		if (Current is Move.Turn) spot = Target.Center + new Vector2(0f, -260f);
		Vector2 wanted = (spot - NPC.Center) * 0.04f;
		float limit = 6f + Chapter * 1.2f;
		if (wanted.Length() > limit) wanted = Vector2.Normalize(wanted) * limit;
		NPC.velocity = Vector2.Lerp(NPC.velocity, wanted, 0.07f);
	}

	private void Begin(Move move) {
		Current = move;
		Timer = 0;
		NPC.netUpdate = true;
		if (!Main.dedServ) TaleNarration.Say(NarrationKey(move));
	}

	private string NarrationKey(Move move) => move switch {
		Move.Turn => "Chapter" + Chapter,
		Move.CurseA or Move.CurseB => $"{(move == Move.CurseA ? "FirstCurse" : "SecondCurse")}{(WorldGen.crimson ? "Crimson" : "Corrupt")}",
		_ => move.ToString(),
	};

	// The next move is drawn from the chapter's pages, never the same one twice running.
	private void Next() {
		if (Current is not (Move.Turn or Move.Prologue or Move.Rest)) {
			Current = Move.Rest;
			Timer = 0;
			NPC.netUpdate = true;
			return;
		}
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		Move[] pool = Pool(Chapter);
		Move pick;
		do pick = pool[Main.rand.Next(pool.Length)]; while (pool.Length > 1 && (int)pick == (int)NPC.localAI[3]);
		NPC.localAI[3] = (int)pick;
		Step++;
		Begin(pick);
	}

	private void Spawn<T>(Vector2 at, Vector2 velocity, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f) where T : ModProjectile {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		Projectile.NewProjectile(NPC.GetSource_FromAI(), at, velocity, ModContent.ProjectileType<T>(), ShotDamage, 0f, Main.myPlayer, ai0, ai1, ai2);
	}

	private static void Play(SoundStyle sound, Vector2 at) {
		if (!Main.dedServ) SoundEngine.PlaySound(sound, at);
	}
}
