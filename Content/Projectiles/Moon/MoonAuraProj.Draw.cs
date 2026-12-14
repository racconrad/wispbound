using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Wispbound.Common.Moon;
using Wispbound.Common.Moon.Ui;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Moon;

public partial class MoonAuraProj
{
	public override bool PreDraw(ref Color lightColor) {
		SpriteBatch sb = Main.spriteBatch;
		Color tint = MoonTide.Tint(Kind);
		Vector2 at = Projectile.Center - Main.screenPosition;
		float fade = MathHelper.Clamp(Math.Min(Age / 6f, Projectile.timeLeft / 10f), 0f, 1f);
		float time = Main.GameUpdateCount;
		switch (Kind) {
			case Blessing.Fullness:
				Vector2 sky = at - new Vector2(0f, 260f);
				float drop = Math.Min(1f, Age / 8f);
				VfxArt.Beam(sb, sky, Vector2.Lerp(sky, at, drop), tint, 70f * fade, 0.8f);
				VfxArt.Beam(sb, sky, Vector2.Lerp(sky, at, drop), Color.White, 20f * fade, fade);
				MoonArt.Draw(sb, 0, sky + new Vector2(0f, drop * 40f), Color.White * fade);
				break;
			case Blessing.Harvest:
				Threads(sb, at, time, fade);
				break;
			case Blessing.Edge:
				for (int i = 0; i < 2; i++) {
					float turn = time * 0.14f + i * MathHelper.Pi;
					Crescent(sb, at, turn, 38f, tint, fade);
				}
				break;
			case Blessing.Reverie when Age < Short:
				VfxArt.SoftRing(sb, at, tint, 20f + Age * 12f, 8f, 1f - Age / (float)Short, 0f, Vector2.One);
				break;
			case Blessing.Eclipse:
				Texture2D moon = TextureAssets.Moon[Main.moonType].Value;
				var disc = new Rectangle(0, 0, moon.Width, moon.Width);
				sb.Draw(moon, at, disc, Color.Black * (0.75f * fade), 0f, disc.Size() / 2f, 1f, SpriteEffects.None, 0f);
				VfxArt.SoftRing(sb, at, new Color(170, 140, 255), 30f, 7f, fade, 0f, Vector2.One);
				VfxArt.SoftRing(sb, at, Color.White, 27f, 3f, fade * 0.8f, 0f, Vector2.One);
				break;
			case Blessing.Impulse:
				float heading = Main.player[Projectile.owner].velocity.ToRotation();
				for (int i = 1; i < Projectile.oldPos.Length; i += 2) {
					if (Projectile.oldPos[i] == Vector2.Zero) continue;
					Vector2 past = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
					Crescent(sb, past, heading, 22f, tint, fade * (1f - i / 12f));
				}
				break;
			case Blessing.Guard:
				for (int i = 0; i < 3; i++) {
					Vector2 orbit = (time * 0.08f + i * MathHelper.TwoPi / 3f).ToRotationVector2();
					Crescent(sb, at + orbit * new Vector2(40f, 30f), orbit.ToRotation(), 11f, tint, fade);
				}
				VfxArt.SoftRing(sb, at, tint, 40f, 3f, fade * 0.45f, 0f, new Vector2(1f, 0.8f));
				break;
			case Blessing.Echo:
				Vector2 left = new Vector2(Projectile.ai[1], Projectile.ai[2]) - Main.screenPosition;
				for (int i = 0; i < 7; i++) {
					float place = i / 7f;
					// The silhouettes vanish one by one, from where the wielder left toward where they are now.
					float shown = MathHelper.Clamp(place * Short - Age + 16f, 0f, 16f) / 16f;
					VfxArt.Flare(sb, Vector2.Lerp(left, at, place), tint, 0f, new Vector2(34f, 62f), shown);
				}
				break;
		}
		return false;
	}

	// Golden threads from the enemies around back to the wielder.
	private static void Threads(SpriteBatch sb, Vector2 home, float time, float fade) {
		int drawn = 0;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (!npc.CanBeChasedBy() || drawn >= 4 || npc.Center.Distance(home + Main.screenPosition) > 600f) continue;
			drawn++;
			Vector2 start = npc.Center - Main.screenPosition, side = (home - start).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
			Vector2 Point(float t) => Vector2.Lerp(start, home, t) + side * (MathF.Sin(t * 9f - time * 0.15f) * 10f * MathF.Sin(t * MathHelper.Pi));
			for (int i = 0; i < 16; i++) VfxArt.Line(sb, Point(i / 16f), Point((i + 1) / 16f), Color.Gold, 4f, 0.6f * fade);
			VfxArt.Flare(sb, Point(time * 0.03f % 1f), Color.White, 0f, new Vector2(18f), fade);
		}
	}

	// A crescent blade: an arc that is thick in the middle and sharp at both ends.
	private static void Crescent(SpriteBatch sb, Vector2 center, float angle, float radius, Color color, float strength) {
		const int Parts = 8;
		for (int i = 0; i < Parts; i++) {
			Vector2 Point(float part) => center + (angle + (part / Parts - 0.5f) * 2.4f).ToRotationVector2() * radius;
			float width = 2f + radius * 0.26f * MathF.Sin(MathHelper.Pi * (i + 0.5f) / Parts);
			VfxArt.Beam(sb, Point(i), Point(i + 1), color, width, strength);
		}
	}
}
