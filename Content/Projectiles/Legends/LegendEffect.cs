using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Legends;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Legends;

// The blows the twelve add: waiting spectral swords, circling scythes, pillars of fire and the shadow cut.
// ai[0]: kind; ai[1]: sword slot, scythe target or shadow stacks, by kind.
public partial class LegendEffect : ModProjectile
{
	public enum Kind { Sword, Scythe, Pillar, Shadow }

	private Kind Mode => (Kind)(int)Projectile.ai[0];
	private int Value => (int)Projectile.ai[1];
	private ref float Age => ref Projectile.localAI[0];
	private bool Loose => Projectile.ai[2] == 1f;
	private VfxTrail trail;

	public override string Texture => "Terraria/Images/Item_" + ItemID.EnchantedSword;

	internal static void Spawn(IEntitySource source, Player owner, Kind kind, Vector2 at, Vector2 velocity, int damage, int value) {
		if (owner.whoAmI != Main.myPlayer) return;
		int index = Projectile.NewProjectile(source, at, velocity, ModContent.ProjectileType<LegendEffect>(),
			System.Math.Max(1, damage), 3f, owner.whoAmI, (float)kind, value);
		if (index < Main.maxProjectiles) Main.projectile[index].DamageType = owner.HeldItem.DamageType;
	}

	internal static bool Hovering(Player owner, int slot) {
		foreach (Projectile p in Main.ActiveProjectiles)
			if (p.owner == owner.whoAmI && p.ModProjectile is LegendEffect { Mode: Kind.Sword, Loose: false } sword && sword.Value == slot)
				return true;
		return false;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 30;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 30;
		Projectile.timeLeft = 600;
	}

	// Size and life depend on the kind, known only once ai is set.
	private void Begin() {
		Vector2 at = Projectile.Center;
		(int width, int height, int life) = Mode switch {
			Kind.Scythe => (30, 30, 90),
			Kind.Pillar => (40, 150, 36),
			Kind.Shadow => (60, 60, 30 + 8 * Value),
			_ => (30, 30, 600),
		};
		Projectile.width = width;
		Projectile.height = height;
		Projectile.Center = Mode == Kind.Pillar ? at - new Vector2(0f, height / 2f) : at;
		Projectile.timeLeft = life;
	}

	public override bool ShouldUpdatePosition() => Mode == Kind.Shadow || Mode == Kind.Sword && Loose;

	public override bool? CanDamage() => Mode == Kind.Sword && !Loose ? false : null;

	public override void AI() {
		if (Age++ == 0f) Begin();
		Player owner = Main.player[Projectile.owner];
		switch (Mode) {
			case Kind.Sword:
				Hover(owner);
				break;
			case Kind.Scythe:
				if (Main.npc[Value] is { active: true } held) Projectile.Center = held.Center + (Age * 0.18f).ToRotationVector2() * 46f;
				Projectile.rotation += 0.45f;
				break;
			case Kind.Shadow:
				Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
				break;
		}
		if (!Main.dedServ) Shed();
	}

	// Circles the wielder until a blow of theirs shows where to go.
	private void Hover(Player owner) {
		if (Loose) {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
			return;
		}
		if (owner.dead) {
			Projectile.Kill();
			return;
		}
		Projectile.Center = owner.MountedCenter + (Age * 0.06f + Value * MathHelper.TwoPi / 3f).ToRotationVector2() * 58f;
		Projectile.rotation += 0.12f;
		LegendPlayer legend = owner.GetModPlayer<LegendPlayer>();
		// Only a blow landed after it appeared, a moment apart for each sword.
		if (Projectile.owner != Main.myPlayer || Age < 20 + Value * 8 || Main.GameUpdateCount - legend.LastHitAt > 2 || legend.LastHit < 0
			|| Main.npc[legend.LastHit] is not { active: true } target) return;
		Projectile.ai[2] = 1f;
		Projectile.velocity = Projectile.DirectionTo(target.Center) * 17f;
		Projectile.timeLeft = 60;
		Projectile.netUpdate = true;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Mode == Kind.Pillar) target.AddBuff(BuffID.OnFire3, 180);
		if (Mode == Kind.Shadow && target.life <= 0) Main.player[Projectile.owner].GetModPlayer<LegendPlayer>().Claimed();
	}
}
