using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;

namespace Wispbound.Content.NPCs.Abyss
{
	// The chest of the granite armour and the clock of its dance. The other pieces are NPCs of their own.
	// ai[0] phase flag for the effects (0/1), ai[1] step counter (-1 while the pieces assemble),
	// ai[2] ticks into the step, ai[3] dance stage.
	[AutoloadBossHead]
	public partial class HollowSovereign : ModNPC
	{
		private Step step = new(Move.Rest, Move.Rest, 60);
		private Vector2 markHand;
		private Vector2 markSword;
		private Vector2 markBody;
		private Vector2 lean;
		private Vector2 handPos;
		private Vector2 swordPos;
		private float tilt;
		private float flash;
		private int piecesWhole;
		private int limbsWhole;
		private bool handAlive;
		private bool swordAlive;
		private bool headAlive;
		private bool shouldersAlive;

		internal bool Assembling => NPC.ai[1] < 0f;
		internal int Counter => (int)NPC.ai[1];
		internal int Timer => (int)NPC.ai[2];
		internal int StepTimer => Timer;
		internal int Stage => (int)NPC.ai[3];
		internal Step CurrentStep => step;
		internal Vector2 MarkHand => markHand;
		internal Vector2 MarkSword => markSword;
		internal Vector2 MarkBody => markBody;
		// How far the chest leans, in radians: pieces hang off it, so they follow the body's motion.
		internal float Tilt => tilt;
		internal Player TargetPlayer => HasTarget() ? Main.player[NPC.target] : null;

		// A piece landing a blow pushes the chest back, and the pieces hanging off it swing with it.
		internal void Recoil(Vector2 impulse) => NPC.velocity += impulse;

		// A move that comes back alternates its side from one lap of the dance to the next.
		internal int Side(Move move) => (Counter / SovereignRules.DanceLength(0) + (int)move) % 2 == 0 ? 1 : -1;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
		}

		public override void SetDefaults() {
			NPC.width = 84;
			NPC.height = 82;
			NPC.lifeMax = 11000;
			NPC.defense = 14;
			NPC.damage = 44;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.aiStyle = -1;
			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.value = Item.buyPrice(gold: 6);
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = BossAudio.HollowSovereignDeath;
			NPC.SpawnWithHigherTime(30);
			Music = MusicID.Boss1;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
			NPC.lifeMax = (int)(NPC.lifeMax * 0.65f * bossAdjustment * balance);
			NPC.damage = (int)(NPC.damage * 0.7f);
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange([
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,
				new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.HollowSovereign"),
			]);
		}

		public override void SendExtraAI(BinaryWriter writer) {
			writer.WriteVector2(markHand);
			writer.WriteVector2(markSword);
			writer.WriteVector2(markBody);
			writer.Write((byte)step.Hand);
			writer.Write((byte)step.Sword);
			writer.Write((short)step.Ticks);
			writer.Write(step.Core);
			writer.Write((byte)step.Body);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			markHand = reader.ReadVector2();
			markSword = reader.ReadVector2();
			markBody = reader.ReadVector2();
			step = new Step((Move)reader.ReadByte(), (Move)reader.ReadByte(), reader.ReadInt16(), reader.ReadBoolean(), (Move)reader.ReadByte());
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
			cooldownSlot = ImmunityCooldownID.Bosses;
			return !Assembling;
		}

		public override Color? GetAlpha(Color drawColor) => Color.White;
	}
}
