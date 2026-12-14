using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Dungeon;

namespace Wispbound.Content.Projectiles.Dungeon;

public class MarrowBolt : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.arrow = true;
		Projectile.friendly = true;
		Projectile.penetrate = 2;
		Projectile.timeLeft = 240;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 12;
	}

	public override void AI() {
		Projectile.velocity.Y += 0.08f;
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		Lighting.AddLight(Projectile.Center, 0.3f, 0.18f, 0.48f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		BoneReassembly.Tag(target, Main.player[Projectile.owner], ReassembledBoneAlly.StyleRanged, Projectile.damage);
}
