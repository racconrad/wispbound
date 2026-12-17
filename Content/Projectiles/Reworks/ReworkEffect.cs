using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Reworks;

internal enum EffectKind { Nova, Seeker, Wave, Orbit, Zone }

internal enum EffectTone { Blood, Steel, Frost, Grave, Peel, Violet }

// The extra blows of the reworked weapons: a burst, a homing drop, a ground wave, circling flakes, a holding patch.
public partial class ReworkEffect : ModProjectile
{
	private const float Reach = 56f;

	private EffectKind Kind => (EffectKind)(int)Projectile.ai[0];
	private EffectTone Tone => (EffectTone)(int)Projectile.ai[1];
	private ref float Age => ref Projectile.localAI[0];

	public override string Texture => "Terraria/Images/Item_" + ItemID.StoneBlock;

	internal static void Spawn(Player owner, IEntitySource source, EffectKind kind, EffectTone tone, Vector2 at, Vector2 velocity, int damage, DamageClass type) {
		if (owner.whoAmI != Main.myPlayer) return;
		int index = Projectile.NewProjectile(source, at, velocity, ModContent.ProjectileType<ReworkEffect>(), System.Math.Max(1, damage), 3f,
			owner.whoAmI, (float)kind, (float)tone);
		Main.projectile[index].DamageType = type;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 30;
		Projectile.timeLeft = 180;
		Projectile.aiStyle = -1;
	}

	// Size and life depend on the kind, known only once ai is set.
	private void Begin() {
		(int width, int height, int life, int cooldown) = Kind switch {
			EffectKind.Nova => (96, 96, 16, -1),
			EffectKind.Seeker => (14, 14, 120, 30),
			EffectKind.Wave => (28, 44, 34, -1),
			EffectKind.Orbit => (150, 150, 130, 30),
			_ => (90, 36, 100, 30),
		};
		Vector2 centre = Projectile.Center;
		Projectile.width = width;
		Projectile.height = height;
		Projectile.Center = centre;
		Projectile.timeLeft = life;
		Projectile.localNPCHitCooldown = cooldown;
		if (Kind == EffectKind.Seeker) Projectile.penetrate = 1;
		if (!Main.dedServ) Appear();
	}

	public override void AI() {
		if (Age++ == 0f) Begin();
		if (Kind == EffectKind.Seeker) Seek();
		else if (Kind == EffectKind.Wave) HugGround();
		else Projectile.velocity = Vector2.Zero;
		if (!Main.dedServ) Shed();
	}

	private void Seek() {
		if (Age < 12f) return;
		NPC best = null;
		float near = 520f;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = npc.Distance(Projectile.Center);
			if (distance < near && npc.CanBeChasedBy()) (best, near) = (npc, distance);
		}
		if (best != null) Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(best.Center) * 13f, 0.12f);
	}

	// Steps up or down with the floor it runs along.
	private void HugGround() {
		int x = (int)(Projectile.Center.X / 16f), y = (int)(Projectile.Bottom.Y / 16f);
		for (int i = -3; i <= 4; i++)
			if (WorldGen.InWorld(x, y + i, 2) && WorldGen.SolidTile(x, y + i)) {
				Projectile.position.Y = (y + i) * 16f - Projectile.height;
				return;
			}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		if (Kind != EffectKind.Orbit) return null;
		for (int i = 0; i < 4; i++)
			if (Utils.CenteredRectangle(Flake(i), new Vector2(30f)).Intersects(targetHitbox)) return true;
		return false;
	}

	private Vector2 Flake(int index) => Projectile.Center + (Age * 0.09f + index * MathHelper.PiOver2).ToRotationVector2() * Reach;

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Kind == EffectKind.Zone) target.AddBuff(ModContent.BuffType<Common.Reworks.HeldBuff>(), 40);
		if (Tone == EffectTone.Frost) target.AddBuff(BuffID.Frostburn, 90);
	}
}
