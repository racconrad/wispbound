using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;
using Wispbound.Common.Config;

namespace Wispbound.Common.Vanilla.Bosses
{
	// Extra attacks layered over a vanilla boss, whose own AI is never stopped. They are decided on the server and
	// every one is a projectile with its own warning, so clients need no extra sync. One extra attack at a time, in
	// rotation, each one staged (BossStage): wind-up, key moment, the attack.
	public abstract partial class BossPatternNPC : GlobalNPC
	{
		private const int OpeningGraceTicks = 180;
		private int wait = OpeningGraceTicks;
		private int step;
		private bool vanillaRan;
		private readonly System.Collections.Generic.List<(int Ticks, Action<NPC, Player> Run)> later = new();

		// These rewrite the bosses and reuse npc.ai for their own states, so the patterns stay out entirely.
		private static readonly string[] Overhauls = { "CalamityMod", "FargowiltasSouls", "InfernumMode" };

		protected abstract int BossType { get; }

		internal static bool Overhauled => Array.Exists(Overhauls, ModLoader.HasMod);

		public override bool IsLoadingEnabled(Mod mod) => !Overhauled;

		public override bool InstancePerEntity => true;

		public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == BossType;

		// Only runs when no PreAI replaced the vanilla AI, which covers overhauls not listed above.
		public override void AI(NPC npc) => vanillaRan = true;

		public override void PostAI(NPC npc) {
			bool vanilla = vanillaRan;
			vanillaRan = false;
			if (!vanilla || !WispboundWorldConfig.Now.BossAttacks) return;
			if (Main.netMode == NetmodeID.MultiplayerClient) return;
			Player target = Pick(npc);
			if (target == null || target.dead || Vector2.DistanceSquared(npc.Center, target.Center) > 2400f * 2400f || !CanAttack(npc)) return;
			Watch(npc, target);
			RunLater(npc, target);
			Drive(npc, target);
			// The pause before the next attack only counts while the boss is back to its normal fight.
			if (BossStage.Of(npc) != null) return;
			if (wait > 0) wait--;
			// A due attack is held until the boss stops doing something dangerous of its own.
			if (wait > 0 || !Calm(npc) || BossStage.Any()) return;
			wait = Interval(npc);
			Attack(npc, target, step++);
		}

		// strike runs at the key moment; strikeTicks is how long it takes to play out. Perform is the set piece,
		// for attacks that fill the screen; the rest say less, so those keep meaning something.
		protected void Perform(NPC npc, StageAct act, int strikeTicks, Action<NPC, Player> strike) => Stage(npc, act, Cue.Full, strikeTicks, strike);

		// Ordinary shots come out as the game's own do.
		protected void Plain(NPC npc, StageAct act, int strikeTicks, Action<NPC, Player> strike) => Stage(npc, act, Cue.Shot, strikeTicks, strike);

		// Charges and blows are told by the body.
		protected void Gesture(NPC npc, StageAct act, int strikeTicks, Action<NPC, Player> strike) => Stage(npc, act, Cue.Gesture, strikeTicks, strike);

		// Summons are told where the servants are about to appear.
		protected void Summon(NPC npc, StageAct act, int strikeTicks, Action<NPC, Player> strike) => Stage(npc, act, Cue.Summon, strikeTicks, strike);

		private void Stage(NPC npc, StageAct act, Cue cue, int strikeTicks, Action<NPC, Player> strike) {
			// A share of the boss's own pace, so its normal fight shows between moves, plus what this move needs to settle.
			wait = Interval(npc) / 4 + (cue == Cue.Full ? BossStage.Breather(act, strikeTicks) : strikeTicks / 5 + 20);
			BossStage.Start(npc, act, Theme(npc.type), strikeTicks, cue);
			Later(BossStage.LeadOf(cue), strike);
		}

