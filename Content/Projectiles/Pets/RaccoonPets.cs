using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Pets;

namespace Wispbound.Content.Projectiles.Pets;

// A walking pet on the game's black cat AI; only the frames and the drawing are its own.
public abstract class RaccoonPetBase : ModProjectile
{
	private const int Idle = 0, WalkFirst = 1, WalkFrames = 4;

	protected abstract int Buff { get; }

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 6;
		Main.projPet[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.CloneDefaults(ProjectileID.BlackCat);
		AIType = ProjectileID.BlackCat;
		Projectile.width = 30;
		Projectile.height = 26;
	}

	// The cat AI keeps a pet alive through its own player flag; this one lives on its buff instead.
	public override bool PreAI() {
		Main.player[Projectile.owner].blackCat = false;
		return true;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.dead && owner.HasBuff(Buff)) Projectile.timeLeft = 2;
		// About every five minutes it brings its owner a present, nearly always rubbish.
		if (Projectile.owner != Main.myPlayer || !Main.rand.NextBool(18000)) return;
		owner.QuickSpawnItem(Projectile.GetSource_FromThis(), Main.rand.Next(NPCs.Critters.Raccoon.Gifts));
		CombatText.NewText(Projectile.Hitbox, new Color(230, 220, 200), Language.GetTextValue(GiftLine));
	}

	protected virtual string GiftLine => "Mods.Wispbound.Raccoon.Gift";

	public override void PostAI() {
		bool grounded = Projectile.velocity.Y == 0f && Projectile.ai[0] == 0f;
		if (!grounded) Projectile.frame = WalkFirst + 1;
		else if (System.Math.Abs(Projectile.velocity.X) < 0.4f) Projectile.frame = Idle;
		else if (++Projectile.frameCounter >= 7) {
			Projectile.frameCounter = 0;
			Projectile.frame = Projectile.frame < WalkFirst || Projectile.frame >= WalkFirst + WalkFrames - 1 ? WalkFirst : Projectile.frame + 1;
		}
		// The art faces left; the game assumes projectiles face right.
		Projectile.spriteDirection = -Projectile.direction;
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D sheet = TextureAssets.Projectile[Type].Value;
		Rectangle frame = sheet.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
		SpriteEffects flip = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		Vector2 feet = Projectile.Bottom - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
		Main.EntitySpriteDraw(sheet, feet, frame, Tint(lightColor), 0f, new Vector2(frame.Width / 2f, frame.Height), 1f, flip);
		return false;
	}

	protected virtual Color Tint(Color light) => light;
}

public class RaccoonPet : RaccoonPetBase
{
	protected override int Buff => ModContent.BuffType<RaccoonPetBuff>();
}

// The shimmer's answer to a raccoon plush: the same raccoon, shining through every colour.
public class PrismaticRaccoonPet : RaccoonPetBase
{
	protected override int Buff => ModContent.BuffType<PrismaticRaccoonBuff>();
	protected override string GiftLine => "Mods.Wispbound.Easter.Underwhelmed";

	public override void PostAI() {
		base.PostAI();
		Color shine = Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.4f % 1f, 1f, 0.7f);
		Lighting.AddLight(Projectile.Center, shine.ToVector3() * 0.5f);
		if (!Main.dedServ && Main.rand.NextBool(10))
			Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(14f, 10f), DustID.ShimmerSpark, new Vector2(0f, -0.8f)).noGravity = true;
	}

	protected override Color Tint(Color light) =>
		Color.Lerp(Color.Lerp(light, Color.White, 0.5f), Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.4f % 1f, 1f, 0.75f), 0.3f);
}
