using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Wizard;

// Every creature is sure it is a wizard, up to its last words.
public class WizardChatter : GlobalNPC
{
	public override void PostAI(NPC npc) {
		if (!WizardWorld.On || Main.dedServ || !Main.rand.NextBool(1800) || npc.hide
			|| npc.Distance(Main.LocalPlayer.Center) > 700f) return;
		CombatText.NewText(npc.Hitbox, new Color(190, 150, 255), WizardPlayer.Line("Chatter"));
	}

	public override void HitEffect(NPC npc, NPC.HitInfo hit) {
		if (!WizardWorld.On || Main.dedServ || npc.life > 0) return;
		for (int i = 0; i < 20; i++)
			Dust.NewDustPerfect(npc.Center, DustID.MagicMirror, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.6f).noGravity = true;
		if (Main.rand.NextBool(3)) CombatText.NewText(npc.Hitbox, Color.LightGray, WizardPlayer.Line("LastWords"));
	}
}
