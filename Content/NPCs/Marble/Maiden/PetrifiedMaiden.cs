using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Marble;

namespace Wispbound.Content.NPCs.Marble.Maiden;

// A statue that paces the ruins and pelts passers-by with chips of itself. It never gives chase, and sulks when it misses.
public class PetrifiedMaiden : ModNPC
{
	// Frames of her sheet: four walking, then the covered statue and the three of the throw.
	private const int WalkCount = 4, Statue = 4, Raise = 5, Throw = 6, Recover = 7;
	private const int Walking = 0, Raising = 1, Throwing = 2, Sulking = 3;
	private const int RaiseTicks = 50, ThrowTicks = 70, SulkTicks = 90, Rest = 180;
	private const float Speed = 0.6f, Range = 440f;

	private ref float State => ref NPC.ai[0];
	private ref float Timer => ref NPC.ai[1];
	private bool hit;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 8;

	public override void SetDefaults() {
		NPC.width = 30;
		NPC.height = 90;
		NPC.damage = 50;
		NPC.defense = 30;
		NPC.lifeMax = 420;
		NPC.knockBackResist = 0.1f;
		NPC.value = Item.buyPrice(silver: 12);
		NPC.aiStyle = -1;
		NPC.HitSound = SoundID.Tink;
		NPC.DeathSound = SoundID.Shatter;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) => bestiaryEntry.Info.AddRange([
		BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Marble,
		new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.PetrifiedMaiden"),
	]);

	public override void AI() {
		Timer++;
		if (NPC.direction == 0) NPC.direction = Main.rand.NextBool() ? 1 : -1;
		if (State == Walking) Walk();
		else {
			NPC.velocity.X = 0f;
			if (State == Raising) Gather();
			else if (State == Throwing) Watch();
			else Sulk();
		}
		NPC.spriteDirection = NPC.direction;
	}

	private void Walk() {
		// She paces: turns at walls, and now and then for no reason.
		if (NPC.collideX || NPC.velocity.Y == 0f && Main.rand.NextBool(240)) NPC.direction *= -1;
		NPC.velocity.X = Speed * NPC.direction;
		Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);
		if (Timer < Rest || NPC.velocity.Y != 0f) return;
		NPC.TargetClosest(false);
		Player target = Main.player[NPC.target];
		if (target.dead || NPC.Distance(target.Center) > Range || !Collision.CanHitLine(NPC.Center, 1, 1, target.Center, 1, 1)) return;
		NPC.direction = target.Center.X > NPC.Center.X ? 1 : -1;
		Enter(Raising);
		SoundEngine.PlaySound(SoundID.Item69 with { Pitch = 0.4f, Volume = 0.7f }, NPC.Center);
	}

	private void Gather() {
		Dust.NewDustPerfect(NPC.Top + Main.rand.NextVector2Circular(24f, 12f), DustID.Marble, new Vector2(0f, -1f)).noGravity = true;
		if (Timer < RaiseTicks) return;
		hit = false;
		Enter(Throwing);
		SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.3f }, NPC.Center);
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		Vector2 from = NPC.Top + new Vector2(12f * NPC.direction, 14f);
		Vector2 to = Main.player[NPC.target].Center - from;
		// A lob that would land on the target after 45 ticks of this gravity.
		const float gravity = 0.18f, flight = 45f;
		Vector2 aim = new(to.X / flight, to.Y / flight - gravity * flight / 2f);
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(NPC.GetSource_FromAI(), from, aim + new Vector2(i * 0.9f, 0f),
				ModContent.ProjectileType<MarbleShard>(), NPC.GetAttackDamage_ForProjectiles(22f, 18f), 1f, Main.myPlayer, NPC.whoAmI, gravity);
	}

	private void Watch() {
		int shard = ModContent.ProjectileType<MarbleShard>();
		foreach (Projectile chip in Main.ActiveProjectiles) {
			if (chip.type != shard || (int)chip.ai[0] != NPC.whoAmI) continue;
			foreach (Player player in Main.ActivePlayers)
				hit |= !player.dead && player.Hitbox.Intersects(chip.Hitbox);
		}
		if (Timer < ThrowTicks) return;
		if (hit) Enter(Walking);
		else Fail();
	}

	private void Fail() {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		Enter(Sulking);
		EmoteBubble.NewBubble(EmoteID.EmotionCry, new WorldUIAnchor(NPC), SulkTicks);
	}

	private void Sulk() {
		if (Timer == 1) SoundEngine.PlaySound(SoundID.Shatter with { Pitch = -0.6f, Volume = 0.5f }, NPC.Center);
		// Shaking her head, crumbs falling from her arms.
		NPC.direction = (int)Timer / 14 % 2 == 0 ? 1 : -1;
		if (Main.rand.NextBool(4)) Dust.NewDust(NPC.position, NPC.width, NPC.height / 2, DustID.Marble, 0f, 1.5f);
		if (Timer >= SulkTicks) Enter(Walking);
	}

	private void Enter(int state) {
		State = state;
		Timer = 0;
		NPC.netUpdate = true;
	}

	// Being struck while she winds up spoils the throw.
	public override void HitEffect(NPC.HitInfo info) {
		for (int i = 0; i < (NPC.life > 0 ? 3 : 30); i++) Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Marble);
		if (State == Raising && NPC.life > 0) Fail();
	}

	public override void FindFrame(int frameHeight) {
		int frame;
		if (State == Raising) frame = Raise;
		else if (State == Throwing) frame = Timer < 20 ? Throw : Recover;
		else if (State == Sulking) frame = (int)Timer / 14 % 2 == 0 ? Recover : Statue;
		else {
			NPC.frameCounter += Math.Abs(NPC.velocity.X);
			frame = (int)(NPC.frameCounter / 9) % WalkCount;
		}
		NPC.frame.Y = frame * frameHeight;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) {
		if (!Main.hardMode || !spawnInfo.Marble || spawnInfo.PlayerInTown || spawnInfo.Invasion) return 0f;
		// She is six tiles tall and must not arrive inside a ceiling.
		int x = spawnInfo.SpawnTileX, y = spawnInfo.SpawnTileY;
		return Collision.SolidTiles(x - 1, x + 1, y - 6, y - 1) ? 0f : 0.15f;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.Common(ItemID.MarbleBlock, 1, 10, 20));
		npcLoot.Add(ItemDropRule.Common(ItemID.PocketMirror, 50));
	}
}
