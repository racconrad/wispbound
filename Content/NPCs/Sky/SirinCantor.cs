using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.NPCs.Sky;

// A veiled harpy: she drifts half-unseen through walls around her prey, then shows herself, screams a lament
// that leaves three echoes where the prey stands, and swoops through them before fading again.
public class SirinCantor : ModNPC
{
	private const int DriftTicks = 110, LamentTicks = 54, SwoopTicks = 32;
	private enum State : byte { Drift, Lament, Swoop }

	private State state;
	private int timer;
	private Vector2 swoopDir;
	private float veil = 1f;

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = 6;
		NPCID.Sets.TrailCacheLength[Type] = 5;
		NPCID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		NPC.width = 36;
		NPC.height = 36;
		NPC.lifeMax = 260;
		NPC.damage = 52;
		NPC.defense = 16;
		NPC.knockBackResist = 0.2f;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.aiStyle = -1;
		NPC.value = Item.buyPrice(silver: 6);
		NPC.HitSound = SoundID.NPCHit5;
		NPC.DeathSound = SoundID.NPCDeath7;
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write((byte)state);
		writer.Write((short)timer);
		writer.WriteVector2(swoopDir);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		state = (State)reader.ReadByte();
		timer = reader.ReadInt16();
		swoopDir = reader.ReadVector2();
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) => state == State.Swoop;

	public override void AI() {
		if (NPC.localAI[0] == 0f) {
			NPC.localAI[0] = 1f;
			Arrive();
		}
		if (!NPC.HasValidTarget) NPC.TargetClosest(false);
		if (!NPC.HasValidTarget) {
			NPC.velocity.Y -= 0.1f;
			NPC.EncourageDespawn(30);
			return;
		}
		Player player = Main.player[NPC.target];
		timer++;
		switch (state) {
			case State.Drift: Drift(player); break;
			case State.Lament: Lament(player); break;
			case State.Swoop: Swoop(); break;
		}
		// Veiled while she drifts, seen while she sings and swoops.
		veil = MathHelper.Lerp(veil, state == State.Drift ? 0.28f : 1f, 0.12f);
		if (Math.Abs(NPC.velocity.X) > 0.8f) NPC.spriteDirection = NPC.direction = Math.Sign(NPC.velocity.X);
		NPC.rotation = state == State.Swoop ? Math.Clamp(NPC.velocity.X * 0.04f, -0.5f, 0.5f) : NPC.velocity.X * 0.02f;
		Lighting.AddLight(NPC.Center, 0.2f * veil, 0.35f * veil, 0.5f * veil);
	}

	private void Next(State next) {
		state = next;
		timer = 0;
		if (Main.netMode != NetmodeID.MultiplayerClient) NPC.netUpdate = true;
	}

	private void Drift(Player player) {
		float angle = Main.GameUpdateCount * 0.025f + NPC.whoAmI;
		Vector2 goal = player.Center + new Vector2(MathF.Cos(angle) * 240f, -120f + MathF.Sin(angle * 1.7f) * 60f);
		NPC.velocity = Vector2.Lerp(NPC.velocity, (goal - NPC.Center).SafeNormalize(Vector2.Zero) * 7f, 0.06f);
		if (!Main.dedServ && Main.GameUpdateCount % 5 == 0)
			new GlowParticle(NPC.Center + Main.rand.NextVector2Circular(18f, 18f), new Vector2(0f, 0.4f), BossColors.Sirin * 0.6f, 0.35f, 26).Emit();
		if (timer >= DriftTicks && Main.netMode != NetmodeID.MultiplayerClient && NPC.WithinRange(player.Center, 520f))
			Next(State.Lament);
	}

	private void Lament(Player player) {
		NPC.velocity *= 0.85f;
		if (timer == 1 && !Main.dedServ) {
			BossAudio.Play(BossAudio.SirinIntro with { Pitch = 0.45f, Volume = 0.55f, MaxInstances = 3 }, NPC.Center);
			ResonanceVisualSystem.AddRing(NPC.Center, BossColors.Sirin, 90f, pixel: true);
		}
		PartVfx.Charge(NPC.Center, VfxStyle.Haunt, BossColors.Sirin, timer / (float)LamentTicks, 40f);
		// Three echoes at once: one where the prey stands and two a step to each side.
		if (timer == 14 && Main.netMode != NetmodeID.MultiplayerClient) {
			int type = ModContent.ProjectileType<CantorEcho>();
			for (int i = -1; i <= 1; i++)
				Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(i * 110f, i == 0 ? 0f : -40f), Vector2.Zero,
					type, 26, 0f, Main.myPlayer, Math.Abs(i) * 10f);
		}
		if (timer >= LamentTicks && Main.netMode != NetmodeID.MultiplayerClient) {
			swoopDir = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
			Next(State.Swoop);
		}
	}

	private void Swoop() {
		if (timer == 1 && !Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item32 with { Pitch = -0.2f, Volume = 0.7f }, NPC.Center);
			PartVfx.Cast(NPC.Center, swoopDir, VfxStyle.Haunt, BossColors.Sirin, 1.2f);
		}
		NPC.velocity = swoopDir * 15f;
		if (!Main.dedServ && timer % 2 == 0)
			new SparkParticle(NPC.Center, -swoopDir * 2f + Main.rand.NextVector2Circular(1f, 1f), BossColors.Sirin, 0.7f, 16).Emit();
		if (timer >= SwoopTicks) Next(State.Drift);
	}

	// Her entrance: she tears out of the air with a scream, so every Cantor is heard before she is seen.
	private void Arrive() {
		if (Main.dedServ) return;
		BossAudio.Play(BossAudio.SirinIntro with { Pitch = 0.3f, Volume = 0.7f, MaxInstances = 3 }, NPC.Center);
		PartVfx.Appear(NPC.Center, VfxStyle.Haunt, BossColors.Sirin, 1.2f);
		ResonanceVisualSystem.AddRing(NPC.Center, BossColors.Sirin, 120f, pixel: true);
		VfxShake.At(NPC.Center, 4f);
	}

	public override void FindFrame(int frameHeight) {
		int speed = state == State.Swoop ? 3 : state == State.Lament ? 4 : 7;
		if (++NPC.frameCounter >= speed) {
			NPC.frameCounter = 0;
			NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
		}
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		Texture2D texture = TextureAssets.Npc[Type].Value;
		Vector2 pos = NPC.Center - screenPos;
		pos = new Vector2(MathF.Round(pos.X / 2f) * 2f, MathF.Round(pos.Y / 2f) * 2f);
		// The sheet faces left.
		SpriteEffects flip = NPC.spriteDirection > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		Color tint = Color.Lerp(drawColor, Color.White, 0.4f) * veil;
		MysticGlow.Draw(spriteBatch, NPC, texture, NPC.frame, pos, flip, BossColors.Sirin, veil, 0.8f);
		spriteBatch.Draw(texture, pos, NPC.frame, tint, NPC.rotation, NPC.frame.Size() * 0.5f, 1f, flip, 0f);
		return false;
	}

	public override void HitEffect(NPC.HitInfo hit) {
		if (NPC.life <= 0 && !Main.dedServ) {
			PartVfx.Vanish(NPC.Center, VfxStyle.Haunt, BossColors.Sirin);
			ResonanceVisualSystem.AddRing(NPC.Center, BossColors.Sirin, 70f, pixel: true);
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) {
		if (spawnInfo.PlayerSafe || spawnInfo.Water || spawnInfo.Invasion || !Main.hardMode)
			return 0f;
		return spawnInfo.Player.ZoneSkyHeight ? 0.08f : 0f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.SirinCantor"),
		});
	}
}
