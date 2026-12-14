using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon.Ui;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// The blessing rite, only a show: the weapon rises from her cup, the moon pours light on it and it drifts down to its owner.
// ai[0] priestess, ai[1] weapon, ai[2] moon phase.
public class MoonRiteProj : ModProjectile
{
	public const int Duration = 180, RaiseTicks = 30;
	public const int RiseEnd = 60, LightEnd = 130;
	private static readonly Color Silver = new(200, 218, 255);

	public override string Texture => "Terraria/Images/Item_" + ItemID.FallenStar;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Duration;
	}

	public override bool? CanDamage() => false;

	public override bool ShouldUpdatePosition() => false;

	private int Age => Duration - Projectile.timeLeft;

	public override void AI() {
		NPC priestess = Main.npc[(int)Projectile.ai[0]];
		if (!priestess.active) {
			Projectile.Kill();
			return;
		}
		Vector2 cup = priestess.Top + new Vector2(0f, -8f), high = priestess.Top + new Vector2(0f, -80f);
		int age = Age;
		if (age < RiseEnd) Projectile.Center = Vector2.Lerp(cup, high, MathHelper.SmoothStep(0f, 1f, age / (float)RiseEnd));
		else if (age < LightEnd) Projectile.Center = high + new Vector2(0f, (float)System.Math.Sin(age * 0.12f) * 3f);
		else Projectile.Center = Vector2.Lerp(high, Main.player[Projectile.owner].Center,
			MathHelper.SmoothStep(0f, 1f, (age - LightEnd) / (float)(Duration - LightEnd)));
		if (Main.dedServ) return;

		if (age == 1) SoundEngine.PlaySound(SoundID.Item29, priestess.Center);
		if (age == RiseEnd) SoundEngine.PlaySound(SoundID.Item4, high);
		if (age == LightEnd) SoundEngine.PlaySound(SoundID.Item25 with { Pitch = -0.2f }, high);
		Lighting.AddLight(Projectile.Center, 0.6f, 0.7f, 1f);
		if (age >= RiseEnd && age < LightEnd) {
			Vector2 from = high + new Vector2(Main.rand.NextFloat(-18f, 18f), -50f);
			new SparkParticle(from, new Vector2(0f, 3.5f), Silver, 1f, 16, 0.98f).Emit();
		}
		if (age >= LightEnd)
			new SparkParticle(Projectile.Center + Main.rand.NextVector2Circular(14f, 14f), new Vector2(0f, 0.6f),
				Color.Lerp(Silver, new Color(230, 170, 255), Main.rand.NextFloat()), 0.9f, 30, 0.95f).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		NPC priestess = Main.npc[(int)Projectile.ai[0]];
		int age = Age, type = (int)Projectile.ai[1];

		float moonAlpha = MathHelper.Clamp((age - 20) / 40f, 0f, 1f) * MathHelper.Clamp((Duration - age) / 40f, 0f, 1f);
		MoonArt.Draw(Main.spriteBatch, (int)Projectile.ai[2], priestess.Top + new Vector2(0f, -140f) - Main.screenPosition, Color.White * moonAlpha);

		Main.instance.LoadItem(type);
		Texture2D item = TextureAssets.Item[type].Value;
		Rectangle frame = Main.itemAnimations[type]?.GetFrame(item) ?? item.Frame();
		Color tint = Color.Lerp(Color.White, Silver, 0.5f + 0.5f * (float)System.Math.Sin(age * 0.2f));
		Main.EntitySpriteDraw(item, Projectile.Center - Main.screenPosition, frame, tint, 0f, frame.Size() / 2f, 1f, SpriteEffects.None);
		return false;
	}
}
