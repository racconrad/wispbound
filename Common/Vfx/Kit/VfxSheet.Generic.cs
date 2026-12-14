using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// General-purpose CC0 effects, white so any colour can be put on them.
// One-shot: call Play. For a looping projectile, call Draw with a frame that advances over time.
public sealed partial class VfxSheet
{
	public static readonly VfxSheet Energy = new("FxEnergy", 108, 108);
	public static readonly VfxSheet Sparks = new("FxSparks", 36, 36);
	public static readonly VfxSheet Plume = new("FxPlume", 40, 132);
	public static readonly VfxSheet Swirl = new("FxSwirl", 34, 32);
	public static readonly VfxSheet SpinRing = new("FxSpinRing", 88, 100);
	public static readonly VfxSheet Flame = new("FxFlame", 48, 80);
	public static readonly VfxSheet Pop = new("FxPop", 36, 36);
	public static readonly VfxSheet Slash = new("FxSlash", 36, 34);

	public void Play(Vector2 at, Color color, int lifetime = 20, float rotation = 0f) {
		if (Main.dedServ) return;
		new SheetParticle(this, 0, Frames, at, Vector2.Zero, rotation, lifetime, color).Emit();
	}
}
