using System;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items;
using Microsoft.Xna.Framework;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

public class SpectralRider : ModNPC
{
	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 2;

	public override void SetDefaults() {
		// Unicorn AI already gallops, overshoots and leaps like a mounted charge.
		NPC.CloneDefaults(NPCID.Unicorn);
		AIType = NPCID.Unicorn;
		NPC.width = 44;
		NPC.height = 42;
		NPC.lifeMax = 420;
		NPC.damage = 62;
		NPC.defense = 24;
		NPC.knockBackResist = 0.25f;
		NPC.value = Item.buyPrice(silver: 8);
		NPC.alpha = 70;
		NPC.HitSound = SoundID.NPCHit6;
		NPC.DeathSound = SoundID.NPCDeath6;
	}

	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = NPC.direction;
		NPC.frameCounter += Math.Abs(NPC.velocity.X);
		NPC.frame.Y = (int)(NPC.frameCounter / 24 % 2) * frameHeight;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) =>
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpiritEssence>(), 2, 1, 3));

	public override void HitEffect(NPC.HitInfo hit) {
		if (Main.dedServ)
			return;
		for (int i = 0; i < (NPC.life <= 0 ? 20 : 3); i++)
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(NPC.Hitbox), new Vector2(hit.HitDirection * 2f, -1f) + Main.rand.NextVector2Circular(2f, 2f),
				DustID.TintableDustLighted, VfxPalette.For(this), 1f, noGravity: false);
	}
}
