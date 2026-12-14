using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Hollow;

public class NestedBolt : ModProjectile, IMarkSource
{
	private const int MaxGeneration = 2;
	private const float ChainRange = 520f;
	private int Generation => (int)Projectile.ai[0];
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.friendly = true;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 180;
		Projectile.extraUpdates = 1;
	}

	// ai[1] and ai[2] hold the NPCs (index + 1) the earlier bolts of this chain already struck.
	public override bool? CanHitNPC(NPC target) => target.whoAmI + 1 == Projectile.ai[1] || target.whoAmI + 1 == Projectile.ai[2] ? false : null;

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		if (Generation > 0) {
			if (Projectile.timeLeft > 90)
				Projectile.timeLeft = 90;
		}
		else if (++Projectile.localAI[0] > 30f) {
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.1f, 16f);
		}
		if (!Main.dedServ)
			Lighting.AddLight(Projectile.Center, 0.1f, 0.06f, 0.25f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Generation >= MaxGeneration || Main.myPlayer != Projectile.owner)
			return;

		NPC next = null;
		float best = ChainRange;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = npc.Distance(target.Center);
			bool struck = npc.whoAmI + 1 == Projectile.ai[1] || npc.whoAmI + 1 == Projectile.ai[2];
			if (npc.whoAmI == target.whoAmI || struck || distance >= best || !npc.CanBeChasedBy(Projectile)
				|| !Collision.CanHitLine(target.Center, 1, 1, npc.Center, 1, 1))
				continue;
			best = distance;
			next = npc;
		}
		if (next == null)
			return;

		Vector2 velocity = (next.Center - target.Center).SafeNormalize(Vector2.UnitX) * 14f;
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, velocity, Type, System.Math.Max(1, (int)(Projectile.damage * 0.6f)),
			Projectile.knockBack * 0.6f, Projectile.owner, Generation + 1, target.whoAmI + 1, Projectile.ai[1]);
	}
}
