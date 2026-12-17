using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.SuperHot;

// While the world is made: a white room full of red creatures, held still until the cursor moves.
public class SuperHotLoading : ModSystem
{
	private static float time;
	private static long last;
	private static Point cursor;

	public override void Load() => On_UIWorldLoad.DrawSelf += Draw;

	private static void Draw(On_UIWorldLoad.orig_DrawSelf orig, UIWorldLoad screen, SpriteBatch batch) {
		if (WorldGen.generatingWorld && SuperHotRules.IsSeed(Main.ActiveWorldFileData.SeedText)) {
			Tick();
			Room(batch);
		}
		orig(screen, batch);
	}

	private static void Tick() {
		long now = Environment.TickCount64;
		// A gap means a new generation: nothing jumps ahead.
		float seconds = now - last > 250 ? 0f : (now - last) / 1000f;
		Point at = new(Main.mouseX, Main.mouseY);
		time += SuperHotRules.Advance(Vector2.Distance(at.ToVector2(), cursor.ToVector2()), seconds);
		(last, cursor) = (now, at);
	}

	private static void Room(SpriteBatch batch) {
		int width = Main.screenWidth, height = Main.screenHeight, floor = height * 4 / 5;
		Fill(batch, new Rectangle(0, 0, width, height), new Color(236, 236, 238));
		Fill(batch, new Rectangle(0, floor, width, height - floor), new Color(205, 205, 210));
		for (int i = 0; i < 4; i++) {
			// Two walk in from each side.
			float side = i % 2 == 0 ? 1f : -1f, across = (i * 0.23f + time * 0.04f) % 1f;
			float x = side > 0f ? across * width : width - across * width;
			Creature(batch, i < 2 ? NPCID.Zombie : NPCID.Skeleton, new Vector2(x, floor), side, 8f, true);
		}
		for (int i = 0; i < 3; i++) {
			float x = (i * 0.37f + time * 0.07f) % 1f * width;
			Vector2 at = new(x, height * (0.14f + 0.09f * i) + MathF.Sin(time * 2f + i * 2f) * 24f);
			Creature(batch, NPCID.DemonEye, at, 1f, 6f, false);
		}
		Main.instance.LoadProjectile(ProjectileID.WoodenArrowFriendly);
		Texture2D arrow = TextureAssets.Projectile[ProjectileID.WoodenArrowFriendly].Value;
		for (int i = 0; i < 6; i++) {
			float x = (1f - (i * 0.17f + time * 0.22f) % 1f) * width;
			batch.Draw(arrow, new Vector2(x, height * (0.2f + 0.1f * i)), null, new Color(30, 30, 30), -MathHelper.PiOver2,
				arrow.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}
	}

	private static void Creature(SpriteBatch batch, int type, Vector2 at, float side, float pace, bool standing) {
		Main.instance.LoadNPC(type);
		Texture2D texture = TextureAssets.Npc[type].Value;
		Rectangle frame = texture.Frame(1, Main.npcFrameCount[type], 0, (int)(time * pace) % Main.npcFrameCount[type]);
		Vector2 origin = new(frame.Width / 2f, standing ? frame.Height : frame.Height / 2f);
		// Their sheets face left.
		batch.Draw(texture, at, frame, new Color(235, 30, 25), 0f, origin, 1f,
			side > 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
	}

	private static void Fill(SpriteBatch batch, Rectangle area, Color color) =>
		batch.Draw(TextureAssets.MagicPixel.Value, area, new Rectangle(0, 0, 1, 1), color);
}
