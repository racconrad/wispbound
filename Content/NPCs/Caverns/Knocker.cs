using Wispbound.Content.Items;
using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Caverns;

public partial class Knocker : ModNPC
{
	// Sheet: 6 walk frames, 6 punch frames, 6 throw frames.
	private const int PunchRow = 6, ThrowRow = 12, StandFrame = 17;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 18;

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.UndeadMiner);
		AIType = NPCID.UndeadMiner;
		NPC.width = 18;
		NPC.height = 40;
		NPC.lifeMax = 64;
		NPC.defense = 7;
		NPC.damage = 18;
		NPC.value = Item.buyPrice(silver: 1, copper: 50);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) => NPC.downedBoss1
		&& !spawnInfo.PlayerSafe && !spawnInfo.Invasion && CavernTerrain.InZone(spawnInfo.Player)
		// The deeper half of the caverns, down where the lava pools.
		&& spawnInfo.SpawnTileY > (Main.rockLayer + Main.UnderworldLayer) / 2 ? 0.10f : 0f;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
		entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns);
		entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.Knocker"));
	}

	public override void HitEffect(NPC.HitInfo hit) {
		if (Main.dedServ)
			return;
		bool dead = NPC.life <= 0;
		BoneAndFire(NPC.position, NPC.width, NPC.height, dead ? 24 : 6, hit.HitDirection);
		if (!dead)
			return;
		// Vanilla skeleton pieces: skull, arm and leg bones.
		foreach (int gore in new[] { 42, 43, 43, 44, 44 })
			Gore.NewGore(NPC.GetSource_Death(), NPC.position + new Vector2(0f, Main.rand.Next(NPC.height)), NPC.velocity, gore);
	}

	internal static void BoneAndFire(Vector2 position, int width, int height, int count, float push) {
		for (int i = 0; i < count; i++) {
			Dust.NewDust(position, width, height, DustID.Bone, push * 2f, -1.5f);
			Dust fire = Dust.NewDustDirect(position, width, height, DustID.Torch, push, -2f, 0, default, 1.7f);
			fire.noGravity = true;
		}
	}

	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = NPC.direction;
		int frame;
		if (attack != Attack.None)
			frame = (attack == Attack.Punch ? PunchRow : ThrowRow) + Math.Min(5, timer / FrameTicks);
		else if (NPC.velocity.Y != 0f)
			frame = 2;
		else if (Math.Abs(NPC.velocity.X) < 0.1f && !NPC.IsABestiaryIconDummy)
			frame = StandFrame;
		else {
			NPC.frameCounter += NPC.IsABestiaryIconDummy ? 1.0 : Math.Abs(NPC.velocity.X);
			frame = (int)(NPC.frameCounter / 7) % 6;
		}
		NPC.frame.Y = frame * frameHeight;
	}
}
