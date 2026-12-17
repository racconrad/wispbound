using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.SuperHot;

// Standing still is safe, but it is not a way to wait anything out.
public class SuperHotPlayer : ModPlayer
{
	public override void OnEnterWorld() {
		if (SuperHotWorld.Seeded && Main.netMode != NetmodeID.SinglePlayer)
			Main.NewText(Language.GetTextValue("Mods.Wispbound.SuperHot.SoloOnly"), 255, 80, 60);
	}

	// Potion sickness and every other timer hold their breath with the rest of the world.
	public override void PreUpdateBuffs() {
		if (!SuperHotTime.Frozen) return;
		for (int i = 0; i < Player.MaxBuffs; i++)
			if (Player.buffType[i] > 0 && Player.buffTime[i] > 0 && !Main.buffNoTimeDisplay[Player.buffType[i]]) Player.buffTime[i]++;
		if (Player.potionDelay > 0) Player.potionDelay++;
		Player.manaRegenDelay = System.Math.Max(Player.manaRegenDelay, 2);
		Player.lifeRegenTime = 0;
		Player.lifeRegenCount = 0;
	}

	public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot) => !SuperHotTime.Frozen;

	public override bool CanBeHitByProjectile(Projectile proj) => !SuperHotTime.Frozen;
}
