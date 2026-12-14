using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.NPCs.Geode
{
	public partial class PrismBat
	{
		private bool CeilingIntact() {
			Point tile = (NPC.Top - new Vector2(0f, 4f)).ToTileCoordinates();
			return WorldGen.InWorld(tile.X, tile.Y, 3) && WorldGen.SolidTile(tile.X, tile.Y);
		}

		private bool TryFindCeiling(Vector2 anchor, out Vector2 perch) {
			Point origin = anchor.ToTileCoordinates();
			for (int dx = 0; dx <= 16; dx += 2) {
				foreach (int side in new[] { 1, -1 }) {
					int tx = origin.X + side * dx;
					for (int dy = 4; dy <= 16; dy++) {
						int ty = origin.Y - dy;
						if (!WorldGen.InWorld(tx, ty + 2, 3))
							continue;
						if (WorldGen.SolidTile(tx, ty) && !WorldGen.SolidTile(tx, ty + 1) && !WorldGen.SolidTile(tx, ty + 2)) {
							perch = new Vector2(tx * 16f + 8f, (ty + 1) * 16f + NPC.height * 0.5f);
							if (Collision.CanHitLine(NPC.Center, 1, 1, perch, 1, 1))
								return true;
						}
					}
				}
			}
			perch = NPC.Center;
			return false;
		}

		public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (state != StateTelegraph)
				return;
			float warn = timer / (float)TelegraphTicks;
			Color beam = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.9f) % 1f, 0.85f, 0.72f);
			Color preview = new Color(beam.R, beam.G, beam.B, 0) * (0.25f + 0.55f * warn);

			Vector2 pos = NPC.Center;
			Vector2 dir = aimAngle.ToRotationVector2();
			for (int seg = 0; seg < 3; seg++) {
				Vector2 end = CastRay(pos, dir, 360f, out Vector2 nextDir);
				EnemyBeamDraw.Line(spriteBatch, pos, end, preview, 2f);
				if (nextDir == Vector2.Zero)
					break;
				pos = end;
				dir = nextDir;
			}
			VfxArt.Flare(spriteBatch, NPC.Center - screenPos, beam, aimAngle, new Vector2(20f + 12f * warn), 0.75f);
		}

		private static Vector2 CastRay(Vector2 start, Vector2 dir, float maxLen, out Vector2 reflected) {
			Vector2 step = dir * 8f;
			Vector2 cur = start;
			for (float d = 8f; d <= maxLen; d += 8f) {
				Vector2 next = cur + step;
				Point t = next.ToTileCoordinates();
				if (WorldGen.InWorld(t.X, t.Y, 2) && WorldGen.SolidTile(t.X, t.Y)) {
					Point prev = cur.ToTileCoordinates();
					reflected = prev.X != t.X ? new Vector2(-dir.X, dir.Y) : new Vector2(dir.X, -dir.Y);
					return cur;
				}
				cur = next;
			}
			reflected = Vector2.Zero;
			return cur;
		}
	}
}
