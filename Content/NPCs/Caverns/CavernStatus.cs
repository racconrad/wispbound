using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Caverns;

namespace Wispbound.Content.NPCs.Caverns;

public class CavernStatus : GlobalNPC
{
	internal const int RevealTicks = 240;
	internal const int EchoTicks = 240;
	private int revealingPlayer = -1;
	private ulong revealedUntil;

	public override bool InstancePerEntity => true;

	internal void Reveal(int owner) {
		// Hit hooks run on the attacking client; only the glow needs to be broadcast.
		revealingPlayer = owner;
		revealedUntil = Main.GameUpdateCount + RevealTicks;
	}

	public override void DrawEffects(NPC npc, ref Color drawColor) {
		if (npc.HasBuff<Revealed>())
			drawColor = new Color(Math.Max(235, (int)drawColor.R), Math.Max(180, (int)drawColor.G),
				Math.Max(100, (int)drawColor.B), drawColor.A);
	}

	public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers) {
		float crit = item.DamageType.UseStandardCritCalcs ? player.GetWeaponCrit(item) : 0f;
		Modify(npc, player.whoAmI, crit, ref modifiers);
	}

	public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
		if (!projectile.friendly || projectile.hostile || projectile.owner >= Main.maxPlayers)
			return;
		int crit = projectile.DamageType.UseStandardCritCalcs ? projectile.CritChance : 0;
		Modify(npc, projectile.owner, crit, ref modifiers);
	}

	private void Modify(NPC npc, int owner, float baseCrit, ref NPC.HitModifiers modifiers) {
		if (revealingPlayer == owner && Main.GameUpdateCount < revealedUntil)
			modifiers.FinalDamage *= 1.10f;

		// This roll supplements, rather than replaces, the game's existing crit roll.
		if (npc.HasBuff<Echoed>() && Main.rand.NextFloat(Math.Max(10f, 100f - baseCrit)) < 10f)
			modifiers.SetCrit();
	}
}
