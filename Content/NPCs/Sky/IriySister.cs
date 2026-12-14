using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.NPCs.Sky;

/// <summary>What the two sisters share: one fight, one death, one look. Each brings her voice and her drop.</summary>
public abstract class IriySister : ModNPC
{
	private int deathTicks;
	private bool finishingDeath;
	private int animationBank = -1;

	internal Vector2 Nudge;
	internal bool IsDying => deathTicks > 0;
	internal float DeathProgress => MathHelper.Clamp(deathTicks / (float)IriyDeath.Duration, 0f, 1f);

	/// <summary>True for Alkonost, the day sister.</summary>
	protected abstract bool Solar { get; }
	protected abstract int Weapon { get; }
	protected abstract int Sister { get; }

	protected abstract void RunVerse();

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = IriyAnimation.ImageCount;
		NPCID.Sets.MPAllowedEnemies[Type] = false;
		NPCID.Sets.TrailCacheLength[Type] = 6;
		NPCID.Sets.TrailingMode[Type] = 0;
		NPCID.Sets.BossBestiaryPriority.Add(Type);
	}

	public override void SetDefaults() {
		NPC.width = NPC.height = 92;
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
		NPC.DeathSound = Solar ? BossAudio.AlkonostDeath : BossAudio.SirinDeath;
		NPC.SpawnWithHigherTime(30);
		Music = MusicID.Boss2;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
		NPC.lifeMax = (int)(NPC.lifeMax * 0.65f * bossAdjustment * balance);
		NPC.damage = (int)(NPC.damage * 0.7f);
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
		bestiaryEntry.Info.AddRange([
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary." + Name),
		]);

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

	public override void AI() {
		if (NPC.localAI[3] > 0f) NPC.localAI[3]--;
		if (IriyDeath.Update(NPC, ref deathTicks, ref finishingDeath, Solar)) return;
		if (!IriyEncounter.Update(NPC) || !NPC.HasValidTarget) return;
		IriyFlight.Move(NPC, Solar);
		IriyVfx.Update(NPC, Solar);
		if (IriyScore.IsVoiceActive(IriyEncounter.Clock, IriyEncounter.Phase, Solar)) RunVerse();
		else IriyAttacks.Answer(NPC, Solar);
	}

	public override bool CheckDead() => IriyDeath.Begin(NPC, ref deathTicks, finishingDeath, Solar);

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
		cooldownSlot = ImmunityCooldownID.Bosses;
		return !IsDying && IriyScore.CanContact(IriyEncounter.Clock, IriyEncounter.Phase, Solar);
	}

	public override void HitEffect(NPC.HitInfo hit) {
		if (!IsDying && NPC.life > 0) NPC.localAI[3] = 12f;
	}

	public override void FindFrame(int frameHeight) {
		int bank = IriyAnimation.Bank(IriyEncounter.Clock, IriyEncounter.Phase, Solar, NPC.localAI[3] > 0f, IsDying);
		if (animationBank != bank) { animationBank = bank; NPC.frameCounter = 0; }
		int step = (int)(++NPC.frameCounter / (bank == 2 || NPC.velocity.LengthSquared() > 100f ? 4 : 8)) % IriyAnimation.FramesPerBank;
		if (bank == 1) step = IriyEncounter.Beat * 6 / IriyScore.TellTicks;
		if (bank == 3) step = (IriyEncounter.Beat - IriyScore.RecoveryTick) * 6 / (IriyScore.VerseTicks - IriyScore.RecoveryTick);
		if (bank == 6) step = (12 - (int)NPC.localAI[3]) / 2;
		if (bank == 7) step = Math.Min(5, deathTicks * 6 / IriyDeath.Duration);
		bool dive = Solar && IriyEncounter.Attack == 1 && IriyScore.IsDive(IriyEncounter.Beat, IriyEncounter.Phase == 2);
		(int image, int x, int y) = IriyAnimation.Frame(bank, step, Solar, dive);
		NPC.frame.Y = image * frameHeight;
		Nudge = new Vector2(x, y);
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
		IriyVfx.Draw(NPC, spriteBatch, screenPos, Solar);

	public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, Solar ? 0.55f : 0.45f);

	public override void ModifyNPCLoot(NPCLoot npcLoot) => IriyBossHelper.RegisterLoot(npcLoot, Weapon, Sister);

	public override void OnKill() => IriyBossHelper.AwardDuoDowned(NPC, Sister);
}
