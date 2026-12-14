using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Marble.Innocent;

// Client effects borrowed from the Last Champion's language: a hit flash and a shove, echoes of her silhouette at key
// moments, a contact shadow on the floor, pale marble mist off her pieces, and a flare where a spell is cast.
public partial class LastInnocent
{
	private float flash, tilt, echo, facing = 1f;
	private static readonly Color Pale = new(255, 246, 220);

	// Her silhouette flies out of her in gold and fades: on every release and on a phase change.
	private void Echo(float strength = 1f) {
		if (!Main.dedServ) echo = System.Math.Max(echo, strength);
	}

	private static void Cue(Vector2 at, float radius = 60f) {
		if (Main.dedServ) return;
		new SheetParticle(VfxSheet.Flare, 0, VfxSheet.Flare.Frames, at, Vector2.Zero, 0f, 18, GoldLight, 1f, 0f, false, false, true).Emit();
		new SheetParticle(VfxSheet.Flare, 0, VfxSheet.Flare.Frames, at, Vector2.Zero, 0f, 14, Pale, 1f, 0f, false, false, true).Emit();
		new RingParticle(at, GoldLight, radius * 0.2f, radius * 1.4f, 14).Emit();
	}

	// Marble chips drawn in toward a point while a spell gathers.
	private static void Gather(Vector2 center, float radius) {
		if (Main.dedServ || !Main.rand.NextBool(2)) return;
		Vector2 from = center + Main.rand.NextVector2CircularEdge(1f, 1f) * radius;
		new ShardParticle(from, (center - from) * 0.14f, Main.rand.NextBool(3) ? GoldLight : Pale, 0.5f, 10, 0.88f, 0f).Emit();
	}

	private void TickFx() {
		flash *= 0.82f;
		// The spear and veil slide across her when she turns instead of jumping sides.
		facing = MathHelper.Lerp(facing, NPC.spriteDirection, 0.08f);
		tilt *= 0.9f;
		echo = System.Math.Max(0f, echo - 0.035f);
		if (Main.dedServ || !Main.rand.NextBool(5)) return;
		Vector2 at = NPC.Center + Main.rand.NextVector2Circular(50f, 90f);
		new SmokeParticle(at, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.3f, 0.8f)), new Color(205, 195, 170) * 0.5f, 0.35f, 1f, 46, 0.97f, -0.015f).Emit();
	}

	private void OnStruck(NPC.HitInfo hit) {
		flash = 1f;
		NPC.velocity.X += hit.HitDirection * 1.2f;
		tilt += hit.HitDirection * 0.05f;
	}

	// Distance to the floor under her, for the contact shadow; nothing when she is high above it.
	private float FloorBelow(out Vector2 floor) {
		int x = (int)(NPC.Center.X / 16f), y = (int)(NPC.Center.Y / 16f);
		for (int j = y; j < y + 24 && WorldGen.InWorld(x, j, 2); j++) {
			Tile tile = Main.tile[x, j];
			if (tile.HasUnactuatedTile && Main.tileSolid[tile.TileType]) {
				floor = new Vector2(NPC.Center.X, j * 16f);
				return floor.Y - NPC.Center.Y;
			}
		}
		floor = Vector2.Zero;
		return -1f;
	}
}
