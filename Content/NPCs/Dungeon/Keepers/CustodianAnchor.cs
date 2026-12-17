using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Boss.Keepers;

namespace Wispbound.Content.NPCs.Dungeon.Keepers;

// One of the four anchors of the Custodian's chains. ai0: the Custodian; ai1: its angle around him; ai2: ticks it has
// been breaking, 0 while it stands. Frames: 0 idle, 1 glowing runes, 2 cracked, 3 broken.
public class CustodianAnchor : ModNPC
{
	private const int BreakTicks = 36;

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = 4;
		NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
	}

	public override void SetDefaults() {
		NPC.width = 60;
		NPC.height = 130;
		NPC.lifeMax = 3500;
		NPC.defense = 20;
		NPC.damage = 0;
		NPC.knockBackResist = 0f;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.aiStyle = -1;
		NPC.npcSlots = 0f;
		NPC.dontCountMe = true;
		NPC.HitSound = SoundID.NPCHit4;
		NPC.DeathSound = SoundID.NPCDeath14;
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

	public override bool CheckActive() => false;

	internal bool Breaking => NPC.ai[2] > 0f;
	internal int Slot => (int)MathF.Round((NPC.ai[1] - MathHelper.PiOver4) / MathHelper.PiOver2);
	private bool Glowing => Owner?.ModNPC is ChainedCustodian boss && boss.Pulls(Slot);

	private NPC Owner {
		get {
			int who = (int)NPC.ai[0];
			if (who < 0 || who >= Main.maxNPCs) return null;
			NPC boss = Main.npc[who];
			return boss.active && boss.type == ModContent.NPCType<ChainedCustodian>() ? boss : null;
		}
	}

	// Snapping the chain the Custodian is pulling is the opening it gives.
	public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers) {
		if (Glowing) modifiers.FinalDamage *= 2f;
	}

	private void Break() {
		NPC.dontTakeDamage = true;
		NPC.ai[2] = 1f;
		NPC.netUpdate = true;
	}

	// The last blow breaks the pillar first; the server removes it once it has fallen apart.
	public override bool CheckDead() {
		if (Breaking) return NPC.ai[2] >= BreakTicks;
		NPC.life = 1;
		if (Main.netMode != NetmodeID.MultiplayerClient) Break();
		return false;
	}

	public override void AI() {
		NPC boss = Owner;
		if (boss == null) {
			NPC.active = false;
			return;
		}
		NPC.Center = boss.Center + NPC.ai[1].ToRotationVector2() * new Vector2(430f, 260f);
		NPC.velocity = Vector2.Zero;
		Lighting.AddLight(NPC.Center, 0.3f, 0.4f, Glowing ? 1f : 0.7f);
		if (!Breaking) {
			if (((ChainedCustodian)boss.ModNPC).Freed && Main.netMode != NetmodeID.MultiplayerClient) Break();
			return;
		}
		NPC.ai[2]++;
		if (!Main.dedServ && Main.rand.NextBool(3)) Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Stone, 0f, 1f);
		if (NPC.ai[2] >= BreakTicks && Main.netMode != NetmodeID.MultiplayerClient) {
			NPC.life = 0;
			NPC.checkDead();
		}
	}

	public override void FindFrame(int frameHeight) {
		bool cracked = NPC.life < NPC.lifeMax / 2;
		bool flicker = Main.GameUpdateCount / 6 % 2 == 0;
		int frame = Breaking ? 3 : Glowing ? (cracked && !flicker ? 2 : 1) : cracked ? 2 : 0;
		NPC.frame.Y = frame * frameHeight;
	}

	// The chain from the pillar's ring to the Custodian.
	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		NPC boss = Owner;
		if (boss != null && !Breaking) {
			Vector2 toward = (NPC.Center - boss.Center).SafeNormalize(Vector2.Zero);
			IronChain.Draw(boss.Center + toward * 50f, NPC.Center - new Vector2(0f, 35f));
		}
		return true;
	}
}
