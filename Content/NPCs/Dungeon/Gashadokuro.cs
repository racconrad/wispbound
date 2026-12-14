using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.Dungeon;

namespace Wispbound.Content.NPCs.Dungeon;

public class Gashadokuro : ModNPC
{
	private const int ClapCooldown = 270;
	private const int WindupTicks = 42;
	private int clapTimer;
	private int windup;
	private Vector2 clapCenter;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.GiantCursedSkull];

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.CursedSkull);
		AIType = NPCID.CursedSkull;
		NPC.width = 44;
		NPC.height = 54;
		NPC.lifeMax = 140;
		NPC.damage = 32;
		NPC.defense = 12;
		NPC.knockBackResist = 0.5f;
		NPC.value = Item.buyPrice(silver: 5);
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write(clapTimer);
		writer.Write(windup);
		writer.WriteVector2(clapCenter);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		clapTimer = reader.ReadInt32();
		windup = reader.ReadInt32();
		clapCenter = reader.ReadVector2();
	}

	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = NPC.direction;
		NPC.frameCounter++;
		int cycle = (int)(NPC.frameCounter / 7) % 3;
		int frame = windup > 0 ? 3 + cycle : cycle;
		NPC.frame.Y = frame * frameHeight;
	}

	public override void PostAI() {
		Lighting.AddLight(NPC.Center, 0.35f, 0.2f, 0.55f);
		if (windup > 0) {
			windup--;
			NPC.velocity *= 0.85f;
			if (Main.netMode != NetmodeID.Server && windup % 14 == 0)
				SoundEngine.PlaySound(SoundID.NPCHit2 with { Pitch = -0.35f }, NPC.Center);
			if (Main.netMode != NetmodeID.Server && windup % 3 == 0)
				VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Vector2.Zero, DustID.TintableDustLighted, BoneJawClap.Shadow, 1f);
			if (windup == 0 && Main.netMode != NetmodeID.MultiplayerClient)
				SummonPincerJaws();
			return;
		}

		if (Main.netMode == NetmodeID.MultiplayerClient || ++clapTimer < ClapCooldown || !NPC.HasValidTarget)
			return;
		Player target = Main.player[NPC.target];
		if (!NPC.WithinRange(target.Center, 420f))
			return;

		clapTimer = 0;
		windup = WindupTicks;
		clapCenter = target.Center;
		NPC.netUpdate = true;
	}

	private void SummonPincerJaws() {
		int type = ModContent.ProjectileType<BoneJawClap>();
		// Spawn paired jaws 176 px left and right of the target's position to clap horizontally inward.
		Projectile.NewProjectile(NPC.GetSource_FromAI(), clapCenter + new Vector2(-176f, 0f), Vector2.Zero,
			type, 15, 2f, Main.myPlayer, 1f, clapCenter.X);
		Projectile.NewProjectile(NPC.GetSource_FromAI(), clapCenter + new Vector2(176f, 0f), Vector2.Zero,
			type, 15, 2f, Main.myPlayer, -1f, clapCenter.X);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) {
		if (spawnInfo.PlayerSafe || spawnInfo.Water || spawnInfo.Invasion)
			return 0f;
		return spawnInfo.Player.ZoneDungeon ? 0.1f : 0f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.Gashadokuro"),
		});
	}
}
