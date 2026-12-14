using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.VanillaEvents.Eternia;

// Icon is the item that stands for the spell; Tier is the army level that opens it.
internal readonly record struct EterniaSpell(string Key, Color Tint, int Cost, int Cooldown, int Icon, int Tier = 1)
{
	internal bool Unlocked => DD2Event.OngoingDifficulty >= Tier;
}

// The crystal's own magic, paid with its mana.
internal static class EterniaSpells
{
	// Same order as the spell requests, from EventRequest.Stars on.
	internal static readonly EterniaSpell[] All = {
		new("Stars", new Color(255, 230, 130), 60, 60 * 25, ItemID.FallenStar),
		new("Shield", new Color(120, 255, 220), 80, 60 * 57, ItemID.CobaltShield),
		new("Sweep", new Color(90, 150, 255), 90, 60 * 40, ItemID.AquaScepter, Tier: 2),
		new("Laser", new Color(170, 90, 255), 200, 60 * 120, ItemID.LastPrism, Tier: 3),
		new("Mend", new Color(130, 255, 150), 80, 60 * 60, ItemID.LifeCrystal),
		new("Stasis", new Color(130, 220, 255), 70, 60 * 45, ItemID.FrostCore, Tier: 2),
		new("Purge", new Color(220, 130, 255), 150, 60 * 90, ItemID.PurificationPowder, Tier: 3),
		new("Fury", new Color(255, 120, 60), 90, 60 * 60, ItemID.WrathPotion, Tier: 2),
		new("Aegis", new Color(150, 190, 255), 120, 60 * 90, ItemID.PaladinsShield, Tier: 3),
	};

	internal static bool Enemy(NPC npc) => npc.active && !npc.friendly && NPCID.Sets.BelongsToInvasionOldOnesArmy[npc.type]
		&& npc.type != NPCID.DD2EterniaCrystal && npc.type != NPCID.DD2LanePortal;

	internal static bool Boss(NPC npc) => npc.type is NPCID.DD2Betsy or NPCID.DD2OgreT2 or NPCID.DD2OgreT3
		or NPCID.DD2DarkMageT1 or NPCID.DD2DarkMageT3;

	internal static void Cast(EventRequest request) {
		int slot = request - EventRequest.Stars;
		EterniaSpell spell = All[slot];
		if (!DD2Event.Ongoing || !spell.Unlocked || EterniaPower.Mana < spell.Cost || EterniaPower.Cooldowns[slot] > 0) return;
		// The ray is only for bosses; with none on the field nothing is spent.
		if (request == EventRequest.Laser && !BossPresent) return;
		int crystal = NPC.FindFirstNPC(NPCID.DD2EterniaCrystal);
		if (crystal < 0) return;
		EterniaPower.Mana -= spell.Cost;
		EterniaPower.Cooldowns[slot] = spell.Cooldown;
		Projectile.NewProjectile(new EntitySource_WorldEvent(), Main.npc[crystal].Center, Vector2.Zero,
			ModContent.ProjectileType<EterniaCastProj>(), 0, 0f, Main.myPlayer, (int)request, crystal);
		EterniaPower.Sync();
	}

	// The crystal has finished charging: the spell happens.
	internal static void Release(EventRequest request) {
		if (request == EventRequest.Stasis) EterniaPower.Stasis = EterniaLevel.StasisTicks;
		if (request == EventRequest.Fury) EterniaPower.Fury = EterniaLevel.FuryTicks;
		if (request == EventRequest.Aegis) EterniaPower.Aegis = EterniaLevel.AegisTicks;

		int crystal = NPC.FindFirstNPC(NPCID.DD2EterniaCrystal);
		if (crystal >= 0) Spawn(Main.npc[crystal], request, flare: true);
		switch (request) {
			case EventRequest.Sweep:
				if (crystal >= 0) Projectile.NewProjectile(new EntitySource_WorldEvent(), Main.npc[crystal].Center, Vector2.Zero,
					ModContent.ProjectileType<EterniaSweepProj>(), 0, 0f, Main.myPlayer);
				break;
			case EventRequest.Laser:
				foreach (NPC npc in Main.ActiveNPCs)
					if (Enemy(npc) && Boss(npc)) Projectile.NewProjectile(new EntitySource_WorldEvent(), npc.Center, Vector2.Zero,
						ModContent.ProjectileType<EterniaLaserProj>(), 0, 0f, Main.myPlayer, npc.whoAmI);
				break;
			default:
				Each(request);
				break;
		}
		EterniaPower.Sync();
	}

	internal static bool BossPresent {
		get {
			foreach (NPC npc in Main.ActiveNPCs)
				if (Enemy(npc) && Boss(npc)) return true;
			return false;
		}
	}

	// Spells that land one by one: on the crystal, or on every enemy.
	private static void Each(EventRequest request) {
		bool onCrystal = request is EventRequest.Shield or EventRequest.Mend or EventRequest.Fury or EventRequest.Aegis;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (onCrystal ? npc.type != NPCID.DD2EterniaCrystal : !Enemy(npc)) continue;
			if (request == EventRequest.Mend) Mend(npc);
			if (request == EventRequest.Shield) {
				EterniaPower.Shield = EterniaPower.ShieldMax = npc.lifeMax * EterniaLevel.ShieldPercent / 100;
				EterniaPower.ShieldTime = EterniaLevel.ShieldTicks;
			}
			Spawn(npc, request);
		}
	}

	private static void Mend(NPC crystal) {
		int heal = Math.Min(crystal.lifeMax * EterniaLevel.MendPercent / 100, crystal.lifeMax - crystal.life);
		crystal.life += heal;
		crystal.HealEffect(Math.Max(1, heal));
		crystal.netUpdate = true;
	}

	// A flare is only the crystal answering the cast; it strikes nothing.
	private static void Spawn(NPC target, EventRequest request, bool flare = false) => Projectile.NewProjectile(new EntitySource_WorldEvent(),
		target.Center, Vector2.Zero, ModContent.ProjectileType<EterniaSpellProj>(), 0, 0f, Main.myPlayer,
		target.whoAmI, (int)request, flare ? 1f : 0f);
}
