using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Vfx.Kit.World;

public sealed partial class WorldParticle
{
	internal override void Move() {
		if (Main.dedServ || Main.gameMenu || Time >= Lifetime) return;
		if (!SafePosition(Position) || !Finite(Velocity)) { Time = Lifetime; return; }
		if (resting) {
			if (material == ParticleMaterial.Ember && TouchLiquid(Position, out _, out int restingLiquid, out _)
				&& restingLiquid == LiquidID.Water) Extinguish();
			return;
		}

		// Small swept steps keep collision and partial-liquid tests bounded without skipping terrain.
		float speed = Velocity.Length();
		if (!float.IsFinite(speed)) { Time = Lifetime; return; }
		if (speed > 24f) Velocity *= 24f / speed;
		int steps = Math.Clamp((int)MathF.Ceiling(Velocity.Length() / 3f), 1, 8);
		for (int i = 0; i < steps; i++) {
			Vector2 step = Velocity / steps;
			if (!SafePosition(Position + step)) { Time = Lifetime; return; }
			Vector2 allowed = Collision.TileCollision(Position - Vector2.One, step, 2, 2);
			if (!Finite(allowed)) { Time = Lifetime; return; }
			Vector2 next = Position + allowed;
			if (TouchLiquid(next, out float surface, out int liquid, out bool submerged)) {
				if (material == ParticleMaterial.Ember && liquid == LiquidID.Water) {
					Position = next;
					Extinguish();
					return;
				}
				if (material == ParticleMaterial.Drop) {
					if (submerged) { Time = Lifetime; return; }
					Position = new Vector2(next.X, surface - 1f);
					Splash(new Vector2(0f, -1f));
					return;
				}
			}
			Position = next;
			bool hitX = Math.Abs(allowed.X - step.X) > 0.001f;
			bool hitY = Math.Abs(allowed.Y - step.Y) > 0.001f;
			if (hitX || hitY) {
				Impact(hitX, hitY, new Vector2(hitX ? allowed.X - step.X : 0f, hitY ? allowed.Y - step.Y : 0f));
				return;
			}
		}
	}

	private void Extinguish() {
		Time = Lifetime;
		new VaporParticle(Position, DrawColor).Emit();
	}

	private static bool SafePosition(Vector2 position) => Finite(position) && position.X >= 32f && position.Y >= 32f
		&& position.X < (Main.maxTilesX - 2) * 16f && position.Y < (Main.maxTilesY - 2) * 16f;

	private static bool TouchLiquid(Vector2 position, out float surface, out int liquid, out bool submerged) {
		int left = (int)((position.X - 1f) / 16f), right = (int)((position.X + 0.999f) / 16f);
		int top = (int)((position.Y - 1f) / 16f), bottom = (int)((position.Y + 0.999f) / 16f);
		surface = float.MaxValue;
		liquid = -1;
		submerged = false;
		for (int x = left; x <= right; x++) {
			for (int y = top; y <= bottom; y++) {
				Tile tile = Main.tile[x, y];
				if (tile == null || tile.LiquidAmount == 0) continue;
				float level = y * 16f + 16f * (255 - tile.LiquidAmount) / 255f;
				if (position.Y + 1f <= level || position.Y - 1f >= (y + 1) * 16f || level >= surface) continue;
				surface = level;
				liquid = tile.LiquidType;
				Tile above = Main.tile[x, y - 1];
				submerged = tile.LiquidAmount == 255 && above != null
					&& above.LiquidAmount > 0 && above.LiquidType == liquid;
			}
		}
		return liquid >= 0;
	}
}
