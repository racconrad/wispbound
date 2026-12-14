using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// The guardians' painted effects: five rows of six frames laid out in one strip.
public enum FxRow { Charge, Projectile, Cast, Impact, Ground }

public sealed partial class VfxSheet
{
	public static readonly VfxSheet GuardianForest = new("FxGuardianForest", 106, 102);
	public static readonly VfxSheet GuardianOcean = new("FxGuardianOcean", 80, 76);
	public static readonly VfxSheet GuardianDesert = new("FxGuardianDesert", 86, 82);
	public static readonly VfxSheet GuardianHoly = new("FxGuardianHoly", 86, 82);
	public static readonly VfxSheet GuardianStorm = new("FxGuardianStorm", 84, 80);
	public static readonly VfxSheet GuardianWisp = new("FxGuardianWisp", 106, 102);
	public static readonly VfxSheet GuardianCrystal = new("FxGuardianCrystal", 84, 80);
	// Loose bits cut out of those effects (leaves, water, sand, feathers): eight single frames.
	public static readonly VfxSheet GuardianForestPieces = new("FxGuardianForestPieces", 32, 32);
	public static readonly VfxSheet GuardianOceanPieces = new("FxGuardianOceanPieces", 32, 32);
	public static readonly VfxSheet GuardianDesertPieces = new("FxGuardianDesertPieces", 32, 32);
	public static readonly VfxSheet GuardianHolyPieces = new("FxGuardianHolyPieces", 32, 32);
	public static readonly VfxSheet GuardianStormPieces = new("FxGuardianStormPieces", 32, 32);
	public static readonly VfxSheet GuardianWispPieces = new("FxGuardianWispPieces", 32, 32);
	public static readonly VfxSheet GuardianCrystalPieces = new("FxGuardianCrystalPieces", 32, 32);

	// The looping projectile, aimed along angle. Its head is painted off-centre,
	// so the frame is pulled back to put the head on the hitbox.
	public void DrawFlight(SpriteBatch batch, int tick, Vector2 worldPos, float angle) =>
		Draw(batch, (int)FxRow.Projectile * 6 + tick % 6, worldPos - angle.ToRotationVector2() * CellWidth * 0.14f, Color.White, angle);

	// Painted in full colour, so it is drawn untinted and never scaled. Casts face right: rotation aims them.
	public void PlayRow(FxRow row, Vector2 at, int lifetime, float rotation = 0f) {
		if (Main.dedServ) return;
		// A cast is painted leaving the left edge of its cell, so that edge is put on the origin.
		if (row == FxRow.Cast) at += rotation.ToRotationVector2() * CellWidth * 0.5f;
		new SheetParticle(this, (int)row * 6, 6, at, Vector2.Zero, rotation, lifetime, Color.White, ground: row == FxRow.Ground).Emit();
	}
}
