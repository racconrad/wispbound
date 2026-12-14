using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Content.NPCs.Abyss;
using Wispbound.Content.NPCs.Boss;
using Wispbound.Content.NPCs.Events;
using Wispbound.Content.NPCs.Sky;

namespace Wispbound.Common.Vfx;

// Zero-allocation sprite afterimage ring buffer and boss-specific vanilla-texture glow layers.
internal struct BossAfterimage
{
	private const int Length = 6;

	private struct Ghost
	{
		public Vector2 Center;
		public Rectangle Frame;
		public float Rotation;
		public int Dir;
	}

	[InlineArray(Length)]
	private struct Buffer { private Ghost first; }

	private Buffer slots;
	private int count;
	private int next;

	public void Reset() => count = next = 0;

	public void Record(NPC npc) {
		if (count > 0 && Vector2.DistanceSquared(npc.Center, slots[(next + Length - 1) % Length].Center) > 160f * 160f)
			Reset();
		slots[next] = new Ghost { Center = npc.Center, Frame = npc.frame, Rotation = npc.rotation, Dir = npc.spriteDirection };
		next = (next + 1) % Length;
		if (count < Length) count++;
	}

	public void Draw(SpriteBatch batch, NPC npc, Vector2 screenPos, Color color, bool phase2) {
		if (count < 2 || npc.Opacity < 0.1f) return;
		Texture2D tex = TextureAssets.Npc[npc.type].Value;
		float strength = (phase2 ? 0.48f : 0.34f) * npc.Opacity;

		for (int i = count; i >= 1; i--) {
			Ghost g = slots[(next + Length - i) % Length];
			if (Vector2.DistanceSquared(g.Center, npc.Center) < 9f) continue;
			float fade = (1f - i / (float)(Length + 1)) * strength;
			SpriteEffects fx = g.Dir == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Color ghostColor = new Color(color.R, color.G, color.B, 0) * fade;
			batch.Draw(tex, g.Center - screenPos, g.Frame, ghostColor, g.Rotation, g.Frame.Size() * 0.5f, npc.scale, fx, 0f);
		}
	}

	public static void DrawBossGlow(SpriteBatch batch, NPC npc, Vector2 screenPos, Color color, float radius, bool phase2) {
		Vector2 pos = npc.Center - screenPos;
		float t = Main.GlobalTimeWrappedHourly;
		float op = npc.Opacity * (phase2 ? 1f : 0.78f);
		float pulse = 0.92f + 0.12f * MathF.Sin(t * 4.5f);

		switch (npc.ModNPC) {
			case ElderWisp:
				VfxTextures.Bloom(batch, pos, color, radius * 1.45f * pulse, op * 0.25f);
				break;

			case HollowSovereign:
				VfxArt.DarkRing(batch, pos, -t * 1.4f, radius * 1.1f * pulse, op * 0.72f);
				VfxTextures.Vortex(batch, pos, color, t * 1.8f, radius * 1.35f * pulse, op * 0.55f);
				if (phase2)
					VfxTextures.HallowShimmerRing(batch, pos, color, -t * 2.2f, radius * 1.25f, op * 0.45f);
				break;

			case Alkonost:
				VfxTextures.Bloom(batch, pos, color, radius * 1.5f * pulse, op * 0.45f);
				VfxTextures.ProjGlow(batch, ProjectileID.RainbowCrystalExplosion, pos, color, t * 0.9f, radius * 0.026f * pulse, op * 0.55f);
				for (int i = 0; i < 4; i++)
					VfxTextures.Lance(batch, pos, color, t * 0.6f + i * MathHelper.PiOver2, new Vector2(radius * 2.1f, radius * 0.42f), op * 0.34f);
				if (phase2)
					VfxTextures.HallowShimmerRing(batch, pos, color, t * 1.4f, radius * 1.15f, op * 0.42f);
				break;

			case Sirin:
				VfxTextures.Bloom(batch, pos, color, radius * 1.45f * pulse, op * 0.46f);
				VfxArt.Flare(batch, pos, color, -MathHelper.PiOver2 + MathF.Sin(t * 2.2f) * 0.14f,
					new Vector2(radius * 2.2f, radius * 0.95f), op * 0.48f);
				if (phase2)
					VfxTextures.HallowShimmerRing(batch, pos, color, -t * 1.5f, radius * 1.15f, op * 0.42f);
				break;

			case Poludnitsa:
				VfxTextures.Bloom(batch, pos, color, radius * 1.55f * pulse, op * 0.5f);
				VfxTextures.FlameAura(batch, 5, pos, color, t * 0.5f, radius * 0.026f * pulse, op * 0.56f);
				break;

			case RaijuBeast:
				VfxTextures.Bloom(batch, pos, color, radius * 1.25f, op * 0.4f);
				VfxTextures.ProjGlow(batch, ProjectileID.CultistBossLightningOrb, pos, color, t * 3f, radius * 0.024f * pulse, op * 0.62f);
				break;

			case ReedBailiff:
				VfxTextures.Bloom(batch, pos, color, radius * 1.35f * pulse, op * 0.42f);
				VfxArt.Ring(batch, pos, color, t * 0.7f, radius * 1.05f * pulse, op * 0.42f);
				break;

			case HuntMaster:
				VfxTextures.FlameAura(batch, 0, pos, color, MathF.Sin(t * 3f) * 0.15f, radius * 0.024f * pulse, op * 0.48f);
				float dir = npc.velocity.LengthSquared() > 2f ? npc.velocity.ToRotation() : (npc.spriteDirection == 1 ? 0f : MathHelper.Pi);
				VfxTextures.Lance(batch, pos, color, dir, new Vector2(radius * 2.4f, radius * 0.55f), op * 0.44f);
				break;
		}
	}
}
