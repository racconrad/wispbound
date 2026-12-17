using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles;

// A small friendly bolt. ai0: the look (0 gold, 1 cyan, 2 pink, 3 violet bolt, 4 a loose page); ai1: how hard it turns toward enemies, 0 for none.
public class SeekerBolt : ModProjectile
{
	private static readonly Color[] Tints = [new(255, 215, 120), new(120, 240, 255), new(255, 150, 230), new(130, 80, 200), new(255, 240, 200)];
	private static readonly int[] Sprites = [ProjectileID.TopazBolt, ProjectileID.SapphireBolt, ProjectileID.RubyBolt, ProjectileID.AmethystBolt];
	private Color Tint => Tints[(int)Projectile.ai[0] % Tints.Length];
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetStaticDefaults() {
		ProjectileID.Sets.TrailCacheLength[Type] = 6;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.friendly = true;
		Projectile.penetrate = 2;
		Projectile.timeLeft = 150;
		Projectile.extraUpdates = 1;
		Projectile.ignoreWater = true;
	}

	// Counts as the class of whatever fired it; with no known source it stays generic.
	public override void OnSpawn(IEntitySource source) => SpawnerClass.Inherit(Projectile, source);

	public override void AI() {
		if (Projectile.ai[1] > 0f && Projectile.timeLeft < 130) {
			NPC target = null;
			foreach (NPC npc in Main.ActiveNPCs)
				if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < 420f && (target == null || npc.Distance(Projectile.Center) < target.Distance(Projectile.Center))) target = npc;
			if (target != null)
				Projectile.velocity = (Projectile.velocity * 15f + (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * Projectile.velocity.Length() * Projectile.ai[1]) / (15f + Projectile.ai[1] - 1f);
		}
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		PixelFx.Trail(Projectile, Tint);
		Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.4f);
	}

	public override void OnKill(int timeLeft) => PixelFx.Pop(Projectile.Center, Tint, 0.7f, 5);

	public override bool PreDraw(ref Color lightColor) {
		int look = (int)Projectile.ai[0];
		if (look < Sprites.Length) PixelFx.Bolt(Projectile, Sprites[look], Tint);
		else {
			// A page turns over as it flies.
			Vector2 at = Projectile.Center - Main.screenPosition;
			float phase = Projectile.timeLeft * 0.35f + Projectile.whoAmI;
			for (int i = Projectile.oldPos.Length - 1; i >= 1; i -= 2)
				if (Projectile.oldPos[i] != Vector2.Zero) PixelFx.Page(Main.spriteBatch, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, phase + i, Tint * 0.25f, Color.Transparent);
			PixelFx.Page(Main.spriteBatch, at, phase, Tint, new Color(90, 70, 50));
		}
		return false;
	}
}
