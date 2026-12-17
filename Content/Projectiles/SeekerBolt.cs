using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles;

// A small friendly bolt of light. ai0: the colour (0 gold, 1 cyan, 2 pink); ai1: how hard it turns toward enemies, 0 for none.
public class SeekerBolt : ModProjectile
{
	private static readonly Color[] Tints = [new(255, 215, 120), new(120, 240, 255), new(255, 150, 230), new(130, 80, 200)];
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.friendly = true;
		Projectile.penetrate = 2;
		Projectile.timeLeft = 150;
		Projectile.extraUpdates = 1;
		Projectile.ignoreWater = true;
	}

	public override void AI() {
		if (Projectile.ai[1] > 0f && Projectile.timeLeft < 130) {
			NPC target = null;
			foreach (NPC npc in Main.ActiveNPCs)
				if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < 420f && (target == null || npc.Distance(Projectile.Center) < target.Distance(Projectile.Center))) target = npc;
			if (target != null)
				Projectile.velocity = (Projectile.velocity * 15f + (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * Projectile.velocity.Length() * Projectile.ai[1]) / (15f + Projectile.ai[1] - 1f);
		}
		Color tint = Tints[(int)Projectile.ai[0] % Tints.Length];
		WeaponFx.Trail(Projectile, tint);
		Lighting.AddLight(Projectile.Center, tint.ToVector3() * 0.4f);
	}

	public override void OnKill(int timeLeft) => WeaponFx.Pop(Projectile.Center, Tints[(int)Projectile.ai[0] % Tints.Length], 0.7f, 5);

	public override bool PreDraw(ref Color lightColor) {
		VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, Tints[(int)Projectile.ai[0] % Tints.Length], 14f, 0.9f);
		return false;
	}
}
