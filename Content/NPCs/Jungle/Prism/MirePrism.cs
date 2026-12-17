using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Wispbound.Content.Items.Prism;

namespace Wispbound.Content.NPCs.Jungle.Prism;

// The Mire Prism: a crystal wrapped in vines that wakes up to six arms, each with its own colour and attack.
public partial class MirePrism : ModNPC
{
	// Four animation frames for each of the three phases, stacked in MirePrism.png.
	private const int FramesPerPhase = 4;

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = FramesPerPhase * 3;
		NPCID.Sets.MPAllowedEnemies[Type] = true;
		NPCID.Sets.BossBestiaryPriority.Add(Type);
		NPCID.Sets.TrailCacheLength[Type] = 8;
	}

	public override void SetDefaults() {
		NPC.width = NPC.height = 120;
		NPC.lifeMax = 40000;
		NPC.defense = 30;
		NPC.damage = 70;
		NPC.knockBackResist = 0f;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.aiStyle = -1;
		NPC.boss = true;
		NPC.npcSlots = 10f;
		NPC.value = Item.buyPrice(gold: 12);
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath1;
		Music = MusicID.Plantera;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) =>
		NPC.lifeMax = (int)(NPC.lifeMax * 0.7f * balance * bossAdjustment);

	public override void FindFrame(int frameHeight) => NPC.frame.Y = (ShownPhase * FramesPerPhase + (int)(Main.GameUpdateCount / 8 % FramesPerPhase)) * frameHeight;

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
		cooldownSlot = ImmunityCooldownID.Bosses;
		return true;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
		bestiaryEntry.Info.AddRange([
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Jungle,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.MirePrism"),
		]);

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<MireBag>()));
		LeadingConditionRule classic = new(new Conditions.NotExpert());
		classic.OnSuccess(ItemDropRule.OneFromOptions(1, PrismLoot.Weapons()));
		classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<MireSap>(), 1, 18, 25));
		classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<RootHook>(), 3));
		npcLoot.Add(classic);
	}

	public override void OnKill() => DownedBossSystem.MarkDowned(Name);

	public override void BossLoot(ref int potionType) => potionType = ItemID.GreaterHealingPotion;

	public override void HitEffect(NPC.HitInfo hit) {
		if (Main.dedServ) return;
		for (int i = 0; i < (NPC.life <= 0 ? 30 : 2); i++)
			Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.JungleGrass, hit.HitDirection * 2f, -1f).noGravity = true;
	}
}
