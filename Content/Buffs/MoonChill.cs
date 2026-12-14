using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Buffs;

// The frost aura on an enemy. A buff, so the server slows it the same way every client does.
public class MoonChill : ModBuff
{
	public override string Texture => "Terraria/Images/Buff_" + BuffID.Chilled;

	public override void SetStaticDefaults() => Main.debuff[Type] = true;
}

public class MoonChillNPC : GlobalNPC
{
	public override void PostAI(NPC npc) {
		if (!npc.boss && npc.HasBuff<MoonChill>()) npc.position -= npc.velocity * 0.3f;
	}

	public override void DrawEffects(NPC npc, ref Color drawColor) {
		if (npc.HasBuff<MoonChill>()) drawColor = Color.Lerp(drawColor, new Color(150, 220, 255), 0.5f);
	}
}
