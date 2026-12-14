using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Materials.Guardians;

namespace Wispbound.Content.NPCs.Guardians;

// Keeper of the Underworld's threshold. ai[0] state; ai[1] timer; ai[2] last attack; ai[3] dodge.
[AutoloadBossHead]
public partial class ThresholdGuardian : ModNPC, IGuardianCaster
{
	private const int Arriving = 0, Fighting = 1, Leaving = 2, Dying = 3;

	private int State => (int)NPC.ai[0];
	public bool IsFighting => State == Fighting;

	public override void SetStaticDefaults() {
		// It deals no contact damage, and the game skips difficulty scaling for such NPCs unless told otherwise.
		NPCID.Sets.NeedsExpertScaling[Type] = true;
		Main.npcFrameCount[Type] = 30;
		NPCID.Sets.MPAllowedEnemies[Type] = true;
		NPCID.Sets.BossBestiaryPriority.Add(Type);
		NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
	}

	public override void SetDefaults() {
		NPC.width = NPC.height = 72;
		NPC.lifeMax = 16000;
		NPC.defense = 14;
		NPC.damage = 0;
		NPC.knockBackResist = 0f;
		NPC.aiStyle = -1;
		NPC.boss = true;
		// She always faces the screen and casts from behind the world, as if from its depths.
		NPC.behindTiles = true;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.lavaImmune = true;
		NPC.npcSlots = 12f;
		NPC.value = Item.buyPrice(gold: 5);
		NPC.HitSound = SoundID.NPCHit5;
		NPC.DeathSound = SoundID.NPCDeath7;
		if (!Main.dedServ) Music = MusicID.EmpressOfLight;
	}

	// Classic keeps the base life; Expert and Master add the usual boss scaling.
	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) =>
		NPC.lifeMax = (int)(NPC.lifeMax * 0.7f * balance * bossAdjustment);

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
		bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.ThresholdGuardian"));

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		LeadingConditionRule normal = new(new Conditions.NotExpert());
		normal.OnSuccess(ItemDropRule.Common(ModContent.ItemType<BlessedLight>(), 1, 14, 20));
		normal.OnSuccess(ItemDropRule.Common(ModContent.ItemType<ThresholdCore>()));
		npcLoot.Add(normal);
		npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<ThresholdBag>()));
	}

	public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.HealingPotion;

	public override void OnKill() {
		Shed(Phase, true);
		if (!DownedBossSystem.downedThreshold) {
			NetworkText text = NetworkText.FromKey("Mods.Wispbound.Seal.Broken");
			if (Main.netMode == NetmodeID.Server) ChatHelper.BroadcastChatMessage(text, new Color(255, 214, 110));
			else Main.NewText(text.ToString(), new Color(255, 214, 110));
		}
		NPC.SetEventFlagCleared(ref DownedBossSystem.downedThreshold, -1);
	}
}
