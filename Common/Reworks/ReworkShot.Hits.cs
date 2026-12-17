using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Reworks;

namespace Wispbound.Common.Reworks;

// What each weapon does on leaving the hand, on hitting and on dying. Runs on the owner.
public partial class ReworkShot
{
	// Shortswords are many items with one rework: marked with a bit no item id uses.
	private const int Short = 1 << 20;

	private void Launch(Projectile projectile, Player player) {
		ReworkPlayer arms = player.GetModPlayer<ReworkPlayer>();
		if (Weapon == ItemID.AquaScepter) {
			float pressure = arms.Pump();
			projectile.velocity *= 1f + 0.5f * pressure;
			projectile.damage = (int)(projectile.damage * (1f + 0.4f * pressure));
			if (projectile.penetrate > 0 && pressure > 0.5f) projectile.penetrate += 2;
		}
		if (Weapon == ItemID.SharpTears && arms.Every(Weapon, 6)) Ring(projectile, player, player.Center);
	}

	// Thorns of blood come up around the caster.
	private static void Ring(Projectile projectile, Player player, Vector2 at) {
		SoundEngine.PlaySound(SoundID.Item103, projectile.Center);
		for (int i = 0; i < 6; i++)
			ReworkEffect.Spawn(player, projectile.GetSource_FromThis(), EffectKind.Nova, EffectTone.Blood,
				at + (i * MathHelper.TwoPi / 6f).ToRotationVector2() * 70f, Vector2.Zero, projectile.damage / 2, projectile.DamageType);
	}

