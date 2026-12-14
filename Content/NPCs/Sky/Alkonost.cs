using System.IO;
using Terraria.DataStructures;
using Wispbound.Common.Systems.Sky;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;

namespace Wispbound.Content.NPCs.Sky
{
	[AutoloadBossHead]
	public partial class Alkonost : ModNPC
	{
        private int deathTicks;
        private bool finishingDeath;
        private int animationBank = -1;
        internal Vector2 Nudge;
        internal bool IsDying => deathTicks > 0;
        internal float DeathProgress => MathHelper.Clamp(deathTicks / (float)IriyDeath.Duration, 0f, 1f);


		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = IriyAnimation.ImageCount;
			NPCID.Sets.MPAllowedEnemies[Type] = false;
			NPCID.Sets.TrailCacheLength[Type] = 6;
			NPCID.Sets.TrailingMode[Type] = 0;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
		}

		public override void SetDefaults() {
			NPC.width = 92;
			NPC.height = 92;
			NPC.lifeMax = 14000;
			NPC.defense = 24;
			NPC.damage = 52;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.aiStyle = -1;
			NPC.boss = true;
			NPC.npcSlots = 8f;
			NPC.value = Item.buyPrice(gold: 6);
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = BossAudio.AlkonostDeath;
			NPC.SpawnWithHigherTime(30);
			Music = MusicID.Boss2;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
			NPC.lifeMax = (int)(NPC.lifeMax * 0.65f * bossAdjustment * balance);
			NPC.damage = (int)(NPC.damage * 0.7f);
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange([
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
				new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.Alkonost"),
			]);
		}

		public override void OnSpawn(IEntitySource source) {
            if (Main.netMode != NetmodeID.MultiplayerClient && !IriyEncounter.Spawning) NPC.active = false;
        }

        public override void SendExtraAI(BinaryWriter writer) {
            writer.WriteVector2(IriyEncounter.Anchor);
            writer.Write((byte)deathTicks);
        }

        public override void ReceiveExtraAI(BinaryReader reader) {
            Vector2 anchor = reader.ReadVector2();
            deathTicks = reader.ReadByte();
            if (!IsDying) IriyEncounter.Receive((int)NPC.ai[2], (int)NPC.ai[0], anchor);
        }

        public override bool CheckDead() =>
            IriyDeath.Begin(NPC, ref deathTicks, finishingDeath, true);

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
            cooldownSlot = ImmunityCooldownID.Bosses;
            return !IsDying && IriyScore.CanContact(IriyEncounter.Clock, IriyEncounter.Phase, true);
        }

        public override void HitEffect(NPC.HitInfo hit) {
            if (!IsDying && NPC.life > 0) NPC.localAI[3] = 12f;
        }

        public override void FindFrame(int frameHeight) {
            int clock = IriyEncounter.Clock;
            int bank = IriyAnimation.Bank(clock, IriyEncounter.Phase, true, NPC.localAI[3] > 0f, IsDying);
            if (animationBank != bank) { animationBank = bank; NPC.frameCounter = 0; }
            int step = (int)(++NPC.frameCounter / (bank == 2 || NPC.velocity.LengthSquared() > 100f ? 4 : 8)) % IriyAnimation.FramesPerBank;
            if (bank == 1) step = IriyEncounter.Beat * 6 / IriyScore.TellTicks;
            if (bank == 3) step = (IriyEncounter.Beat - IriyScore.RecoveryTick) * 6 / (IriyScore.VerseTicks - IriyScore.RecoveryTick);
            if (bank == 6) step = (12 - (int)NPC.localAI[3]) / 2;
            if (bank == 7) step = System.Math.Min(5, deathTicks * 6 / IriyDeath.Duration);
            (int image, int x, int y) = IriyAnimation.Frame(bank, step, true, IriyEncounter.Attack == 1 && IriyScore.IsDive(IriyEncounter.Beat, IriyEncounter.Phase == 2));
            NPC.frame.Y = image * frameHeight;
            Nudge = new Vector2(x, y);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
            IriyVfx.Draw(NPC, spriteBatch, screenPos, true);

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.55f);
	}
}
