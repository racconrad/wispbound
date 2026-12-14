using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Abyss;

// The broken sprite of each piece falls and bounces on the floor like a heap of scrap.
public class SovereignChestGore : ModGore
{
	public override string Texture => "Wispbound/Content/NPCs/Abyss/HollowSovereign_Broken";
}

public class SovereignHelmetGore : ModGore
{
	public override string Texture => "Wispbound/Content/NPCs/Abyss/Sovereign/SovereignHelmet_Broken";
}

public class SovereignShoulderLGore : ModGore
{
	public override string Texture => "Wispbound/Content/NPCs/Abyss/Sovereign/SovereignShoulderL_Broken";
}

public class SovereignShoulderRGore : ModGore
{
	public override string Texture => "Wispbound/Content/NPCs/Abyss/Sovereign/SovereignShoulderR_Broken";
}

public class SovereignSkirtGore : ModGore
{
	public override string Texture => "Wispbound/Content/NPCs/Abyss/Sovereign/SovereignSkirt_Broken";
}

public class SovereignSwordGore : ModGore
{
	public override string Texture => "Wispbound/Content/NPCs/Abyss/Sovereign/SovereignSword_Broken";
}

public class SovereignGauntletGore : ModGore
{
	public override string Texture => "Wispbound/Content/NPCs/Abyss/Sovereign/SovereignGauntlet_Broken";
}

internal static class SovereignScrap
{
	public static void Spill(NPC npc, int goreType) {
		if (Main.dedServ)
			return;
		Vector2 corner = npc.Center - new Vector2(npc.width, npc.height) * 0.5f;
		Gore.NewGore(npc.GetSource_Death(), corner, Main.rand.NextVector2Circular(4f, 3f) + new Vector2(0f, -2f), goreType);
		for (int i = 0; i < 8; i++)
			Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2Circular(npc.width * 0.5f, npc.height * 0.5f),
				Terraria.ID.DustID.Stone, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.5f);
	}
}
