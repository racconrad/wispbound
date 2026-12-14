using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Wispbound.Content.Items.Moon;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Content.NPCs.Bosses;

// Shot is the projectile damage handed to the game, which doubles it in Classic.
public readonly record struct BossSpec(int Life, int Defense, int Contact, int Shot, int Width, int Height,
	int Interval, int Worth, Color Tint);

// A flying boss: hovers beside its target, attacks in rotation, gets faster below half life and sometimes dashes.
public abstract partial class WispBoss : ModNPC
{
	protected abstract BossSpec Spec { get; }
	internal int ShotDamage => Spec.Shot;

	// Progression loot taken from vanilla, so the mod adds no material per boss.
	protected abstract (int Item, int Min, int Max)[] Rewards { get; }

	public override void SetStaticDefaults() {
		// Two frames: idle and attack.
		Main.npcFrameCount[Type] = 2;
		NPCID.Sets.MPAllowedEnemies[Type] = true;
		NPCID.Sets.BossBestiaryPriority.Add(Type);
		NPCID.Sets.TrailCacheLength[Type] = 8;
		NPCID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		BossSpec spec = Spec;
		NPC.width = spec.Width;
		NPC.height = spec.Height;
		NPC.lifeMax = spec.Life;
		NPC.defense = spec.Defense;
		NPC.damage = spec.Contact;
		NPC.knockBackResist = 0f;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.aiStyle = -1;
		NPC.boss = true;
		NPC.npcSlots = 10f;
		NPC.value = Item.buyPrice(gold: spec.Worth / 2);
		NPC.HitSound = SoundID.NPCHit2;
		NPC.DeathSound = SoundID.NPCDeath10;
		NPC.SpawnWithHigherTime(30);
		Music = Main.hardMode ? MusicID.Boss3 : MusicID.Boss2;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
		NPC.lifeMax = (int)(NPC.lifeMax * 0.7f * bossAdjustment * balance);
		NPC.damage = (int)(NPC.damage * 0.75f);
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
		bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement($"Mods.Wispbound.Bestiary.{Name}"));

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
		cooldownSlot = ImmunityCooldownID.Bosses;
		return true;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		foreach ((int item, int min, int max) in Rewards)
			npcLoot.Add(ItemDropRule.Common(item, 1, min, max));
	}

	public override void OnKill() => DownedBossSystem.MarkDowned(Name);
}
