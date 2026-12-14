using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

public sealed record GuardianElement(string Name, Color Mid, Color Light, MoteShape Shape)
{
	public static readonly GuardianElement Forest = new("Forest", new(116, 216, 72), new(228, 255, 180), MoteShape.Leaf);
	public static readonly GuardianElement Ocean = new("Ocean", new(84, 196, 236), new(232, 252, 255), MoteShape.Bubble);
	public static readonly GuardianElement Desert = new("Desert", new(255, 148, 36), new(255, 240, 160), MoteShape.Ember);
	public static readonly GuardianElement Holy = new("Threshold", new(255, 214, 110), new(255, 252, 230), MoteShape.Ember);
	public static readonly GuardianElement Storm = new("Storm", new(255, 230, 80), new(190, 240, 255), MoteShape.Ember);
	public static readonly GuardianElement Wisp = new("Wisp", new(90, 235, 130), new(220, 255, 225), MoteShape.Ember);
	public static readonly GuardianElement Crystal = new("Crystal", new(165, 95, 235), new(215, 230, 255), MoteShape.Bubble);

	public Asset<Texture2D> Fairy => ModContent.Request<Texture2D>($"Wispbound/Content/NPCs/Guardians/{Name}Guardian");

	public VfxSheet Fx => Name switch {
		"Forest" => VfxSheet.GuardianForest,
		"Ocean" => VfxSheet.GuardianOcean,
		"Desert" => VfxSheet.GuardianDesert,
		"Storm" => VfxSheet.GuardianStorm,
		"Wisp" => VfxSheet.GuardianWisp,
		"Crystal" => VfxSheet.GuardianCrystal,
		_ => VfxSheet.GuardianHoly
	};

	public VfxSheet Pieces => Name switch {
		"Forest" => VfxSheet.GuardianForestPieces,
		"Ocean" => VfxSheet.GuardianOceanPieces,
		"Desert" => VfxSheet.GuardianDesertPieces,
		"Storm" => VfxSheet.GuardianStormPieces,
		"Wisp" => VfxSheet.GuardianWispPieces,
		"Crystal" => VfxSheet.GuardianCrystalPieces,
		_ => VfxSheet.GuardianHolyPieces
	};
}

// The glow, the ball of motes and the fairy inside it, shared by the guardians, their pets and the minions.
internal static class GuardianOrb
{
	public static void Glow(SpriteBatch batch, Vector2 center, GuardianElement element, float radius, float pulse) {
		VfxTextures.Bloom(batch, center, element.Mid, radius * 1.5f * pulse, 0.42f);
		VfxTextures.Bloom(batch, center, element.Light, radius * 0.6f * pulse, 0.45f);
	}

	// Motes on a spinning sphere: far ones are drawn faint behind the fairy, near ones bright in front.
	public static void Motes(SpriteBatch batch, Vector2 center, GuardianElement element, float radius, float time,
		bool front, int count, float size = 1f) {
		for (int i = 0; i < count; i++) {
			float latitude = i * 0.618f % 1f * 2.5f - 1.25f;
			float longitude = i * 2.39996f + time * (1f + i % 3 * 0.18f);
			if (MathF.Cos(latitude) * MathF.Sin(longitude) > 0f != front) continue;
			float reach = radius * (0.85f + 0.15f * MathF.Sin(time * 3f + i));
			float x = reach * MathF.Cos(latitude) * MathF.Cos(longitude);
			Vector2 offset = new(x, reach * MathF.Sin(latitude) + x * 0.2f);
			if (front && offset.LengthSquared() < radius * radius * 0.1f) continue;
			float strength = front ? 0.95f : 0.4f;
			Color color = i % 3 == 0 ? element.Light : element.Mid;
			Vector2 at = center + offset;
			VfxTextures.Bloom(batch, at, color, (4f + i % 3) * size, strength * 0.55f);
			if (element.Shape == MoteShape.Bubble) VfxArt.Ring(batch, at, color, 0f, (3f + i % 3) * size, strength);
			else VfxTextures.Bloom(batch, at, Color.White, 1.8f * size, strength * 0.7f);
		}
	}

	// The sheet has four serene frames and four furious ones. Always drawn at its real size.
	// flash is light added on top of the sprite (alpha zero keeps the batch).
	public static void Fairy(SpriteBatch batch, Texture2D texture, Vector2 center, int frame, int direction,
		float rotation, int frames = 8, float opacity = 1f, Color flash = default) {
		Rectangle source = texture.Frame(1, frames, 0, frame);
		SpriteEffects effects = direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		batch.Draw(texture, center, source, Color.White * opacity, rotation, source.Size() * 0.5f, 1f, effects, 0f);
		if (flash.R + flash.G + flash.B > 0)
			batch.Draw(texture, center, source, flash with { A = 0 } * opacity, rotation, source.Size() * 0.5f, 1f, effects, 0f);
	}
}
