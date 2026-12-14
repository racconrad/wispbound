using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Common.Players
{
	public partial class ResonancePlayer : ModPlayer
	{
		private static readonly string[] ChaosNames = {
			"Damage", "Speed", "Critical", "Regeneration", "Protection", "Resonance", "Mana", "Reckless"
		};

		public float reactionDamageMult = 1f;
		public int reactionCooldownTicks = 60;
		public float echoChance;
		public int healOnReaction;
		public bool chaosDiceEquipped;
		public bool voidFocusEquipped;
		public bool voidHeartEquipped;
		public bool resonancePrismEquipped;
		public bool echoCoreEquipped;
		public bool prismaticCatalystEquipped;
		public int SoulRendHealCooldown;
		public int healReactionCooldown;
		public uint discoveredMask;
		public readonly int[] gearRank = new int[GearInfo.Count];
		public int crystalHealCooldown; public Mark tonicMark;

		public int Rank(GearId id) => gearRank[(int)id];
		public Mark shardElement; public int shardTier, shardItem;

		internal int chaosRoll = -1;
		private int chaosRollTicks, tonicHits;
		private int meleeStreak, rangedStreak, magicStreak, lastMagicItem, spellWeaveTimer;

		public override void ResetEffects() {
			reactionDamageMult = 1f;
			reactionCooldownTicks = 60;
			echoChance = 0f;
			healOnReaction = 0;
			chaosDiceEquipped = false;
			voidFocusEquipped = false;
			voidHeartEquipped = false;
			resonancePrismEquipped = false;
			echoCoreEquipped = false;
			prismaticCatalystEquipped = false;
			System.Array.Clear(gearRank); tonicMark = Mark.None; shardElement = Mark.None; shardTier = shardItem = 0;
		}

		public override void PostUpdate() {
			if (SoulRendHealCooldown > 0) SoulRendHealCooldown--;
			if (healReactionCooldown > 0) healReactionCooldown--; if (crystalHealCooldown > 0) crystalHealCooldown--;
			if (spellWeaveTimer > 0 && --spellWeaveTimer == 0) lastMagicItem = 0;
			TickAccessories();
		}

		public override void UpdateDead() {
			ResetEffects();
			chaosRoll = -1; chaosRollTicks = 0;
			meleeStreak = rangedStreak = magicStreak = lastMagicItem = spellWeaveTimer = 0;
			ResetAccessoryState();
		}

		public override void SaveData(TagCompound tag) {
			if (discoveredMask != 0) tag["resonanceDiscovered"] = discoveredMask;
		}

		public override void LoadData(TagCompound tag) =>
			discoveredMask = tag.ContainsKey("resonanceDiscovered") ? tag.Get<uint>("resonanceDiscovered") : 0u;

		// Hint bits share the saved mask, above the highest ReactionId.
		internal const int MarkHint = 30, ReactionHint = 31;

		public bool TryMarkDiscovered(ReactionId id) => id != ReactionId.None && TryHint((int)id);

		internal bool TryHint(int bit) {
			uint flag = 1u << bit;
			if ((discoveredMask & flag) != 0) return false;
			discoveredMask |= flag;
			return true;
		}

		public void PrepareHit(ref ResonanceHit hit, bool hadDynamicOverride) {
			if (tonicMark != Mark.None && !hit.IsMinion && ++tonicHits >= 4) { tonicHits = 0; hit.Mark = tonicMark; return; }
			if (hadDynamicOverride) return;

			if (hit.HitClass == HitClass.Melee && ((++meleeStreak % 3 == 0) || (hit.IsCloseMelee && hit.IsCrit)))
				hit.Mark = hit.Mark is Mark.Static or Mark.Void ? Mark.Shard : Mark.Static;
			else if (hit.HitClass == HitClass.Ranged && (++rangedStreak % 4 == 0 || hit.IsCrit))
				hit.Mark = hit.Mark is Mark.Static or Mark.Void ? Mark.Shard : Mark.Static;
			else if (hit.HitClass == HitClass.Magic && hit.ItemType > 0) {
				if (lastMagicItem > 0 && lastMagicItem != hit.ItemType && spellWeaveTimer > 0)
					hit.Mark = hit.Mark == Mark.Haunt ? Mark.Static : Mark.Haunt;
				else if (++magicStreak % 4 == 0)
					hit.Mark = hit.Mark == Mark.Static ? Mark.Haunt : Mark.Static;
				lastMagicItem = hit.ItemType;
				spellWeaveTimer = 240;
			}
		}

		public override void PostUpdateEquips() {
			if (!chaosDiceEquipped || !Player.active || Player.dead || (Main.netMode == NetmodeID.MultiplayerClient && Player.whoAmI != Main.myPlayer)) {
				if (Main.netMode == NetmodeID.Server && chaosRoll >= 0) ResonanceNet.SendChaosRoll(Player.whoAmI, -1);
				if (Main.netMode != NetmodeID.MultiplayerClient) chaosRoll = -1;
				chaosRollTicks = 0; return;
			}
			if (Main.netMode != NetmodeID.MultiplayerClient && --chaosRollTicks <= 0) {
				chaosRoll = Main.rand.Next(ChaosNames.Length); chaosRollTicks = 600;
				if (Main.netMode == NetmodeID.Server) ResonanceNet.SendChaosRoll(Player.whoAmI, chaosRoll);
				else AnnounceChaos();
			}
			switch (chaosRoll) {
				case 0: Player.GetDamage(DamageClass.Generic) += 0.3f; break;
				case 1: Player.moveSpeed += 0.25f; break;
				case 2: Player.GetCritChance(DamageClass.Generic) += 15f; break;
				case 3: Player.lifeRegen += 6; break;
				case 4: Player.endurance += 0.2f; break;
				case 5: reactionDamageMult += 0.5f; break;
				case 6: Player.statManaMax2 = (int)(Player.statManaMax2 * 1.5f); Player.manaCost = 0f; break;
				case 7: Player.statDefense *= 0.85f; reactionDamageMult *= 2f; break;
			}
		}

		internal void ReceiveChaosRoll(int roll) {
			if (roll < -1 || roll >= ChaosNames.Length) return;
			chaosRoll = roll;
			if (roll >= 0 && Player.active && !Player.dead) AnnounceChaos();
		}

		private void AnnounceChaos() {
			Color color = chaosRoll == 7 ? Color.Purple : Color.Gold;
			SoundEngine.PlaySound(SoundID.Item4 with { Pitch = chaosRoll == 7 ? -0.35f : 0.35f, Volume = 0.5f }, Player.Center);
			CombatText.NewText(Player.Hitbox, color, Language.GetTextValue($"Mods.Wispbound.Resonance.Chaos.{ChaosNames[chaosRoll]}"));
			for (int i = 0; i < 8; i++) {
				VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Player.Hitbox), Main.rand.NextVector2Circular(2f, 2f) * 1.6f,
					DustID.TintableDustLighted, color, 1.1f, ambient: false);
			}
		}
	}
}
