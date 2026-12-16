using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Luminance.Core.Graphics;

namespace Wispbound.Common.Vfx.Kit;

// Emit bypasses Luminance's atlas-dependent Spawn because these particles draw existing textures.
public abstract class WispParticle : Particle
{
	private const int MaxSpawnsPerTick = 64;
	private static ulong budgetTick = ulong.MaxValue;
	private static int budgetLeft;

	public override string AtlasTextureName => string.Empty;
	internal bool Emitted;

	internal virtual void Move() => Position += Velocity;

	// Whether any of it can be on screen; shapes that reach far from their position say so here.
	internal virtual bool Seen(float margin) => VfxArt.Visible(Position, margin);

	public bool Emit(float visibleMargin = 220f) {
		if (Main.dedServ || Main.gameMenu || Emitted || Lifetime <= 0 || !Seen(visibleMargin))
			return false;
		if (budgetTick != Main.GameUpdateCount) {
			budgetTick = Main.GameUpdateCount;
			budgetLeft = MaxSpawnsPerTick;
		}
		if (budgetLeft <= 0)
			return false;
		budgetLeft--;
		Lifetime = System.Math.Min(Lifetime, 120);
		return WispParticleHost.Add(this);
	}

	protected static void DrawSprite(SpriteBatch batch, Texture2D tex, Vector2 worldPos, Color color, float rot, Vector2 scale) {
		if (tex == null || color == Color.Transparent || !VfxArt.Visible(worldPos, 300f)) return;
		batch.Draw(tex, worldPos - Main.screenPosition, null, color, rot, tex.Size() * 0.5f, scale, SpriteEffects.None, 0f);
	}
}
