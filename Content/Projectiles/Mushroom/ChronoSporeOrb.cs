using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Mushroom;

/// <summary>Travels to the cast point then blooms into a wide slowing Fairy Ring.</summary>
public class ChronoSporeOrb : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;
	private bool bloomed;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 45;
	}

	public override void AI() {
		Projectile.rotation += 0.16f;
		Lighting.AddLight(Projectile.Center, 0.25f, 0.55f, 0.9f);
		Vector2 goal = new(Projectile.ai[0], Projectile.ai[1]);
		if (Vector2.Distance(Projectile.Center, goal) < 20f)
			Projectile.Kill();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Bloom(target.Center);
	public override void OnKill(int timeLeft) => Bloom(Projectile.Center);

	private void Bloom(Vector2 pos) {
		if (bloomed)
			return;
		bloomed = true;
		FairyRingZone.Spawn(Projectile.GetSource_FromThis(), Projectile.owner, pos, 104f,
			FairyRingZone.StyleMagic, (int)(Projectile.damage * 0.65f));
	}
}
