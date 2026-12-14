using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Vfx.Kit;

// A fracture in the floor, always at the art's own size: a heavier blow opens more of them, never a bigger one.
public class GroundCrack : ModSystem
{
	private const float Spacing = 200f;
	private static readonly Color Ink = new(5, 14, 26);

	private sealed class Crack { public Vector2 At; public Color Glow; public bool Bright; public int Left, Total; }
	private static readonly List<Crack> Active = new();

	// `near` is any point on or just above the floor; in open air nothing happens.
	// `sides` adds that many cracks to each side; bright ones keep seeping motes of light.
	public static void Open(Vector2 near, Color glow, bool bright = false, int sides = 0) {
		if (Main.dedServ)
			return;
		for (int i = -sides; i <= sides; i++)
			One(near + new Vector2(i * Spacing, 0f), glow, bright && i == 0);
	}

	private static void One(Vector2 near, Color glow, bool bright) {
		if (!Floor(near, out float floor))
			return;
		Vector2 at = new((int)near.X, floor + 6f);
		if (Active.Exists(c => Vector2.DistanceSquared(c.At, at) < 40f * 40f))
			return;
		int frame = Main.rand.Next(VfxSheet.Cracks.Frames);
		bool flip = Main.rand.NextBool();
		int life = bright ? 120 : 80;
		// The dark copy sits two pixels lower, so the fracture reads as depth in the stone.
		new SheetParticle(VfxSheet.Cracks, frame, 1, at + new Vector2(0f, 2f), Vector2.Zero, 0f, life, Ink, 1f, 0f, false, flip).Emit(400f);
		new SheetParticle(VfxSheet.Cracks, frame, 1, at, Vector2.Zero, 0f, life * 3 / 4, glow, 1f, 0f, false, flip, true).Emit(400f);
		if (bright) {
			new SheetParticle(VfxSheet.Cracks, frame, 1, at, Vector2.Zero, 0f, 26, Color.White, 1f, 0f, false, flip, true).Emit(400f);
			new RoundGlowParticle(at, Vector2.Zero, glow, 1.6f, 10).Emit();
		}
		if (Active.Count >= 16)
			Active.RemoveAt(0);
		Active.Add(new Crack { At = at, Glow = glow, Bright = bright, Left = life, Total = life });
	}

	private static bool Floor(Vector2 near, out float y) {
		int x = (int)(near.X / 16f), top = (int)((near.Y - 8f) / 16f);
		for (int j = top; j <= top + 3; j++) {
			if (!WorldGen.InWorld(x, j, 2))
				break;
			Tile tile = Main.tile[x, j];
			if (tile.HasUnactuatedTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType])) {
				y = j * 16f;
				return true;
			}
		}
		y = 0f;
		return false;
	}

	public override void OnWorldUnload() => Active.Clear();

	public override void PostUpdateDusts() {
		if (Main.dedServ || Main.gameMenu)
			return;
		for (int i = Active.Count - 1; i >= 0; i--) {
			Crack crack = Active[i];
			if (--crack.Left <= 0) {
				Active.RemoveAt(i);
				continue;
			}
			if (!crack.Bright)
				continue;
			float strength = crack.Left / (float)crack.Total;
			Lighting.AddLight(crack.At + new Vector2(0f, -6f), crack.Glow.ToVector3() * strength);
			if (Main.GameUpdateCount % 4 != 0)
				continue;
			Vector2 from = crack.At + new Vector2(Main.rand.NextFloat(-52f, 52f), Main.rand.NextFloat(-3f, 3f));
			new RoundGlowParticle(from, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.4f, 1.3f)),
				crack.Glow, Main.rand.NextFloat(0.5f, 0.9f) * (0.5f + strength), 50, 0.98f).Emit();
		}
	}
}
