using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Dungeon.Keepers;

// One of the four anchors of the Custodian's chains. ai0: the Custodian; ai1: its angle around him.
public class CustodianAnchor : ModNPC
{
	public override string Texture => "Terraria/Images/NPC_" + NPCID.CursedSkull;

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.CursedSkull];
		NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
	}

	public override void SetDefaults() {
		NPC.width = NPC.height = 40;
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

	public override void AI() {
		NPC boss = Main.npc[(int)NPC.ai[0]];
		if (!boss.active || boss.type != ModContent.NPCType<ChainedCustodian>()) {
			NPC.active = false;
			return;
		}
		NPC.Center = boss.Center + NPC.ai[1].ToRotationVector2() * new Vector2(430f, 260f);
		NPC.velocity = Vector2.Zero;
		Lighting.AddLight(NPC.Center, 0.3f, 0.4f, 0.7f);
	}

	// The chain from anchor to Custodian.
	public override bool PreDraw(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		NPC boss = Main.npc[(int)NPC.ai[0]];
		if (boss.active) Common.Vfx.VfxArt.Line(spriteBatch, boss.Center - screenPos, NPC.Center - screenPos, new Color(150, 170, 220), 6f, 0.9f);
		return true;
	}
}
