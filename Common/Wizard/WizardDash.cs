using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Wizard;

// Charges go wide too. A charge is recognised as a sudden burst of speed aimed straight at the target.
// shortcut: charges that lead the target or run flat are not recognised; add them by boss if they stand out.
public class WizardDash : GlobalNPC
{
	private const float Burst = 4f, Fast = 6f, Straight = 0.03f;

	private Vector2 before;

	public override bool InstancePerEntity => true;

	public override bool PreAI(NPC npc) {
		before = npc.velocity;
		return true;
	}

	public override void PostAI(NPC npc) {
		if (!WizardWorld.On || Main.netMode == NetmodeID.MultiplayerClient || npc.friendly || !npc.HasValidTarget) return;
		Vector2 velocity = npc.velocity;
		if (Vector2.DistanceSquared(velocity, before) < Burst * Burst || velocity.LengthSquared() < Fast * Fast) return;
		Vector2 aim = Main.player[npc.target].Center - npc.Center;
		if (Math.Abs(MathHelper.WrapAngle(velocity.ToRotation() - aim.ToRotation())) > Straight) return;
		npc.velocity = velocity.RotatedBy(WizardAim.Offset);
		npc.netUpdate = true;
	}
}
