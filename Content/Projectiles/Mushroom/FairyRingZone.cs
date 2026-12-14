using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Mushroom;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Mushroom;

/// <summary>Friendly fairy ring created by Mushroom weapons: slows foes inside and ticks class-matched spore damage.</summary>
public class FairyRingZone : ModProjectile, IMarkSource
{
	public const int StyleMelee = 0;
	public const int StyleRanged = 1;
	public const int StyleMagic = 2;
	public const int StyleSummon = 3;
	private const int MaxRings = 3;

	public Mark Mark => Mark.Spore;
	public float Radius => Projectile.ai[0] > 0f ? Projectile.ai[0] : 84f;
	private int Style => (int)Projectile.ai[1];
	private ref float PulseTimer => ref Projectile.localAI[0];
	private ref float BonusLife => ref Projectile.localAI[1];

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 270;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 28;
	}

	public static void Spawn(IEntitySource source, int owner, Vector2 center, float radius, int style, int damage) {
		if (Main.myPlayer != owner)
			return;
		int type = ModContent.ProjectileType<FairyRingZone>();
		int count = 0;
		Projectile oldest = null;
		foreach (Projectile p in Main.ActiveProjectiles) {
			if (p.owner == owner && p.type == type) {
				count++;
				if (oldest == null || p.timeLeft < oldest.timeLeft)
					oldest = p;
			}
		}
		if (count >= MaxRings && oldest != null)
			oldest.Kill();
		Projectile.NewProjectile(source, center, Vector2.Zero, type, damage, 0f, owner, radius, style);
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Vector2 closest = targetHitbox.ClosestPointInRect(Projectile.Center);
		return Vector2.DistanceSquared(Projectile.Center, closest) <= Radius * Radius;
	}

	public override bool? CanDamage() => PulseTimer >= (Style == StyleMagic ? 26f : 34f);

	public override void AI() {
		ConfigureClass();
		Projectile.rotation += 0.035f;
		Lighting.AddLight(Projectile.Center, 0.25f, 0.55f, 0.9f);

		float r2 = Radius * Radius;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.CanBeChasedBy(Projectile) && Vector2.DistanceSquared(npc.Center, Projectile.Center) <= r2)
				FairyRingSlow.Apply(npc, 18);
		}

		PulseTimer++;
		float period = Style == StyleMagic ? 28f : 36f;
		if (PulseTimer > period)
			PulseTimer = 0f;

		if (Main.netMode != NetmodeID.Server)
			DrawRing();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Style == StyleMagic && BonusLife < 120f) {
			Projectile.timeLeft += 15;
			BonusLife += 15f;
		}
	}

	private void ConfigureClass() {
		Projectile.DamageType = Style switch {
			StyleMelee => DamageClass.Melee,
			StyleRanged => DamageClass.Ranged,
			StyleMagic => DamageClass.Magic,
			_ => DamageClass.Summon,
		};
	}

	private void DrawRing() {
		Color color = VfxPalette.For(this);
		for (int i = 0; i < 4; i++) {
			float angle = Main.rand.NextFloat(MathHelper.TwoPi);
			VfxArt.SpawnDust(Projectile.Center + angle.ToRotationVector2() * Radius, Vector2.Zero, DustID.TintableDustLighted, color, 1.05f);
		}
		// Rotating clock-hand shimmer inside the fairy ring.
		Vector2 hand = Projectile.rotation.ToRotationVector2() * (Radius * 0.65f);
		VfxArt.SpawnDust(Projectile.Center + hand, Vector2.Zero, DustID.TintableDustLighted, color, 0.8f);
	}
}
