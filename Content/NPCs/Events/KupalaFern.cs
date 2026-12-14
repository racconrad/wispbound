using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

/// <summary>The Kupala Night objective: a friendly NPC, so hostile contact wears it down.</summary>
public class KupalaFern : ModNPC
{
	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = 2;
		NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
	}

	public override void SetDefaults() {
		NPC.width = 36;
		NPC.height = 44;
		NPC.lifeMax = 1200;
		NPC.defense = 8;
		NPC.friendly = true;
		NPC.knockBackResist = 0f;
		NPC.aiStyle = -1;
		NPC.HitSound = SoundID.Grass;
		NPC.DeathSound = SoundID.NPCDeath6;
	}

	public override bool CheckActive() => false;

	public override void AI() {
		NPC.velocity.X = 0f;
		Lighting.AddLight(NPC.Top, 0.8f, 0.4f, 0.5f);
		if (!Main.dedServ && Main.rand.NextBool(10))
			VfxArt.SpawnDust(NPC.Top + Main.rand.NextVector2Circular(14f, 10f), Vector2.Zero, DustID.TintableDustLighted, VfxPalette.For(this), 1f);
	}

	public override void FindFrame(int frameHeight) =>
		NPC.frame.Y = (int)(++NPC.frameCounter / 24 % 2) * frameHeight;
}
