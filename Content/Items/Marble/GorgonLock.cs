using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Marble.Innocent;

namespace Wispbound.Content.Items.Marble;

// Gorgon Lock: a whip made of one of her marble snake locks. Struck enemies turn half to stone: they slow down and
// minions hit them harder.
public class GorgonLock : ModItem
{
	public override void SetDefaults() {
		Item.DefaultToWhip(ModContent.ProjectileType<GorgonLockWhip>(), 62, 2f, 4.5f, 30);
		Item.width = 40;
		Item.height = 38;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 5);
	}

	public override bool MeleePrefix() => true;
}

public class GorgonLockWhip : ModProjectile
{
	public override string Texture => LastInnocent.Art + "InnocentSnake";

	public override void SetStaticDefaults() => ProjectileID.Sets.IsAWhip[Type] = true;

	public override void SetDefaults() {
		Projectile.DefaultToWhip();
		Projectile.WhipSettings.Segments = 18;
		Projectile.WhipSettings.RangeMultiplier = 1.1f;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		target.AddBuff(ModContent.BuffType<GorgonTag>(), 240);
		Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
	}

	// Drawn as a marble chain of 2x2 blocks with her snake's head at the tip, instead of a segment sheet.
	public override bool PreDraw(ref Color lightColor) {
		List<Vector2> points = new();
		Projectile.FillWhipControlPoints(Projectile, points);
		Color marble = new(226, 226, 232), gold = LastInnocent.GoldLight;
		for (int i = 0; i < points.Count - 1; i++) {
			PixelShapes.Line(Main.spriteBatch, points[i], points[i + 1], Color.Lerp(marble, Lighting.GetColor(points[i].ToTileCoordinates()), 0.3f));
			if (i % 4 == 0) PixelShapes.Disc(Main.spriteBatch, points[i], 2f, gold);
		}
		Texture2D snake = ModContent.Request<Texture2D>(Texture).Value;
		int h = snake.Height / 4;
		Vector2 tip = points[^1], dir = tip - points[^2];
		Vector2 at = tip - Main.screenPosition;
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		Main.spriteBatch.Draw(snake, at, new Rectangle(0, 0, snake.Width, h), Color.White, dir.ToRotation() + MathHelper.PiOver2,
			new Vector2(snake.Width * 0.5f, h * 0.5f), 1f, SpriteEffects.None, 0f);
		return false;
	}
}

public class GorgonTag : ModBuff
{
	public const int TagDamage = 7;
	public override string Texture => "Terraria/Images/Buff_" + BuffID.Stoned;
	public override void SetStaticDefaults() => BuffID.Sets.IsATagBuff[Type] = true;
}
