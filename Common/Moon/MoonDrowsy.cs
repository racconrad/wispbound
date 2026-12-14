using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon.Ui;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Moon;

// The sleep of Reverie: the boss takes more from everyone, under a small moon.
public class MoonDrowsyBuff : ModBuff
{
	public override string Texture => "Terraria/Images/Buff_" + BuffID.Confused;

	public override void SetStaticDefaults() {
		Main.debuff[Type] = true;
		// Tag buffs also reach bosses that refuse ordinary ones.
		BuffID.Sets.IsATagBuff[Type] = true;
	}
}

public class MoonDrowsyNPC : GlobalNPC
{
	private const float Weakness = 1.25f;

	internal static bool Asleep(NPC npc) => npc.HasBuff(ModContent.BuffType<MoonDrowsyBuff>());

	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (Asleep(npc)) modifiers.FinalDamage *= Weakness;
	}

	public override void PostAI(NPC npc) {
		if (!Main.dedServ && Asleep(npc) && Main.GameUpdateCount % 6 == 0)
			new SparkParticle(npc.Top + new Vector2(Main.rand.NextFloat(-0.5f, 0.5f) * npc.width, -10f), new Vector2(0f, 0.9f),
				MoonTide.Tint(Blessing.Reverie), 0.8f, 40, 0.99f).Emit();
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (Asleep(npc)) MoonArt.Draw(spriteBatch, 3, npc.Top - screenPos - new Vector2(0f, 34f), Color.White * 0.9f);
	}
}
