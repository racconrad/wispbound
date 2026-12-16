using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;

namespace Wispbound.Common.Vfx.Bosses;

// The game's art that is not an NPC, projectile or item.
internal sealed partial class IntroStage
{
	private static Texture2D Vanilla(string name) => Main.Assets.Request<Texture2D>("Images/" + name, AssetRequestMode.ImmediateLoad).Value;

	public void Art(string name, Vector2 at, float rotation = 0f, float alpha = 1f, Rectangle? source = null, Color? tint = null) {
		Texture2D texture = Vanilla(name);
		Rectangle area = source ?? texture.Bounds;
		batch.Draw(texture, at, area, (tint ?? Color.White) * (alpha * Fade), rotation, area.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
	}

	// One whole block cut from a tile's sheet, so rows of them make a seamless wall.
	public void Block(int tile, Vector2 at, float alpha) => Art("Tiles_" + tile, at, 0f, alpha, new Rectangle(18, 18, 16, 16));

	// Links of one of the game's chains or arms, laid end to end.
	public void Chain(string name, Vector2 from, Vector2 to, float alpha = 1f) {
		float step = Math.Max(4, Vanilla(name).Height), length = Vector2.Distance(from, to);
		Vector2 along = (to - from).SafeNormalize(Vector2.UnitY);
		for (float d = step * 0.5f; d < length; d += step)
			Art(name, from + along * d, along.ToRotation() + MathHelper.PiOver2, alpha);
	}

	// Blocks of the Wall itself, laid along one edge of the screen.
	public void Flesh(Vector2 middle, float rotation, Vector2 along, float length) {
		Texture2D texture = Vanilla("WallOfFlesh");
		// without the sheet's clear margin, so the blocks touch
		Rectangle frame = new(40, 0, texture.Width - 40, texture.Height / 3);
		for (float d = -length - frame.Height; d < length + frame.Height; d += frame.Height)
			batch.Draw(texture, middle + along * d, frame, Color.White * Fade, rotation, frame.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
	}

	// A soft band of light, only ever as an accent behind real art.
	public void Beam(Vector2 from, Vector2 to, float width, Color tint, float alpha = 1f) =>
		VfxArt.Line(batch, from, to, tint, width, alpha * Fade);
}
