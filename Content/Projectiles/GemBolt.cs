using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Gems;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles;

// The gem staff's bolt. ai0: the staff's sockets as GemPack holds them.
public class GemBolt : ModProjectile, IMarkSource
{
	private int Packed => (int)Projectile.ai[0];
	public override string Texture => "Terraria/Images/Projectile_0";

	public Mark Mark => GemTraits.MarkOf(GemPack.Dominant(Packed));

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.timeLeft = 160;
		Projectile.extraUpdates = 1;
		Projectile.penetrate = 1;
		Projectile.ignoreWater = true;
	}

	// Sapphire lets the bolt through one more enemy a gem.
	public override void OnSpawn(Terraria.DataStructures.IEntitySource source) => Projectile.penetrate = 1 + GemPack.Count(Packed, 2);

	public override void AI() {
		int homing = GemPack.Count(Packed, 0);
		if (homing > 0 && Projectile.timeLeft < 140) {
			NPC target = null;
			foreach (NPC npc in Main.ActiveNPCs)
				if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < 300f + 120f * homing && (target == null || npc.Distance(Projectile.Center) < target.Distance(Projectile.Center))) target = npc;
			if (target != null)
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * Projectile.velocity.Length(), 0.05f * homing);
		}
		Color tint = GemTraits.ColorOf(GemPack.Dominant(Packed));
		VfxArt.SpawnDust(Projectile.Center, Vector2.Zero, DustID.TintableDustLighted, tint, 1f);
		Lighting.AddLight(Projectile.Center, tint.ToVector3() * 0.4f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		var source = Projectile.GetSource_FromThis();
		Player owner = Main.player[Projectile.owner];
		for (int gem = 0; gem < GemTraits.Count; gem++) {
			int level = GemPack.Count(Packed, gem);
			if (level > 0) GemTraits.Hit(owner, source, target, gem, level, Projectile.damage, Projectile.DamageType);
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, GemTraits.ColorOf(GemPack.Dominant(Packed)), 14f, 0.9f);
		return false;
	}
}
