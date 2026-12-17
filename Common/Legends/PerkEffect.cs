using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Legends;

// The small extras the weapons of PerkRules throw, drawn with the game's own projectile textures.
// ai[0]: kind; ai[1]: style or texture, by kind; ai[2]: bounces left of a bit.
public partial class PerkEffect : ModProjectile
{
	public enum Kind { Burst, Missile, Bit, Bolt, Puddle }

	public const float Echo = 1f, Pop = 2f;
	private const int MaxBits = 14;

	private Kind Mode => (Kind)(int)Projectile.ai[0];
	private int Param => (int)Projectile.ai[1];
	private int Bounces => (int)Projectile.ai[2];
	private ref float Age => ref Projectile.localAI[0];

	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.MagicMissile;

	// Bits come in pairs from every shot, so they are capped.
	internal static bool Crowded(Player owner) {
		int count = 0;
		foreach (Projectile p in Main.ActiveProjectiles)
			if (p.owner == owner.whoAmI && p.ModProjectile is PerkEffect { Mode: Kind.Bit }) count++;
		return count >= MaxBits;
	}

	internal static bool PuddleNear(Player owner, Vector2 at) {
		foreach (Projectile p in Main.ActiveProjectiles)
			if (p.owner == owner.whoAmI && p.ModProjectile is PerkEffect { Mode: Kind.Puddle } && p.Distance(at) < 56f) return true;
		return false;
	}

	internal static void Spawn(IEntitySource source, Player owner, Kind kind, Vector2 at, Vector2 velocity, int damage,
		DamageClass type, float param = 0f, float bounces = 0f) {
		if (owner.whoAmI != Main.myPlayer) return;
		int index = Projectile.NewProjectile(source, at, velocity, ModContent.ProjectileType<PerkEffect>(),
			System.Math.Max(1, damage), 1f, owner.whoAmI, (float)kind, param, bounces);
		if (index < Main.maxProjectiles) Main.projectile[index].DamageType = type;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 60;
	}

	// Size and life depend on the kind, known only once ai is set.
	private void Begin() {
		Vector2 at = Projectile.Center;
		(int width, int height, int life, int pierce) = Mode switch {
			Kind.Burst => (70, 70, 12, -1),
			Kind.Missile => (12, 12, 90, 1),
			Kind.Bit => (14, 14, Bounces > 0 ? 80 : 24, 1),
			Kind.Bolt => (14, 34, 60, 1),
			_ => (56, 14, 150, -1),
		};
		Projectile.width = width;
		Projectile.height = height;
		Projectile.Center = at;
		Projectile.timeLeft = life;
		Projectile.penetrate = pierce;
		Projectile.tileCollide = Mode is Kind.Missile or Kind.Bit or Kind.Bolt;
		if (pierce != -1) return;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = Mode == Kind.Burst ? -1 : 40;
	}

	public override bool ShouldUpdatePosition() => Mode != Kind.Burst && Mode != Kind.Puddle;

	public override bool? CanDamage() => Mode == Kind.Burst && Age >= 4 ? false : null;

	public override void AI() {
		if (Age++ == 0f) Begin();
		switch (Mode) {
			case Kind.Missile:
				Seek();
				break;
			case Kind.Bit:
				if (Bounces > 0) Projectile.velocity.Y += 0.25f;
				Projectile.rotation = Bounces > 0 ? Projectile.rotation + 0.3f : Projectile.velocity.ToRotation() + MathHelper.PiOver2;
				break;
		}
		if (!Main.dedServ) Shed();
	}

	private void Seek() {
		NPC best = null;
		float near = 420f;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = npc.Distance(Projectile.Center);
			if (distance < near && npc.CanBeChasedBy(Projectile)) (best, near) = (npc, distance);
		}
		if (best != null) Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(best.Center) * 10f, 0.1f);
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (Mode != Kind.Bit || Bounces <= 0) return true;
		Projectile.ai[2]--;
		if (Projectile.velocity.X != oldVelocity.X) Projectile.velocity.X = -oldVelocity.X * 0.8f;
		if (Projectile.velocity.Y != oldVelocity.Y) Projectile.velocity.Y = -oldVelocity.Y * 0.8f;
		return false;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Mode == Kind.Puddle) target.AddBuff(BuffID.Ichor, 300);
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ || Mode is Kind.Burst or Kind.Puddle) return;
		for (int i = 0; i < 8; i++)
			Dust.NewDustPerfect(Projectile.Center, Style.Dust, Main.rand.NextVector2Circular(3f, 3f), 80, Tint, 1.4f).noGravity = true;
	}
}
