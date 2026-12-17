using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Gems;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.Reworks;

namespace Wispbound.Content.Projectiles;

// The gem staff's bolt. ai0: the staff's sockets as GemPack holds them; ai1: 1 when the Hard Mode staff shot it.
public class GemBolt : ModProjectile, IMarkSource
{
	private int Packed => (int)Projectile.ai[0];
	private static readonly int[] Sprites = [ProjectileID.AmethystBolt, ProjectileID.TopazBolt, ProjectileID.SapphireBolt, ProjectileID.EmeraldBolt, ProjectileID.RubyBolt, ProjectileID.DiamondBolt, ProjectileID.AmberBolt];
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetStaticDefaults() {
		ProjectileID.Sets.TrailCacheLength[Type] = 6;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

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
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		PixelFx.Trail(Projectile, tint, Projectile.ai[1] > 0f ? 1.4f : 1f);
		Lighting.AddLight(Projectile.Center, tint.ToVector3() * 0.4f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		PixelFx.Pop(target.Center, GemTraits.ColorOf(GemPack.Dominant(Packed)), Projectile.ai[1] > 0f ? 1.5f : 1f);
		var source = Projectile.GetSource_FromThis();
		Player owner = Main.player[Projectile.owner];
		for (int gem = 0; gem < GemTraits.Count; gem++) {
			int level = GemPack.Count(Packed, gem);
			if (level > 0) GemTraits.Hit(owner, source, target, gem, level, Projectile.damage, Projectile.DamageType, Projectile.ai[1] > 0f);
		}
		// Four kinds of gem together, in the Hard Mode staff, make every fourth hit a prism burst.
		if (Projectile.ai[1] > 0f && GemPack.Distinct(Packed) >= 4 && owner.GetModPlayer<Common.Reworks.ReworkPlayer>().Every(1 << 22, 4))
			ReworkEffect.Spawn(owner, source, EffectKind.Nova, EffectTone.Peel, target.Center, Vector2.Zero, Projectile.damage * 2, Projectile.DamageType);
	}

	public override bool PreDraw(ref Color lightColor) {
		int gem = GemPack.Dominant(Packed);
		PixelFx.Bolt(Projectile, Sprites[gem < 0 ? 5 : gem], GemTraits.ColorOf(gem));
		return false;
	}
}
