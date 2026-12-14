using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Mushroom;

public partial class RingSporeArrow : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;
	private bool IsEcho => Projectile.ai[0] > 0f;
	private bool echoed;
	private bool spawnedRing;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.arrow = true;
		Projectile.friendly = true;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 240;
	}

	public override void AI() {
		Projectile.velocity.Y += 0.08f;
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.7f);
		Shed();

		if (!IsEcho && !echoed && Main.myPlayer == Projectile.owner)
			TryTimeEcho();
	}

	private void TryTimeEcho() {
		int ringType = ModContent.ProjectileType<FairyRingZone>();
		foreach (Projectile ring in Main.ActiveProjectiles) {
			if (ring.owner != Projectile.owner || ring.type != ringType)
				continue;
			float r = ring.ai[0] > 0f ? ring.ai[0] : 84f;
			if (Vector2.Distance(Projectile.Center, ring.Center) > r)
				continue;
			echoed = true;
			Vector2 aim = FindEchoDirection(ring.Center, r);
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, aim * 12f,
				Type, Projectile.damage / 2, Projectile.knockBack * 0.5f, Projectile.owner, 1f);
			return;
		}
	}

	private Vector2 FindEchoDirection(Vector2 center, float radius) {
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.CanBeChasedBy(Projectile) && Vector2.Distance(npc.Center, center) <= radius * 1.4f)
				return (npc.Center - Projectile.Center).SafeNormalize(Projectile.velocity.SafeNormalize(Vector2.UnitX));
		}
		return Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(0.14f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => TrySpawnRing(target.Center);

	public override void OnKill(int timeLeft) {
		Burst();
		if (timeLeft > 0)
			TrySpawnRing(Projectile.Center);
	}

	private void TrySpawnRing(Vector2 pos) {
		if (IsEcho || spawnedRing)
			return;
		spawnedRing = true;
		FairyRingZone.Spawn(Projectile.GetSource_FromThis(), Projectile.owner, pos, 80f,
			FairyRingZone.StyleRanged, Projectile.damage / 3);
	}
}
