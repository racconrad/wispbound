using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Wispbound.Content.Items;

namespace Wispbound.Content.NPCs
{
	// A small shy ghost with a lantern. It hurts nobody: it drifts, startles when approached, flees and fades away.
	public partial class VeilWanderer : ModNPC
	{
		// Sheet rows of six: floating, startled and fleeing, vanishing.
		private const int Frames = 18, FleeFrame = 6, VanishFrame = 12;
		private const int FrameTicks = 8;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = Frames;
		}

		public override void SetDefaults() {
			NPC.width = 20;
			NPC.height = 24;
			NPC.aiStyle = -1;
			NPC.lifeMax = 95;
			NPC.damage = 0;
			NPC.defense = 5;
			NPC.value = 220f;
			NPC.knockBackResist = 0.4f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.HitSound = SoundID.NPCHit6;
			NPC.DeathSound = SoundID.NPCDeath6;
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange([
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
				new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.VeilWanderer"),
			]);
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpiritEssence>(), 1, 1, 3));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VeilShard>(), 2));
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			return SpiritVeilSystem.VeilActive && SpiritSpawn.InBigForest(spawnInfo) ? 0.18f : 0f;
		}

		public override void FindFrame(int frameHeight) {
			NPC.spriteDirection = NPC.direction;
			int tick = (int)NPC.ai[1];
			int frame = State switch {
				// notice, hug the lantern, then loop the escape
				Flee => FleeFrame + (tick < FrameTicks * 2 ? tick / FrameTicks : 2 + tick / FrameTicks % 3),
				Vanish => VanishFrame + System.Math.Min(5, tick / FrameTicks),
				_ => (int)(NPC.frameCounter++ / FrameTicks) % 6
			};
			NPC.frame.Y = frame * frameHeight;
		}
	}
}
