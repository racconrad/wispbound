using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Moon;

// What each class draws from a released moon while it lasts.
public partial class MoonPowers
{
	private const float SigilWindow = 1.2f, SigilEdge = 0.1f, MeleeHaste = 0.2f, RangedCrit = 20f;
	private const int MeleeGuard = 15, SummonGuard = 10, SummonBite = 10, HeartWait = 30, Hearts = 6, LeastHeal = 5;

	private int healed, hearts, heartWait;
	private float owed;

	private void ResetHarvest() => (healed, owed, hearts, heartWait) = (0, 0f, 0, 0);

	public override void PostUpdateEquips() {
		if (Active(Blessing.Edge, MoonStyle.Melee)) Player.GetAttackSpeed(DamageClass.Melee) += MeleeHaste;
		if (Active(Blessing.Reverie, MoonStyle.Melee)) Player.statDefense += MeleeGuard;
		if (Active(Blessing.Reverie, MoonStyle.Ranged)) Player.GetCritChance(DamageClass.Generic) += RangedCrit;
		if (Active(Blessing.Harvest, MoonStyle.Summon)) Player.statDefense += SummonGuard;
	}

	public override bool CanConsumeAmmo(Item weapon, Item ammo) => !Active(Blessing.Edge, MoonStyle.Ranged);

	public override void ModifyManaCost(Item item, ref float reduce, ref float mult) {
		if (Active(Blessing.Edge, MoonStyle.Magic)) mult = 0f;
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		MoonStyle dealt = MoonStyles.Of(modifiers.DamageType);
		if (Active(Blessing.Edge)) {
			// A class moon sharpens its own class; on another mod's weapon it sharpens everything.
			MoonStyle style = styles[(int)Blessing.Edge];
			float bonus = style switch { MoonStyle.Melee => 0.35f, MoonStyle.Summon => 0.5f, _ => 0.3f };
			if (style == MoonStyle.Foreign || style == dealt) modifiers.FinalDamage *= 1f + bonus + (Sigil ? SigilEdge : 0f);
		}
		// The moons that only protect also arm their wielder while they last.
		if (Sigil && (Active(Blessing.Harvest) || Active(Blessing.Guard))) modifiers.FinalDamage *= SigilWindow;
		if (dealt == MoonStyle.Summon && Active(Blessing.Reverie, MoonStyle.Summon) && MoonDrowsyNPC.Asleep(target))
			modifiers.FlatBonusDamage += SummonBite;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		// Dummies and critters feed nothing.
		if (target.immortal || target.lifeMax <= 5) return;
		Roll();
		recent[second % Seconds] += damageDone;
		if (Active(Blessing.Harvest)) Reap(target, hit, damageDone);
	}

	private void Reap(NPC target, NPC.HitInfo hit, int damageDone) {
		MoonStyle style = styles[(int)Blessing.Harvest];
		if (style == MoonStyle.Summon && MoonStyles.Of(hit.DamageType) != MoonStyle.Summon) return;
		if (style == MoonStyle.Ranged && hit.Crit) DropHeart(target);
		bool leech = style is MoonStyle.Melee or MoonStyle.Summon;
		int room = (int)(Player.statLifeMax2 * (leech ? 0.3f : 0.25f)) - healed;
		if (room <= 0) return;
		owed += damageDone * (leech ? 0.08f : 0.05f);
		int heal = Math.Min((int)owed, room);
		if (heal < LeastHeal) return;
		owed -= heal;
		healed += heal;
		Player.Heal(heal);
	}

	private void DropHeart(NPC target) {
		if (heartWait > 0 || hearts >= Hearts) return;
		(heartWait, hearts) = (HeartWait, hearts + 1);
		int heart = Item.NewItem(Player.GetSource_OnHit(target), target.getRect(), ItemID.Heart);
		if (Main.netMode == NetmodeID.MultiplayerClient) NetMessage.SendData(MessageID.SyncItem, number: heart, number2: 1f);
	}
}
