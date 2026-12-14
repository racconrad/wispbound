using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items;

namespace Wispbound.Content.NPCs
{
	// Flying, tile-ignoring serpent built on the Worm base classes.
	internal partial class SpiritSerpentHead : WormHead
	{
		public override int BodyType => ModContent.NPCType<SpiritSerpentBody>();

		public override int TailType => ModContent.NPCType<SpiritSerpentTail>();

		public override void SetDefaults() {
			NPC.CloneDefaults(NPCID.DiggerHead);
			NPC.aiStyle = -1;
			NPC.damage = 20;
			NPC.defense = 4;
			NPC.lifeMax = 180;
			NPC.value = 400f;
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath6;
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange([
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
				new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.SpiritSerpentHead"),
			]);
		}

		public override void Init() {
			MinSegmentLength = 8;
			MaxSegmentLength = 12;
			CanFly = true;
			SerpentInit(this);
		}

		internal static void SerpentInit(Worm worm) {
			worm.MoveSpeed = 6f;
			worm.Acceleration = 0.06f;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpiritEssence>(), 1, 3, 6));
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			bool ok = !Main.dayTime && SpiritSpawn.InBigForest(spawnInfo) && !NPC.AnyNPCs(Type);
			return ok ? 0.05f : 0f;
		}
	}

	internal class SpiritSerpentBody : WormBody
	{
		public override void SetStaticDefaults() {
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
			NPCID.Sets.RespawnEnemyID[Type] = ModContent.NPCType<SpiritSerpentHead>();
		}

		public override void SetDefaults() {
			NPC.CloneDefaults(NPCID.DiggerBody);
			NPC.aiStyle = -1;
			NPC.damage = 14;
			NPC.defense = 6;
		}

		public override void Init() {
			SpiritSerpentHead.SerpentInit(this);
		}
	}

	internal class SpiritSerpentTail : WormTail
	{
		public override void SetStaticDefaults() {
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
			NPCID.Sets.RespawnEnemyID[Type] = ModContent.NPCType<SpiritSerpentHead>();
		}

		public override void SetDefaults() {
			NPC.CloneDefaults(NPCID.DiggerTail);
			NPC.aiStyle = -1;
			NPC.damage = 12;
			NPC.defense = 6;
		}

		public override void Init() {
			SpiritSerpentHead.SerpentInit(this);
		}
	}
}
