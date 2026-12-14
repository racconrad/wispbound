using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

using Wispbound.Common.Audio;

namespace Wispbound.Content.NPCs.Boss
{
	[AutoloadBossHead]
	public partial class ElderWisp : ModNPC
	{
		// The lantern fights; the specter stays behind it. Hide is also the opener, and the cycle ends with the arms.
		private const int Hide = 0;
		private const int Swing = 1;
		private const int Skulls = 2;
		private const int Breath = 4;
		private const int Hands = 5;
		private const int Charge = 7; // 6 is Dying (ElderWisp.Death.cs)
		private const int Rest = 8; // the pause after every attack, when it can be struck
		private const int Windup = 80;

		// The attack order: phase 1 opens hidden behind the lantern; phase 2 never hides again and the body takes part.
		private static readonly int[] Order1 = { Hide, Swing, Charge, Skulls, Breath, Hands };
		private static readonly int[] Order2 = { Whirl, Charge, Swing, Hands, Charge, Breath, Whirl, Skulls, Hands };
		private int step;

		private Vector2 lantern;
		private Vector2 mark;

		private bool SecondPhase => NPC.ai[0] == 1f;
		internal float AttackTimer => Timer;
		internal bool InSecondPhase => SecondPhase;
		internal bool HandsAttack => Attack == Hands;
		private int Attack => (int)NPC.ai[1];
		private ref float Timer => ref NPC.ai[2];
		private ref float Aux => ref NPC.ai[3];
		// hostile projectiles deal double: 22 in classic, a Queen Bee stinger
		private const int AttackDamage = 11;

		private bool Hidden => Attack == Hide && lantern != Vector2.Zero;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 12;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
		}

		public override void SetDefaults() {
			NPC.width = 80;
			NPC.height = 80;
			// stats of the Queen Bee, which this boss is an alternative to
			NPC.lifeMax = 3400;
			NPC.defense = 8;
			NPC.damage = 30;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.aiStyle = -1;
			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.value = Item.buyPrice(gold: 5);
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = BossAudio.ElderWispDeath;
			NPC.SpawnWithHigherTime(30);
			Music = MusicID.Boss1;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
			NPC.lifeMax = (int)(NPC.lifeMax * 0.65f * bossAdjustment * balance);
			NPC.damage = (int)(NPC.damage * 0.7f);
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange([
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
				new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.ElderWisp"),
			]);
		}

		public override void SendExtraAI(BinaryWriter writer) {
			writer.WriteVector2(lantern);
			writer.WriteVector2(mark);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			lantern = reader.ReadVector2();
			mark = reader.ReadVector2();
		}

		// The body only hurts on the run of a charge; the rest of the time the lantern and the hands do the damage.
		public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
			cooldownSlot = ImmunityCooldownID.Bosses;
			return Dashing;
		}

		public override void FindFrame(int frameHeight) {
			int count = Main.npcFrameCount[Type] / 2;
			int first = SecondPhase ? count : 0;
			int frame = NPC.frame.Y / frameHeight;
			if (frame < first || frame >= first + count) {
				frame = first;
			}
			if (++NPC.frameCounter >= 6) {
				NPC.frameCounter = 0;
				frame = first + (frame - first + 1) % count;
			}
			NPC.frame.Y = frame * frameHeight;
		}

		public override Color? GetAlpha(Color drawColor) => Color.White;
	}
}
