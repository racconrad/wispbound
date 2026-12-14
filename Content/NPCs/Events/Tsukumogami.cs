using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Possessed household things marching in file: ai[0] is the leader's whoAmI + 1, ai[1] the heading.</summary>
public abstract class Tsukumogami : ModNPC
{
	private const float Spacing = 46f;
	private const float March = 1.4f;

	/// <summary>Upward speed of the step it takes whenever it touches the ground.</summary>
	protected abstract float Hop { get; }

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 2;

	public override void SetDefaults() {
		NPC.width = 26;
		NPC.height = 36;
		NPC.lifeMax = 70;
		NPC.damage = 18;
		NPC.defense = 4;
		NPC.value = 120f;
		NPC.knockBackResist = 0.5f;
		NPC.aiStyle = -1;
		NPC.HitSound = SoundID.NPCHit5;
		NPC.DeathSound = SoundID.NPCDeath6;
	}

	public override void AI() {
		float direction = NPC.ai[1] == 0f ? 1f : NPC.ai[1];
		float speed = March;
		int leader = (int)NPC.ai[0] - 1;
		if (leader >= 0) {
			NPC ahead = Main.npc[leader];
			if (ahead.active && ahead.ModNPC is Tsukumogami) {
				float gap = (ahead.Center.X - NPC.Center.X) * direction;
				speed = Math.Clamp(March + (gap - Spacing) * 0.06f, 0f, March * 2.5f);
			}
			else if (Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.ai[0] = 0f;
				NPC.netUpdate = true;
			}
		}

		NPC.direction = (int)direction;
		if (!NPC.justHit)
			NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, direction * speed, 0.1f);
		Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);
		if (NPC.velocity.Y == 0f && speed > 0f)
			NPC.velocity.Y = NPC.collideX ? -7f : -Hop;
		Lighting.AddLight(NPC.Center, 0.25f, 0.2f, 0.35f);
	}

	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = -NPC.direction;
		NPC.frame.Y = NPC.velocity.Y == 0f ? 0 : frameHeight;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpiritEssence>(), 2, 1, 2));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VeilShard>(), 4));
	}

	public override void HitEffect(NPC.HitInfo hit) {
		if (Main.dedServ)
			return;
		for (int i = 0; i < (NPC.life <= 0 ? 14 : 3); i++)
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(NPC.Hitbox), new Vector2(hit.HitDirection * 2f, -1f) + Main.rand.NextVector2Circular(2f, 2f),
				DustID.TintableDustLighted, VfxPalette.For(this), 1f, noGravity: false);
	}
}
