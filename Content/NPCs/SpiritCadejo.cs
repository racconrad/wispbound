using System;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items;

namespace Wispbound.Content.NPCs
{
	public partial class SpiritCadejo : ModNPC
	{
		private const int Frames = 4;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = Frames;
		}

		public override void SetDefaults() {
			NPC.width = 46;
			NPC.height = 28;
			NPC.damage = 18;
			NPC.defense = 4;
			NPC.lifeMax = 72;
			NPC.value = 150f;
			NPC.knockBackResist = 0.4f;
			NPC.HitSound = SoundID.NPCHit6;
			NPC.DeathSound = SoundID.NPCDeath6;
			NPC.aiStyle = -1;
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange([
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
				new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.SpiritCadejo"),
			]);
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpiritEssence>(), 1, 1, 3));
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			return !Main.dayTime && SpiritSpawn.InBigForest(spawnInfo) ? 0.12f : 0f;
		}

		public override void FindFrame(int frameHeight) {
			NPC.spriteDirection = NPC.direction;
			if (state == StateHowl) {
				NPC.frame.Y = 0;
				return;
			}
			if (NPC.velocity.Y != 0f) {
				NPC.frame.Y = frameHeight;
				return;
			}
			NPC.frameCounter += Math.Abs(NPC.velocity.X) * 0.8f;
			NPC.frame.Y = (int)(NPC.frameCounter / 6) % Frames * frameHeight;
		}

		public override void PostAI() {
			Lighting.AddLight(NPC.Center, 0.2f, 0.4f, 0.5f);
		}
	}
}
