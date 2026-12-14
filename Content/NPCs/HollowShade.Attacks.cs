using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs
{
	public partial class HollowShade
	{
		private void RunTravel(Player player) {
			NPC.alpha = 255;
			NPC.velocity = Vector2.Zero;
			if (++timer >= 24 && Main.netMode != NetmodeID.MultiplayerClient) {
				if (TryFindEruptSurface(player, out Vector2 freshPos, out Vector2 freshDir)) {
					eruptPos = freshPos;
					eruptDir = freshDir;
				}
				NPC.Center = eruptPos;
				state = StateTelegraph;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		private void RunTelegraph() {
			NPC.Center = eruptPos;
			NPC.velocity = Vector2.Zero;
			NPC.alpha = (int)MathHelper.Lerp(225f, 110f, timer / 42f);
			if (!Main.dedServ) {
				if (timer % 12 == 0)
					SoundEngine.PlaySound(SoundID.Dig with { Pitch = -0.3f, Volume = 0.75f }, eruptPos);
				if (timer % 2 == 0) {
					Vector2 v = eruptDir * Main.rand.NextFloat(2.5f, 5.5f) + Main.rand.NextVector2Circular(1.4f, 1.4f);
					Dust.NewDustPerfect(eruptPos + Main.rand.NextVector2Circular(12f, 12f), DustID.Shadowflame, v, 0, default, 1.25f).noGravity = true;
				}
			}
			if (++timer >= 42 && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateErupt;
				timer = 0;
				NPC.alpha = 0;
				NPC.velocity = eruptDir * 10.5f;
				NPC.direction = eruptDir.X >= 0f ? 1 : -1;
				NPC.netUpdate = true;
			}
		}

		private void RunErupt() {
			if (timer == 0 && !Main.dedServ) {
				SoundEngine.PlaySound(SoundID.NPCDeath6 with { Pitch = 0.15f }, NPC.Center);
				VfxArt.DustBurst(NPC.Center, new Color(165, 90, 235), 14, 14f, 4.2f, 1.2f);
			}
			NPC.alpha = 0;
			if (++timer >= 26 && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateRecover;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		private static bool TryFindSolidNear(Vector2 origin, int radius, out Vector2 worldPos) {
			Point p = origin.ToTileCoordinates();
			for (int r = 1; r <= radius; r++) {
				for (int dx = -r; dx <= r; dx++) {
					int tx = p.X + dx;
					int ty = p.Y + r;
					if (WorldGen.InWorld(tx, ty, 3) && WorldGen.SolidTile(tx, ty)) {
						worldPos = new Vector2(tx * 16f + 8f, ty * 16f + 8f);
						return true;
					}
				}
			}
			worldPos = origin;
			return false;
		}

		private static bool TryFindEruptSurface(Player player, out Vector2 pos, out Vector2 dir) {
			Point p = player.Center.ToTileCoordinates();
			for (int dy = 1; dy <= 10; dy++) {
				int ty = p.Y + dy;
				if (WorldGen.InWorld(p.X, ty, 3) && WorldGen.SolidTile(p.X, ty) && !WorldGen.SolidTile(p.X, ty - 1)) {
					pos = new Vector2(p.X * 16f + 8f, ty * 16f);
					dir = (player.Center - pos).SafeNormalize(-Vector2.UnitY);
					return true;
				}
			}
			for (int dx = 2; dx <= 10; dx++) {
				foreach (int side in new[] { -1, 1 }) {
					int tx = p.X + side * dx;
					if (WorldGen.InWorld(tx, p.Y, 3) && WorldGen.SolidTile(tx, p.Y) && !WorldGen.SolidTile(tx - side, p.Y)) {
						pos = new Vector2(tx * 16f + 8f, p.Y * 16f + 8f);
						dir = (player.Center - pos).SafeNormalize(new Vector2(-side, 0f));
						return true;
					}
				}
			}
			pos = player.Center;
			dir = -Vector2.UnitY;
			return false;
		}
	}
}
