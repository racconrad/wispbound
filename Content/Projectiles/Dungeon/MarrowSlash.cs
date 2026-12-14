using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Dungeon;
using Wispbound.Content.Projectiles.Dungeon;

namespace Wispbound.Content.Projectiles.Dungeon;

public class MarrowSlash : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 26;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.friendly = true;
		Projectile.penetrate = 3;
		Projectile.timeLeft = 22;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 12;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Projectile.velocity *= 0.94f;
		Lighting.AddLight(Projectile.Center, 0.35f, 0.2f, 0.55f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		BoneReassembly.Tag(target, Main.player[Projectile.owner], ReassembledBoneAlly.StyleMelee, Projectile.damage);
}
