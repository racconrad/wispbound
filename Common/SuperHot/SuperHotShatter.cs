using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.SuperHot;

// Hostile things die as glass.
public class SuperHotShatter : GlobalNPC
{
	public override void HitEffect(NPC npc, NPC.HitInfo hit) {
		if (!SuperHotWorld.On || Main.dedServ || npc.life > 0 || npc.friendly || npc.damage <= 0) return;
		for (int i = 0; i < 28; i++)
			Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2Circular(npc.width / 2f, npc.height / 2f),
				i % 3 == 0 ? DustID.RedTorch : DustID.Glass, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.5f).noGravity = true;
	}
}
