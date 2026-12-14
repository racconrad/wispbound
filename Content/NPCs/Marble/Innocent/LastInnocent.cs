using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Marble.Innocent;

// The Last Innocent: a shy marble maiden broken into floating pieces. She never strikes herself; her guardians, a golden
// spear and a veil of light, fight for her, and her gaze petrifies whoever looks at her when the veil is drawn back.
// Drawn piece by piece from Art/; see LastInnocent.Draw.cs.
[AutoloadBossHead]
public partial class LastInnocent : ModNPC
{
	public const string Art = "Wispbound/Content/NPCs/Marble/Innocent/Art/";
	public override string Texture => Art + "InnocentTorso";
	public override string BossHeadTexture => Art + "InnocentIcon";

	public override void SetStaticDefaults() {
		NPCID.Sets.MPAllowedEnemies[Type] = true;
		NPCID.Sets.BossBestiaryPriority.Add(Type);
		NPCID.Sets.TrailCacheLength[Type] = 6;
		NPCID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		NPC.width = 80;
		NPC.height = 160;
		NPC.lifeMax = 32000;
		NPC.defense = 28;
		NPC.damage = 60;
		NPC.knockBackResist = 0f;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.aiStyle = -1;
		NPC.boss = true;
		NPC.npcSlots = 10f;
		NPC.value = Item.buyPrice(gold: 10);
		NPC.HitSound = SoundID.NPCHit41;
		NPC.DeathSound = SoundID.NPCDeath43;
		Music = MusicID.Boss3;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) =>
		NPC.lifeMax = (int)(NPC.lifeMax * 0.7f * balance * bossAdjustment);

	// She never touches anyone: only her guardians hurt.
	public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
		bestiaryEntry.Info.AddRange([
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Marble,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.LastInnocent"),
		]);

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<Items.Marble.InnocentBag>()));
		npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<Items.Marble.InnocentRelic>()));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Marble.InnocentTrophy>(), 10));
		LeadingConditionRule classic = new(new Conditions.NotExpert());
		classic.OnSuccess(ItemDropRule.OneFromOptions(1, Items.Marble.InnocentLoot.Weapons()));
		classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Marble.VeiledGaze>(), 4));
		classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Marble.LaurelHalo>(), 5));
		classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Marble.InnocentMask>(), 7));
		classic.OnSuccess(ItemDropRule.Common(ItemID.SoulofLight, 1, 10, 20));
		npcLoot.Add(classic);
	}

	public override void OnKill() => Common.Systems.DownedBossSystem.MarkDowned(Name);

	public override void BossLoot(ref int potionType) => potionType = ItemID.GreaterHealingPotion;

	public override void HitEffect(NPC.HitInfo hit) {
		if (Main.dedServ) return;
		Shatter(NPC.life <= 0 ? 18 : 2);
		if (NPC.life > 0) OnStruck(hit);
		else Cue(NPC.Center, 140f);
		if (NPC.life <= 0) InnocentGoreLoader.Scatter(NPC);
	}
}
