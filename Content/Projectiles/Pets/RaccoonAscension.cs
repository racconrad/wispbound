using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Pets;

namespace Wispbound.Content.Projectiles.Pets;

// A raccoon plush in the shimmer: four seconds of rising, spinning, shaking and a roar worthy of a final boss,
// then a small pop and a raccoon that is merely shiny. A projectile, so every player watches the whole thing.
public class RaccoonAscension : ModProjectile
{
	private const int Length = 240, Roar = 150, Flash = 200, Pop = 232;

	private int Age => Length - Projectile.timeLeft;
	private Color Rainbow => Main.hslToRgb(Age * 0.012f % 1f, 1f, 0.7f);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 26;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = Length;
		Projectile.penetrate = -1;
	}

	public override bool? CanDamage() => false;

	public override void AI() {
		Projectile.velocity = Age < Flash ? new Vector2(0f, -0.35f) : Vector2.Zero;
		Projectile.rotation += 0.02f + Age * 0.0025f;
		Lighting.AddLight(Projectile.Center, Rainbow.ToVector3() * (0.3f + Age / (float)Length));
		if (Main.dedServ) return;
		if (Age % System.Math.Max(2, 12 - Age / 20) == 0)
			new GlowParticle(Projectile.Center + Main.rand.NextVector2Circular(30f, 30f), new Vector2(0f, -1.5f), Rainbow, 0.9f, 26).Emit();
		if (Age % 30 == 0) SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.6f + Age / (float)Length, Volume = 0.6f }, Projectile.Center);
		if (Age is 60 or 120) {
			new RingParticle(Projectile.Center, Rainbow, 12f, 160f, 30).Emit();
			VfxShake.At(Projectile.Center, Age / 30f);
		}
		if (Age == Roar) SoundEngine.PlaySound(SoundID.Roar, Projectile.Center);
		if (Age == Flash) {
			ImpactVfx.Drama(Projectile.Center, Color.White, 1.6f);
			VfxShake.At(Projectile.Center, 10f, 0.4f, 2400f);
		}
		if (Age == Pop) SoundEngine.PlaySound(SoundID.Item16 with { Pitch = 0.4f }, Projectile.Center);
	}

	public override void OnKill(int timeLeft) {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		Item.NewItem(Projectile.GetSource_FromThis(), Projectile.Hitbox, ModContent.ItemType<PrismaticRaccoonItem>(), System.Math.Max(1, (int)Projectile.ai[0]));
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ProjectileID.ConfettiGun, 0, 0f, Main.myPlayer);
		BlueMoon.Announce("Mods.Wispbound.Easter.Underwhelmed", new Color(255, 170, 220));
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D plush = TextureAssets.Projectile[Type].Value;
		Vector2 at = Projectile.Center - Main.screenPosition;
		if (Age < Flash) VfxTextures.Bloom(Main.spriteBatch, at, Rainbow, 30f + Age * 0.4f, 0.25f + Age / (float)Length * 0.6f);
		Main.EntitySpriteDraw(plush, at, null, Color.Lerp(lightColor, Color.White, 0.6f), Projectile.rotation, plush.Size() / 2f, 1f, SpriteEffects.None);
		return false;
	}
}
