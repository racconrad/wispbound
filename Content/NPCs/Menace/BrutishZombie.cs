using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace Wispbound.Content.NPCs.Menace;

// A bigger appetite: hits harder than a zombie and lunges when close.
public class BrutishZombie : ModNPC
{
	private const float Reach = 130f;

	// The game's zombie, reddened, until it has art of its own.
	public override string Texture => "Terraria/Images/NPC_" + NPCID.Zombie;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.Zombie];

	public override void SetDefaults() {
		NPC.width = 18;
		NPC.height = 40;
		NPC.damage = 22;
		NPC.defense = 8;
		NPC.lifeMax = 75;
		NPC.knockBackResist = 0.35f;
		NPC.value = 120f;
		NPC.aiStyle = NPCAIStyleID.Fighter;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath2;
		AIType = NPCID.Zombie;
		AnimationType = NPCID.Zombie;
	}

	public override void PostAI() {
		Player target = Main.player[NPC.target];
		if (NPC.localAI[0] > 0f) NPC.localAI[0]--;
		if (NPC.velocity.Y != 0f || NPC.localAI[0] > 0f) return;
		Vector2 gap = target.Center - NPC.Center;
		if (System.Math.Abs(gap.X) > Reach || System.Math.Abs(gap.Y) > 60f || !target.active || target.dead) return;
		NPC.localAI[0] = 120f;
		NPC.velocity = new Vector2(System.Math.Sign(gap.X) * 5f, -4.5f);
		NPC.netUpdate = true;
	}

	public override Color? GetAlpha(Color drawColor) => drawColor.MultiplyRGB(new Color(255, 140, 130));

	public override float SpawnChance(NPCSpawnInfo spawnInfo) => SpawnCondition.OverworldNightMonster.Chance * 0.12f;

	public override void ModifyNPCLoot(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(ItemID.Shackle, 40));

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.BrutishZombie")
		});
}
