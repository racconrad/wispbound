using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Abyss;

// Client-only effects of the granite armour; every method is a no-op on a dedicated server.
// Stone dust, splinters, cracks and guide lines carry the drama; light is kept for the crystals.
internal static partial class SovereignFx
{
	public static readonly Color Cyan = BossColors.Sovereign;
	public static readonly Color Pale = new(200, 245, 255);
	private static readonly Color Soot = new(78, 126, 150);
	private static readonly Color Granite = new(112, 106, 104);

	// The colour of the floor under a point, from the map, so dust and chips match the ground they come from.
	public static Color Ground(Vector2 at) {
		int x = (int)(at.X / 16f), y = (int)(at.Y / 16f);
		for (int j = y; j < y + 4 && WorldGen.InWorld(x, j, 2); j++) {
			Tile tile = Main.tile[x, j];
			if (tile.HasUnactuatedTile && Main.tileSolid[tile.TileType]) {
				Terraria.Map.MapTile mapTile = Terraria.Map.MapHelper.CreateMapTile(x, j, 255);
				Color c = Terraria.Map.MapHelper.GetMapTileXnaColor(ref mapTile);
				return Color.Lerp(c, Color.White, 0.2f);
			}
		}
		return Granite;
	}

	// Real tile dust (the same a pickaxe throws) from the floor tiles around a point.
	public static void Terrain(Vector2 at, int count) {
		if (Main.dedServ)
			return;
		for (int k = 0; k < count; k++) {
			int x = (int)((at.X + Main.rand.NextFloat(-40f, 40f)) / 16f), y = (int)(at.Y / 16f);
			for (int j = y; j < y + 4 && WorldGen.InWorld(x, j, 2); j++) {
				Tile tile = Main.tile[x, j];
				if (!tile.HasUnactuatedTile || !Main.tileSolid[tile.TileType])
					continue;
				WorldGen.KillTile_MakeTileDust(x, j, tile);
				break;
			}
		}
	}

	public static void Impact(Vector2 floorPos, float power) {
		if (Main.dedServ)
			return;
		VfxShake.HeavySlam(floorPos);
		BossAudio.Play(BossAudio.SovereignSlam, floorPos);
		new RingParticle(floorPos, Cyan, 20f, 150f * power, 24, 0f, new Vector2(1f, 0.5f)).Emit();
		Color ground = Ground(floorPos);
		new SheetParticle(VfxSheet.Dust, 0, VfxSheet.Dust.Frames, floorPos + new Vector2(0f, 2f), Vector2.Zero, 0f, 30, ground * 0.2f, 1f, 0f, true).Emit();
		for (int i = 0; i < 3; i++) {
			Vector2 dir = new Vector2(Main.rand.NextFloat(-1f, 1f), -Main.rand.NextFloat(0.4f, 1f)).SafeNormalize(Vector2.UnitY);
			new SheetParticle(VfxSheet.Debris, Main.rand.Next(VfxSheet.Debris.Frames), 1, floorPos, dir * Main.rand.NextFloat(4f, 8f) * power,
				Main.rand.NextFloat(6.28f), 28, ground * 0.5f, 0.96f, 0.28f).Emit();
		}
		for (int i = 0; i < 3; i++)
			new ShardParticle(floorPos, new Vector2(Main.rand.NextFloat(-3f, 3f), -Main.rand.NextFloat(3f, 7f)) * power, i == 0 ? Pale : Cyan, 1f, 30, 0.94f, 0.12f).Emit();
		Terrain(floorPos, 3);
		Cracks(floorPos, power);
		if (power >= 0.5f)
			Heavy(floorPos, power);
	}

	// A fracture splits the floor under a strike: light blows rarely leave one, heavy ones open three and keep them lit.
	public static void Cracks(Vector2 floorPos, float power) {
		if (power < 0.8f && !Main.rand.NextBool(3))
			return;
		GroundCrack.Open(floorPos, Cyan, power >= 1f, power >= 1f ? 1 : 0);
	}