	public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
		if (Weapon == 0) return;
		if (Weapon == ItemID.SnowballCannon) modifiers.SourceDamage *= 1f + 0.6f * (Grown(projectile) - 1f);
		if (Weapon == ItemID.RedRyder && bounces > 0) {
			modifiers.SourceDamage *= 1f + 0.25f * bounces;
			if (Main.rand.NextFloat() < 0.15f * bounces) modifiers.SetCrit();
		}
		if ((Weapon & Short) != 0 && Main.player[projectile.owner].GetModPlayer<ReworkPlayer>().Riposte) modifiers.SourceDamage *= 2f;
	}

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (Weapon == 0) return;
		Player player = Main.player[projectile.owner];
		ReworkPlayer arms = player.GetModPlayer<ReworkPlayer>();
		var source = projectile.GetSource_FromThis();
		int damage = projectile.damage;
		DamageClass kind = projectile.DamageType;
		void Effect(EffectKind effect, EffectTone tone, Vector2 at, Vector2 velocity, int amount) =>
			ReworkEffect.Spawn(player, source, effect, tone, at, velocity, amount, kind);
		void Nth(int nth, System.Action run) {
			if (arms.Every(Weapon, nth)) run();
		}

		if ((Weapon & Short) != 0) {
			arms.Stabbed();
			arms.Riposte = false;
			return;
		}
		int gem = Gems.GemTraits.StaffOf(Weapon);
		if (gem >= 0) {
			Gems.GemTraits.Hit(player, source, target, gem, 1, damage, kind);
			return;
		}
		switch (Weapon) {
			case ItemID.EnchantedBoomerang:
				Nth(3, () => Effect(EffectKind.Seeker, EffectTone.Steel, target.Center, -Vector2.UnitY * 6f, damage * 2 / 3));
				break;
			case ItemID.IceBoomerang:
				Nth(3, () => Effect(EffectKind.Orbit, EffectTone.Frost, target.Center, Vector2.Zero, damage / 3));
				break;
			case ItemID.Flamarang:
				Nth(4, () => Effect(EffectKind.Zone, EffectTone.Blood, target.Bottom, Vector2.Zero, damage / 3));
				break;
			case ItemID.Blowpipe:
				target.AddBuff(BuffID.Poisoned, 240);
				Nth(5, () => Effect(EffectKind.Zone, EffectTone.Grave, target.Bottom, Vector2.Zero, damage / 3));
				break;
			case ItemID.SpaceGun:
				Nth(4, () => Effect(EffectKind.Nova, EffectTone.Steel, target.Center, Vector2.Zero, damage));
				break;
			case ItemID.FlintlockPistol:
				Nth(3, () => Effect(EffectKind.Nova, EffectTone.Peel, target.Center, Vector2.Zero, damage / 2));
				break;
			case ItemID.WandofSparking:
				Nth(3, () => Effect(EffectKind.Orbit, EffectTone.Peel, target.Center, Vector2.Zero, damage / 4));
				break;
			case ItemID.Harpoon:
				target.AddBuff(ModContent.BuffType<HarpoonedBuff>(), 180);
				ReworkNPC.Hook(target);
				break;
			case ItemID.ChainKnife:
				target.AddBuff(ModContent.BuffType<LaceratedBuff>(), 240);
				Nth(2, () => Effect(EffectKind.Seeker, EffectTone.Steel, target.Center, -Vector2.UnitY * 6f, damage * 2 / 3));
				break;
			case ItemID.Anchor or ItemID.KOCannon:
				Nth(3, () => {
					for (int side = -1; side <= 1; side += 2) Effect(EffectKind.Wave, EffectTone.Steel, target.Bottom, new Vector2(side * 9f, 0f), damage / 2);
				});
				break;
			case ItemID.Sandgun:
				target.AddBuff(BuffID.Confused, 120);
				break;
			case ItemID.SnowballCannon:
				target.AddBuff(BuffID.Frostburn, 120);
				break;
			case ItemID.NorthPole:
				Nth(4, () => Effect(EffectKind.Orbit, EffectTone.Frost, target.Center, Vector2.Zero, damage / 3));
				break;
			case ItemID.BloodRainBow:
				Nth(5, () => Effect(EffectKind.Nova, EffectTone.Blood, target.Center, Vector2.Zero, damage));
				break;
			case ItemID.VampireFrogStaff:
				Nth(6, () => {
					Effect(EffectKind.Nova, EffectTone.Blood, target.Center, Vector2.Zero, damage);
					player.Heal(2);
				});
				break;
			case ItemID.DripplerFlail:
				Nth(3, () => {
					for (int i = -1; i <= 1; i++) Effect(EffectKind.Seeker, EffectTone.Blood, target.Center, new Vector2(i * 5f, -7f), damage / 3);
				});
				break;
			case ItemID.SharpTears:
				target.AddBuff(ModContent.BuffType<LaceratedBuff>(), 120);
				break;
			case ItemID.SanguineStaff:
				Nth(8, () => Effect(EffectKind.Nova, EffectTone.Blood, target.Center, Vector2.Zero, damage * 3 / 2));
				break;
			case ItemID.Bananarang:
				Nth(4, () => Effect(EffectKind.Zone, EffectTone.Peel, target.Bottom, Vector2.Zero, damage / 3));
				break;
		}
	}

	// One mine sets off the others around it.
	public override void OnKill(Projectile projectile, int timeLeft) {
		if (Weapon != ItemID.ProximityMineLauncher || projectile.owner != Main.myPlayer) return;
		foreach (Projectile other in Main.ActiveProjectiles) {
			if (other.whoAmI == projectile.whoAmI || other.owner != projectile.owner || other.GetGlobalProjectile<ReworkShot>().Weapon != Weapon
				|| other.timeLeft <= 8 || other.Distance(projectile.Center) > 240f) continue;
			other.timeLeft = 8;
			other.netUpdate = true;
			for (int i = 1; i < 10; i++)
				new SparkParticle(Vector2.Lerp(projectile.Center, other.Center, i / 10f), Vector2.Zero, new Color(255, 180, 80), 0.8f, 16, 0.9f).Emit();
		}
	}

	private void Trail(Projectile projectile) {
		int dust = Weapon switch {
			ItemID.AquaScepter => DustID.Water,
			ItemID.SnowballCannon => DustID.Snow,
			ItemID.BloodRainBow or ItemID.VampireFrogStaff or ItemID.DripplerFlail or ItemID.SharpTears or ItemID.SanguineStaff => DustID.Blood,
			ItemID.Bananarang => DustID.YellowTorch,
			ItemID.RedRyder => DustID.Copper,
			ItemID.PaperAirplaneA or ItemID.PaperAirplaneB => DustID.Cloud,
			_ => -1,
		};
		if (dust >= 0 && Main.rand.NextBool(3))
			Dust.NewDustPerfect(projectile.Center, dust, projectile.velocity * 0.1f, 80, default, 1f).noGravity = true;
	}
}