		private static Color Theme(int type) => type switch {
			NPCID.KingSlime or NPCID.DukeFishron => new Color(80, 160, 255),
			NPCID.EaterofWorldsHead => new Color(170, 110, 220),
			NPCID.QueenBee or NPCID.Golem => new Color(255, 180, 50),
			NPCID.SkeletronHead => new Color(225, 215, 175),
			NPCID.Deerclops => new Color(170, 225, 255),
			NPCID.QueenSlimeBoss or NPCID.HallowBoss => new Color(255, 130, 230),
			NPCID.Spazmatism or NPCID.Plantera => new Color(130, 230, 70),
			NPCID.CultistBoss => new Color(120, 150, 255),
			NPCID.MoonLordCore => new Color(90, 240, 210),
			NPCID.DD2DarkMageT1 or NPCID.DD2DarkMageT3 => new Color(180, 110, 240),
			NPCID.DD2OgreT2 or NPCID.DD2OgreT3 => new Color(150, 200, 70),
			NPCID.DD2Betsy => new Color(255, 120, 60),
			_ => new Color(240, 60, 70),
		};

		// Steps that must aim at where the player is when they fire, not when the attack was chosen.
		protected void Later(int ticks, Action<NPC, Player> run) => later.Add((Math.Max(1, ticks), run));

		private void RunLater(NPC npc, Player target) {
			for (int i = 0; i < later.Count; i++) {
				(int ticks, Action<NPC, Player> run) = later[i];
				if (ticks > 1) {
					later[i] = (ticks - 1, run);
					continue;
				}
				later.RemoveAt(i--);
				run(npc, target);
			}
		}

		// Who the extra attacks are aimed at; none means hold them.
		protected virtual Player Pick(NPC npc) => npc.HasValidTarget ? Main.player[npc.target] : null;

		protected virtual bool CanAttack(NPC npc) => true;

		protected virtual bool Calm(NPC npc) => true;

		// Reactions to what the vanilla AI is doing right now.
		protected virtual void Watch(NPC npc, Player target) { }

		protected abstract int Interval(NPC npc);

		protected abstract void Attack(NPC npc, Player target, int step);

		protected static float Health(NPC npc) => npc.life / (float)npc.lifeMax;

		// riding: the dart stays on the boss while it charges and aims at the player when it launches
		internal static void Dart(NPC npc, int style, Vector2 position, Vector2 velocity, int delay, int damage, bool riding = false) =>
			Projectile.NewProjectile(npc.GetSource_FromAI(), position, velocity, ModContent.ProjectileType<BossDart>(),
				Scaled(npc, damage), 0f, Main.myPlayer, style, delay, riding ? npc.whoAmI + 1 : 0);

		internal static void Line(NPC npc, int style, Vector2 origin, Vector2 direction, float length, int delay, int damage) =>
			Projectile.NewProjectile(npc.GetSource_FromAI(), origin, direction, ModContent.ProjectileType<BossLine>(),
				Scaled(npc, damage), 0f, Main.myPlayer, style, delay, length);

		// A ray through a point whose two ends are always off screen.
		internal static void Across(NPC npc, int style, Vector2 through, Vector2 direction, int delay, int damage) =>
			Line(npc, style, through - direction * 2500f, direction, 5000f, delay, damage);

		// The boss visibly gathers itself before an attack (BossTell), so every strike has a lead-in.
		internal static void Tell(NPC npc, int ticks, int kind) =>
			Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<BossTell>(),
				0, 0f, Main.myPlayer, npc.whoAmI, ticks, kind);

		// The same, at a fixed spot and not on the boss.
		internal static void TellAt(NPC npc, Vector2 at, int ticks, int kind) =>
			Projectile.NewProjectile(npc.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<BossTell>(),
				0, 0f, Main.myPlayer, npc.whoAmI, ticks, kind);

		// The game multiplies hostile projectile damage by 2, 4 and 6 per difficulty; this softens Expert and Master.
		protected static int Scaled(NPC npc, int damage) =>
			npc.GetAttackDamage_ForProjectiles_MultiLerp(damage, damage * 0.8f, damage * 0.65f);

		// First floor below the point, or the point itself in open sky.
		internal static Vector2 Ground(Vector2 from) {
			int x = (int)(from.X / 16f), start = (int)(from.Y / 16f);
			for (int y = start; y < start + 40; y++)
				if (WorldGen.InWorld(x, y, 2) && (WorldGen.SolidTile(x, y) || Main.tile[x, y].HasTile && Main.tileSolidTop[Main.tile[x, y].TileType]))
					return new Vector2(from.X, y * 16f);
			return from + new Vector2(0f, 160f);
		}
	}
}