	// A flare opens and bursts at the key moment of a move; it never lingers as a halo.
	public static void Cue(Vector2 at, float radius = 70f) {
		if (Main.dedServ)
			return;
		new SheetParticle(VfxSheet.Flare, 0, VfxSheet.Flare.Frames, at, Vector2.Zero, 0f, 18, Cyan, 1f, 0f, false, false, true).Emit();
		new SheetParticle(VfxSheet.Flare, 0, VfxSheet.Flare.Frames, at, Vector2.Zero, 0f, 14, Pale, 1f, 0f, false, false, true).Emit();
		new RingParticle(at, Gold, radius * 0.2f, radius * 1.4f, 14).Emit();
		new SpriteParticle(at, Vector2.Zero, VanillaVfx.Star, Pale, radius / 160f, radius / 40f, 14, 0f, 0.06f).Emit();
	}

	// The sword's magic: a crescent cut that opens in the air and fades.
	public static void Slash(Vector2 arcCenter, float facing, float radius, float spread, int life = 14, float width = 10f) {
		if (!Main.dedServ)
		{
			new SovereignSlashParticle(arcCenter, facing, radius, spread, width, Cyan, System.Math.Max(6, life * 7 / 10)).Emit(radius + 140f);
			SlashEdge(arcCenter, facing, radius, spread, life, width);
		}
	}

	// Floor telegraph: stone dust and loose chips lift off the ground where the blow will land.
	public static void Marker(Vector2 floorPos, float progress) {
		if (Main.dedServ)
			return;
		Converge(floorPos, progress);
		if (Main.GameUpdateCount % 8 == 0)
			Terrain(floorPos, 1);
		if (Main.GameUpdateCount % 16 == 0)
			new SmokeParticle(floorPos + new Vector2(Main.rand.NextFloat(-40f, 40f), -4f), new Vector2(0f, -0.5f), Ground(floorPos) * 0.18f, 0.4f, 0.9f, 28, 0.96f, -0.01f).Emit();
	}

	// Stone ground to powder under a dragging claw.
	public static void Scrape(Vector2 floorPos, int side) {
		if (Main.dedServ)
			return;
		new SparkParticle(floorPos, new Vector2(-side * Main.rand.NextFloat(3f, 7f), -Main.rand.NextFloat(1f, 4f)), Pale * 0.6f, 0.5f, 12, 0.9f, 0.1f).Emit();
		if (Main.GameUpdateCount % 4 == 0)
			Terrain(floorPos, 1);
		if (Main.GameUpdateCount % 8 == 0)
			new SmokeParticle(floorPos, new Vector2(-side * 1.2f, -0.3f), Ground(floorPos) * 0.18f, 0.4f, 1f, 28, 0.95f, -0.01f).Emit();
	}

	// A fast piece drags a faint puff of smoke.
	public static void Streak(Vector2 at, Vector2 velocity) {
		if (Main.dedServ)
			return;
		if (Main.GameUpdateCount % 4 == 0)
			new SmokeParticle(at, -velocity * 0.03f, Granite * 0.4f, 0.6f, 1.4f, 26, 0.95f, -0.01f).Emit();
		Wake(at, velocity);
	}

	// A thread of pale mist: the faint aura each piece gives off.
	public static void Wisp(Vector2 at) {
		if (!Main.dedServ)
			new SmokeParticle(at, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.3f, 0.9f)), Soot,
				0.35f, 1.1f, 46, 0.97f, -0.015f).Emit();
	}

	// A four-pointed flare that turns and shrinks as something is born. Drawn into the pixel layer.
	public static void Star(Microsoft.Xna.Framework.Graphics.SpriteBatch batch, Vector2 screenPos, float rotation, float size, Color color) {
		if (size < 3f)
			return;
		var pixel = Terraria.GameContent.TextureAssets.MagicPixel.Value;
		var one = new Rectangle(0, 0, 1, 1);
		for (int i = 0; i < 2; i++)
			batch.Draw(pixel, screenPos, one, new Color(color.R, color.G, color.B, 0) * 0.9f, rotation + i * MathHelper.PiOver2,
				new Vector2(0.5f), new Vector2(size, MathHelper.Max(2f, size * 0.12f)), Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0f);
	}

	// Small crystal chips drawn in toward a point: something gathering.
	public static void Gather(Vector2 center, float radius, Color color) {
		if (Main.dedServ)
			return;
		Vector2 from = center + Main.rand.NextVector2CircularEdge(1f, 1f) * radius;
		new ShardParticle(from, (center - from) * 0.16f, color, 0.5f, 9, 0.88f, 0f).Emit();
	}
}
