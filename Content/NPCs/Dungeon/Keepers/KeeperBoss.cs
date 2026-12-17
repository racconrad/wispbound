using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Kit = Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Dungeon.Keepers;

// A boss of the dungeon: hovers over its target, attacks on a rhythm, and changes phase at set shares of life with a short
// invulnerable scene. Subclasses choose the attacks. Art is the game's own sprite for the NPC in Look, unless Look is 0
// and the subclass ships its own texture next to its class.
public abstract class KeeperBoss : ModNPC
{
	protected virtual int Look => 0;
	protected virtual int Frames => Main.npcFrameCount[Look];
	protected abstract int Life { get; }
	protected abstract int Armor { get; }
	protected abstract int Contact { get; }
	// Life shares at which phases 1 and 2 begin.
	protected abstract float[] Turns { get; }
	protected abstract int Gap(int phase);
	protected abstract void Attack();
	protected virtual bool Still => false;
	protected virtual void PhaseChanged(int phase) { }

	public override string Texture => Look > 0 ? "Terraria/Images/NPC_" + Look : base.Texture;
	protected const int SceneTicks = 90;

	protected int Phase { get => (int)NPC.ai[3]; set => NPC.ai[3] = value; }
	protected ref float Timer => ref NPC.ai[1];
	protected bool Scene { get => NPC.ai[0] == 1f; set => NPC.ai[0] = value ? 1f : 0f; }
	protected Player Target => Main.player[NPC.target];

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = Frames;
		NPCID.Sets.MPAllowedEnemies[Type] = true;
		NPCID.Sets.BossBestiaryPriority.Add(Type);
	}

	public override void SetDefaults() {
		NPC.width = NPC.height = 80;
		NPC.lifeMax = Life;
		NPC.defense = Armor;
		NPC.damage = Contact;
		NPC.knockBackResist = 0f;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.aiStyle = -1;
		NPC.boss = true;
		NPC.npcSlots = 10f;
		NPC.value = Item.buyPrice(gold: 12);
		NPC.HitSound = SoundID.NPCHit2;
		NPC.DeathSound = SoundID.NPCDeath6;
		Music = MusicID.Boss4;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) =>
		NPC.lifeMax = (int)(NPC.lifeMax * 0.7f * balance * bossAdjustment);

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
		cooldownSlot = ImmunityCooldownID.Bosses;
		return true;
	}

	public override void OnKill() => DownedBossSystem.MarkDowned(Name);

	public override void BossLoot(ref int potionType) => potionType = ItemID.GreaterHealingPotion;

	public override void AI() {
		NPC.TargetClosest(false);
		if (!NPC.HasValidTarget || Target.dead) {
			NPC.velocity.Y -= 0.25f;
			NPC.EncourageDespawn(10);
			return;
		}
		int wanted = NPC.life < NPC.lifeMax * Turns[1] ? 2 : NPC.life < NPC.lifeMax * Turns[0] ? 1 : 0;
		if (wanted > Phase && !Scene && Main.netMode != NetmodeID.MultiplayerClient) {
			Scene = true;
			Timer = 0;
			NPC.netUpdate = true;
		}
		NPC.dontTakeDamage = Scene;
		Timer++;
		if (Scene) {
			NPC.velocity *= 0.9f;
			if (Timer == 1 && !Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
				Kit.VfxShake.BossIntro(NPC.Center);
			}
			if (Timer >= SceneTicks) {
				Phase = wanted;
				Scene = false;
				Timer = 0;
				PhaseChanged(wanted);
				NPC.netUpdate = true;
			}
			return;
		}
		if (!Still) {
			Vector2 want = Target.Center + new Vector2(System.MathF.Sin(Main.GameUpdateCount * 0.012f) * 300f, -260f);
			NPC.velocity = (NPC.velocity * 20f + (want - NPC.Center).SafeNormalize(Vector2.Zero) * MathHelper.Min(6f, (want - NPC.Center).Length() * 0.1f)) / 21f;
		}
		if (Timer >= Gap(Phase) && Main.netMode != NetmodeID.MultiplayerClient) {
			Timer = 0;
			Attack();
			NPC.netUpdate = true;
		}
		Lighting.AddLight(NPC.Center, 0.4f, 0.5f, 0.8f);
	}

	// Projectile damage handed to the game, halved from what the attack table says.
	protected void Spawn<T>(Vector2 at, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f) where T : ModProjectile =>
		Projectile.NewProjectile(NPC.GetSource_FromAI(), at, velocity, ModContent.ProjectileType<T>(), damage / 2, 0f, Main.myPlayer, ai0, ai1, ai2);

	protected static Vector2 Floor(Vector2 from) => global::Wispbound.Content.Projectiles.Boss.Mire.MireMath.Floor(from);
}
