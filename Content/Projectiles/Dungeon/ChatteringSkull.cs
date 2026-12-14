using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Weapons.Dungeon;
using Wispbound.Content.NPCs.Dungeon;

namespace Wispbound.Content.Projectiles.Dungeon;

public class ChatteringSkull : ModProjectile, IMarkSource
{
	private static readonly Color Violet = new(164, 109, 224);
	private static readonly Color Bone = new(199, 184, 173);
	public Mark Mark => Mark.Void;

	public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 110;
	}

	public override void AI() {
		NPC best = null;
		float bestDist = 300f;
		foreach (NPC npc in Main.ActiveNPCs) {
			float d = npc.Distance(Projectile.Center);
			if (d < bestDist && npc.CanBeChasedBy(Projectile)) {
				bestDist = d;
				best = npc;
			}
		}
		if (best != null) {
			Vector2 desired = (best.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 10.5f;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.09f);
		}
		Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
		Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection < 0 ? MathHelper.Pi : 0f);
		// The jaw chatters.
		Projectile.frame = Projectile.timeLeft / 6 % 2;
		Lighting.AddLight(Projectile.Center, 0.35f, 0.2f, 0.55f);
		if (!Main.dedServ && Projectile.timeLeft % 2 == 0)
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center - Projectile.velocity + Main.rand.NextVector2Circular(6f, 6f),
				new Vector2(0f, -0.7f), Violet, 22, -0.03f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		Player owner = Main.player[Projectile.owner];
		BoneReassembly.Tag(target, owner, ReassembledBoneAlly.StyleMagic, Projectile.damage);
		if (!Main.dedServ) FlakeParticle.Spray(Flake.Grain, Projectile.Center, Bone, 6, 3f, 0.2f);
		if (owner.HeldItem.ModItem is GashadokuroSutra sutra) sutra.Bite(owner, target, Projectile.damage, Projectile.knockBack);
	}
}
