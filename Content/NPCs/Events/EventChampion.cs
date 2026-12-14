using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Common frame of the event mini-bosses. Each one brings its own movement and attacks.</summary>
public abstract class EventChampion : ModNPC
{
	/// <summary>ai[0] counts ticks in the current state, ai[1] is the state, ai[2] and ai[3] are free.</summary>
	protected int Timer => (int)NPC.ai[0];

	protected int State => (int)NPC.ai[1];

	protected bool SecondPhase => NPC.life < NPC.lifeMax * 0.5f;

	protected static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

	protected virtual SoundStyle? IntroSound => null;

	protected abstract void Act(Player target);

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = 2;
		// Telegraphs are drawn with the NPC and must show even while it is off screen.
		NPCID.Sets.MustAlwaysDraw[Type] = true;
	}

	protected void Stats(int width, int height, int life, int damage, int defense, int gold) {
		NPC.width = width;
		NPC.height = height;
		NPC.lifeMax = life;
		NPC.damage = damage;
		NPC.defense = defense;
		NPC.value = Item.buyPrice(gold: gold);
		NPC.aiStyle = -1;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.knockBackResist = 0f;
		NPC.npcSlots = 6f;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath6;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
		NPC.lifeMax = (int)(NPC.lifeMax * 0.65f * bossAdjustment * balance);
		NPC.damage = (int)(NPC.damage * 0.7f);
	}

	public override void AI() {
		NPC.TargetClosest(false);
		Player target = Main.player[NPC.target];
		if (target.dead || !target.active) {
			NPC.noTileCollide = true;
			NPC.velocity.Y -= 0.15f;
			NPC.EncourageDespawn(10);
			return;
		}
		if (NPC.localAI[2] == 0f) {
			NPC.localAI[2] = 1f;
			if (!Main.dedServ && IntroSound is SoundStyle intro)
				BossAudio.Play(intro, NPC.Center);
		}
		if (SecondPhase && NPC.localAI[3] == 0f) {
			NPC.localAI[3] = 1f;
			if (!Main.dedServ)
				BossAudio.Play(IntroSound ?? SoundID.Roar, NPC.Center);
		}
		Act(target);
		NPC.ai[0]++;
	}

	protected void Enter(int state) {
		NPC.ai[0] = -1f;
		NPC.ai[1] = state;
		if (Server)
			NPC.netUpdate = true;
	}

	protected void Face(float worldX) => NPC.direction = worldX >= NPC.Center.X ? 1 : -1;

	protected void Fire(int type, Vector2 from, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f) {
		if (Server)
			Projectile.NewProjectile(NPC.GetSource_FromAI(), from, velocity, type, damage, 0f, Main.myPlayer, ai0, ai1, ai2);
	}

	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = NPC.direction;
		NPC.frame.Y = (int)(++NPC.frameCounter / 10 % 2) * frameHeight;
	}

	public override void HitEffect(NPC.HitInfo hit) {
		if (Main.dedServ || NPC.life <= 0)
			return;
		for (int i = 0; i < 4; i++)
			Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, hit.HitDirection * 2f, -1f);
	}
}
