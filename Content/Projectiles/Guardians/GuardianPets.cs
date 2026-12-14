using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Buffs.Guardians;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

// Light pets: a little fairy of its guardian's colour, the vanilla fairy recoloured, shedding motes.
public abstract class GuardianPet : ModProjectile
{
	protected abstract GuardianElement Element { get; }
	protected abstract int Buff { get; }

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 4;
		Main.projPet[Type] = true;
		ProjectileID.Sets.LightPet[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.penetrate = -1;
		Projectile.netImportant = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = 2;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.dead && owner.HasBuff(Buff)) Projectile.timeLeft = 2;
		Vector2 goal = owner.MountedCenter + new Vector2(-owner.direction * 42f, -46f + MathF.Sin(Main.GameUpdateCount * 0.05f) * 6f);
		if (Projectile.DistanceSQ(goal) > 1000f * 1000f) Projectile.Center = goal;
		Projectile.velocity = Vector2.Lerp(Projectile.velocity, (goal - Projectile.Center) * 0.09f, 0.12f);
		if (Math.Abs(Projectile.velocity.X) > 0.3f) Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
		Lighting.AddLight(Projectile.Center, Element.Mid.ToVector3() * 1.6f);
		if (++Projectile.frameCounter >= 6) {
			Projectile.frameCounter = 0;
			Projectile.frame = (Projectile.frame + 1) % 4;
		}
		if (!Main.dedServ && Main.rand.NextBool(5))
			new GlowParticle(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), new Vector2(0f, 0.6f) - Projectile.velocity * 0.2f,
				Main.rand.NextBool() ? Element.Mid : Element.Light, 0.35f, 30).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D texture = TextureAssets.Projectile[Type].Value;
		Rectangle frame = texture.Frame(1, 4, 0, Projectile.frame);
		// The wings trail behind it.
		SpriteEffects flip = Projectile.spriteDirection > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, Color.White, 0f, frame.Size() / 2f, 1f, flip);
		return false;
	}
}

public class GladePet : GuardianPet
{
	protected override GuardianElement Element => GuardianElement.Forest;
	protected override int Buff => ModContent.BuffType<GladePetBuff>();
}

public class TidePet : GuardianPet
{
	protected override GuardianElement Element => GuardianElement.Ocean;
	protected override int Buff => ModContent.BuffType<TidePetBuff>();
}

public class OasisPet : GuardianPet
{
	protected override GuardianElement Element => GuardianElement.Desert;
	protected override int Buff => ModContent.BuffType<OasisPetBuff>();
}
