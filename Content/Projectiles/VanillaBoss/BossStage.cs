using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.VanillaBoss;

// How a boss moves while it winds up. Each one also has its own particles.
public enum StageAct { Rise, Shake, Spin, Recoil, Mark }

public enum StageBeat { Windup, Strike }

// How loudly an attack is announced: not at all, by the body, by what is summoned, or as a set piece.
public enum Cue { Shot, Gesture, Summon, Full }

// One staged attack: the boss winds up, the moment lands and the attack plays out, all while the boss carries on as usual.
// It is a projectile so every client runs the same timeline.
// ai[0]: boss index, ai[1]: colour as 0xRRGGBB, ai[2]: strike ticks * 32 + cue * 8 + act.
public partial class BossStage : ModProjectile
{
	public const int Windup = 75;
	private static readonly BossStage[] stages = new BossStage[Main.maxNPCs];

	private int Boss => (int)Projectile.ai[0];
	private int StrikeTicks => (int)Projectile.ai[2] / 32;
	public Cue Cue => (Cue)((int)Projectile.ai[2] / 8 % 4);
	public int Lead => LeadOf(Cue);
	public static int LeadOf(Cue cue) => cue switch { Cue.Full => Windup, Cue.Shot => 10, _ => 35 };
	public StageAct Act => (StageAct)((int)Projectile.ai[2] % 8);
	public int Age => (int)Projectile.localAI[0];
	public StageBeat Beat => Age < Lead ? StageBeat.Windup : StageBeat.Strike;

	// How long the next move waits once this one has played out: a quick shot flows straight on, a screen-wide one needs room.
	public static int Breather(StageAct act, int strikeTicks) => strikeTicks / 5 + act switch {
		StageAct.Recoil => 10,
		StageAct.Mark => 25,
		StageAct.Shake => 40,
		StageAct.Rise => 55,
		_ => 70,
	};

	public override string Texture => "Terraria/Images/Extra_98";

	public static BossStage Of(NPC npc) =>
		stages[npc.whoAmI] is { } stage && stage.Projectile.active && stage.Projectile.ModProjectile == stage && stage.Boss == npc.whoAmI
			? stage : null;

	// Only one boss performs at a time, so two attacks never overlap.
	public static bool Any() {
		foreach (NPC npc in Main.ActiveNPCs)
			if (Of(npc) != null) return true;
		return false;
	}

	// Server or single player only. A new stage replaces whatever the boss was doing.
	public static void Start(NPC npc, StageAct act, Color color, int strikeTicks, Cue cue = Cue.Full) {
		Of(npc)?.Projectile.Kill();
		int index = Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<BossStage>(),
			0, 0f, Main.myPlayer, npc.whoAmI, color.R << 16 | color.G << 8 | color.B, strikeTicks * 32 + (int)cue * 8 + (int)act);
		if (index < Main.maxProjectiles) stages[npc.whoAmI] = Main.projectile[index].ModProjectile as BossStage;
	}

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 4000;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 2;
		Projectile.netImportant = true;
		Projectile.hide = true;
	}

	public override bool? CanDamage() => false;

	public override void AI() {
		NPC npc = Main.npc[Boss];
		if (!npc.active) {
			Projectile.Kill();
			return;
		}
		int total = Lead + StrikeTicks;
		if (Age == 0) Projectile.timeLeft = total + 2;
		stages[Boss] = this;
		Projectile.Center = npc.Center;
		if (!Main.dedServ) Show(npc);
		if (++Projectile.localAI[0] >= total) Projectile.Kill();
	}
}
