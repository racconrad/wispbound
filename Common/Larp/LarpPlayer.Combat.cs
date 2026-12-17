using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Wispbound.Common.Larp;

// What a character cannot do: other classes' weapons barely scratch and tools do not hurt at all.
// shortcut: only hits on creatures are limited, player against player is untouched; limit ModifyHurt if duels matter.
public partial class LarpPlayer
{
	private bool ouch;

	private static bool Tool(Item item) => item.pick > 0 || item.axe > 0 || item.hammer > 0;

	private static LarpClass Of(Item item) => LarpRules.Of(item.CountsAsClass(Terraria.ModLoader.DamageClass.Summon),
		item.CountsAsClass(Terraria.ModLoader.DamageClass.Magic), item.CountsAsClass(Terraria.ModLoader.DamageClass.Ranged),
		item.CountsAsClass(Terraria.ModLoader.DamageClass.Melee));

	private static LarpClass Of(Projectile shot) => LarpRules.Of(shot.CountsAsClass(Terraria.ModLoader.DamageClass.Summon),
		shot.CountsAsClass(Terraria.ModLoader.DamageClass.Magic), shot.CountsAsClass(Terraria.ModLoader.DamageClass.Ranged),
		shot.CountsAsClass(Terraria.ModLoader.DamageClass.Melee));

	private bool Unknown(LarpClass pick) => pick != LarpClass.None && pick != Class;

	// A weapon this character has no idea how to use.
	internal bool Foreign(Item item) =>
		LarpWorld.On && !item.IsAir && item.damage > 0 && item.ammo == 0 && !Tool(item) && Unknown(Of(item));

	private void Complain() {
		if (hush > 0) return;
		hush = 90;
		Say(Text(Class == LarpClass.None ? "Undecided" : "Clueless"), Color.White);
	}

	public override bool? CanHitNPCWithItem(Item item, NPC target) => LarpWorld.On && Tool(item) ? false : null;

	public override bool? CanHitNPCWithProj(Projectile proj, NPC target) =>
		LarpWorld.On && proj.aiStyle == ProjAIStyleID.Drill ? false : null;

	public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) {
		if (Foreign(item)) Feeble(ref modifiers);
	}

	public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
		if (LarpWorld.On && Unknown(Of(proj))) Feeble(ref modifiers);
	}

	private void Feeble(ref NPC.HitModifiers modifiers) {
		modifiers.SetMaxDamage(Main.rand.Next(1, 6));
		modifiers.DisableCrit();
		Complain();
	}

	// Queued: hurting in the middle of starting a swing would cut it in half.
	internal void HurtSelf() => ouch = true;

	private void Ouch() {
		if (!ouch) return;
		ouch = false;
		LarpCues.Bonk(Player.Top);
		Say(Line("SelfHit"), Color.OrangeRed);
		Player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Wispbound.Larp.Death.Self", Player.name)),
			System.Math.Max(10, Player.statLifeMax2 / 20), -Player.direction, armorPenetration: 999f, dodgeable: false);
	}

	public override void PostUpdate() {
		if (Player.whoAmI != Main.myPlayer || !LarpWorld.On) return;
		if (hush > 0) hush--;
		Choose();
		Ouch();
		// A mage's weapon in the wrong hands: how was mana recharged again?
		if (Foreign(Player.HeldItem) && Of(Player.HeldItem) == LarpClass.Mage) {
			Player.manaRegenDelay = System.Math.Max(Player.manaRegenDelay, 30);
			Player.manaRegenCount = 0;
		}
		if (Class != LarpClass.None) Antics();
	}
}
