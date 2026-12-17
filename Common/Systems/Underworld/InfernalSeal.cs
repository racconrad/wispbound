using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Guardians;
using Wispbound.Content.NPCs.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Common.Systems.Underworld;

public static class InfernalSeal
{
	// Worlds already in Hardmode have been through; remix worlds start inside the Underworld.
	public static bool Holds => InfernalSealOverride.Forced ?? (!DownedBossSystem.downedThreshold && !Main.hardMode && !Main.remixWorld);

	public static bool AtBarrier(Player player) {
		int depth = (int)(player.Center.Y / 16f) - Main.UnderworldLayer;
		return depth > -80 && depth < 60;
	}
}

public class InfernalSealPlayer : ModPlayer
{
	private const int GraceTicks = 180, LifePerSecond = 20, WarnEvery = 60 * 60;
	private int inside;
	private uint warnedAt;
	private bool hinted;

	private bool Burning => inside > GraceTicks;

	public override void OnEnterWorld() => (hinted, warnedAt) = (false, 0);

	public override void UpdateDead() => inside = 0;

	// The crack opened for the fight shields whoever is in it.
	private bool Shielded() {
		if (Player.ownedProjectileCounts[ModContent.ProjectileType<ImpureCoinRite>()] > 0) return true;
		int keeper = NPC.FindFirstNPC(ModContent.NPCType<ThresholdGuardian>());
		return keeper >= 0 && Player.DistanceSQ(Main.npc[keeper].Center) < 2600f * 2600f;
	}

	public override void PreUpdateBuffs() {
		if (!InfernalSeal.Holds) {
			inside = 0;
			return;
		}
		if (!hinted && Player.whoAmI == Main.myPlayer && InfernalSeal.AtBarrier(Player)) {
			hinted = true;
			Say("Mods.Wispbound.Seal.Near");
		}
		if (!Player.ZoneUnderworldHeight || Shielded()) {
			inside = 0;
			return;
		}
		// Skimming the border would otherwise repeat it on every entry.
		if (++inside == 1 && Player.whoAmI == Main.myPlayer && ChatNotice.Ready(ref warnedAt, WarnEvery)) Say("Mods.Wispbound.Seal.Warning");
		if (Burning) Player.AddBuff(ModContent.BuffType<InfernalBurn>(), 2);
	}

	private static void Say(string key) => Main.NewText(Language.GetTextValue(key), new Color(255, 140, 70));

	// Applied from the flag rather than the buff, so no immunity or potion removes it.
	public override void UpdateBadLifeRegen() {
		if (!Burning) return;
		if (Player.lifeRegen > 0) Player.lifeRegen = 0;
		Player.lifeRegenTime = 0;
		Player.lifeRegen -= LifePerSecond * 2;
	}

	public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust,
		ref PlayerDeathReason damageSource) {
		if (Burning)
			damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Wispbound.Seal.Death", Player.name));
		return true;
	}
}
