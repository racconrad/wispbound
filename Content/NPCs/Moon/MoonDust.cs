using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Cutscenes;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Config;

namespace Wispbound.Content.NPCs.Moon;

/// <summary>The Moon Lord's pet piece, hovering at the world spawn during the wait for him: breaking it calls him now.
/// Once that moment has passed, by a hit or by itself, it flies off and fades.</summary>
public class MoonDust : ModNPC
{
	// The omen scene lasts this long, so the skip still keeps it.
	internal const int Left = 600;
	private const int Parting = 90;

	private static readonly Color Glow = new(90, 240, 210);

	public override string Texture => "Terraria/Images/Item_" + ItemID.MoonLordPetItem;

	private bool Leaving => NPC.MoonLordCountdown <= Left;
	private float Fade => 1f - MathHelper.Clamp(NPC.localAI[0] / Parting, 0f, 1f);

	public override void SetStaticDefaults() {
		NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
	}

	public override void SetDefaults() {
		NPC.width = NPC.height = 36;
		NPC.lifeMax = 1;
		NPC.noGravity = NPC.noTileCollide = true;
		NPC.knockBackResist = 0f;
		NPC.npcSlots = 0f;
		// Only a deliberate hit: minions and homing shots leave it alone.
		NPC.chaseable = false;
		NPC.HitSound = SoundID.Item27;
	}

	public override bool CheckActive() => false;

	public override Color? GetAlpha(Color drawColor) => Color.White * Fade;

	// Breaking it does not kill it: it gives up its time and leaves.
	public override bool CheckDead() {
		if (!Leaving) {
			NPC.MoonLordCountdown = Left;
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.MoonlordHorror);
		}
		NPC.life = 1;
		NPC.dontTakeDamage = true;
		NPC.netUpdate = true;
		return false;
	}

	public override void AI() {
		if (Leaving) {
			Depart();
			return;
		}
		NPC.velocity = new Vector2(0f, MathF.Sin(Main.GameUpdateCount * 0.05f) * 0.3f);
		if (Main.dedServ) return;
		Lighting.AddLight(NPC.Center, Glow.ToVector3());
		if (Main.GameUpdateCount % 36 == 0) new RingParticle(NPC.Center, Glow, 20f, 90f, 30).Emit();
		if (Main.GameUpdateCount % 20 == 0) ColumnParticle.Spawn(NPC.Center, Glow * 0.6f, 6f, 30);
		if (Main.rand.NextBool(3))
			Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(24f, 24f), DustID.Vortex, new Vector2(0f, -1f), 0, default, 1.2f).noGravity = true;
	}

	private void Depart() {
		if (NPC.localAI[0]++ == 0f && !Main.dedServ) {
			Terraria.Audio.SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.4f }, NPC.Center);
			new RingParticle(NPC.Center, Color.White, 10f, 220f, 30).Emit();
		}
		NPC.dontTakeDamage = true;
		// Slowly off the ground, then away.
		NPC.velocity = new Vector2(0f, NPC.velocity.Y - 0.22f);
		if (!Main.dedServ)
			new SparkParticle(NPC.Center + Main.rand.NextVector2Circular(18f, 18f), new Vector2(0f, 3f), Glow * Fade, 1.2f, 30, 0.96f).Emit();
		if (NPC.localAI[0] >= Parting && Main.netMode != NetmodeID.MultiplayerClient) {
			NPC.active = false;
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, NPC.whoAmI);
		}
	}

	// The four pillars in small, turning around it.
	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		for (int i = 0; i < Pillars.All.Length; i++) {
			int head = NPCID.Sets.BossHeadTextures[Pillars.All[i].Npc];
			if (head < 0) continue;
			Texture2D texture = TextureAssets.NpcHeadBoss[head].Value;
			float turn = Main.GameUpdateCount * 0.025f + i * MathHelper.PiOver2;
			Vector2 at = NPC.Center + new Vector2(MathF.Cos(turn) * 62f, MathF.Sin(turn) * 30f);
			spriteBatch.Draw(texture, (at - screenPos).Floor(), null, Color.White * Fade, 0f, texture.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}
	}
}

public class MoonDustSpawn : ModSystem
{
	public override void PostUpdateWorld() {
		int type = ModContent.NPCType<MoonDust>();
		if (!WispboundWorldConfig.Now.LunarSkip || NPC.MoonLordCountdown <= MoonDust.Left || NPC.AnyNPCs(type)) return;
		int index = NPC.NewNPC(NPC.GetSource_NaturalSpawn(), Main.spawnTileX * 16 + 8, Main.spawnTileY * 16 - 32, type);
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, index);
	}
}
