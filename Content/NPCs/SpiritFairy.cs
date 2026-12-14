using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items;

namespace Wispbound.Content.NPCs
{
	public partial class SpiritFairy : ModNPC
	{
		private const int Frames = 4;
		private const int BaseDamage = 12;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = Frames;
		}

		public override void SetDefaults() {
			NPC.CloneDefaults(NPCID.Pixie);
			NPC.width = 26;
			NPC.height = 26;
			NPC.damage = BaseDamage;
			NPC.defense = 2;
			NPC.lifeMax = 38;
			NPC.value = 90f;
			NPC.knockBackResist = 0.6f;
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath7;
		}

		public override void OnSpawn(IEntitySource source) {
			if (Main.netMode == NetmodeID.MultiplayerClient || source is EntitySource_Parent)
				return;
			foreach (NPC other in Main.ActiveNPCs) {
				if (other.whoAmI != NPC.whoAmI && other.type == Type && other.DistanceSQ(NPC.Center) < 600f * 600f)
					return;
			}
			Vector2 offset = new(Main.rand.NextBool() ? 90f : -90f, -24f);
			int idx = NPC.NewNPC(NPC.GetSource_FromAI(), (int)(NPC.Center.X + offset.X), (int)(NPC.Center.Y + offset.Y), Type);
			if (idx >= 0 && idx < Main.maxNPCs && Main.npc[idx].ModNPC is SpiritFairy mate) {
				partnerId = idx;
				mate.partnerId = NPC.whoAmI;
				state = StatePaired;
				mate.state = StatePaired;
				NPC.netUpdate = true;
				Main.npc[idx].netUpdate = true;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange([
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
				new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.SpiritFairy"),
			]);
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			return SpiritSpawn.InBigForest(spawnInfo) ? 0.2f : 0f;
		}

		public override void FindFrame(int frameHeight) {
			NPC.spriteDirection = NPC.direction;
			NPC.frameCounter += IsStunned ? 0.35f : 1f;
			if (NPC.frameCounter >= 6) {
				NPC.frameCounter = 0;
				NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Frames);
			}
		}
	}
}
