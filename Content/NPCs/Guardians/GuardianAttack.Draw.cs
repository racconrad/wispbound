using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

public partial class GuardianAttack
{
	private static readonly Color Leaf = new(116, 216, 72), Water = new(84, 196, 236), Ice = new(200, 244, 255),
		Sand = new(236, 190, 110), Fire = new(255, 120, 30), Thorn = new(120, 90, 40), Holy = new(255, 214, 110);

	private Color Tint => casterElement?.Mid ?? Kind switch {
		AttackKind.Leaf when Kindled => Fire,
		AttackKind.Leaf or AttackKind.Whirl or AttackKind.Seed => Leaf,
		AttackKind.Jelly or AttackKind.Bubble or AttackKind.WaterSerpent => Water,
		AttackKind.Frost => Ice,
		AttackKind.SandSerpent => Sand,
		AttackKind.HolySerpent or AttackKind.LightFeather or AttackKind.LightMote or AttackKind.ReturnSpark or AttackKind.LightOrb => Holy,
		AttackKind.Steam => Color.White,
		AttackKind.Devil => NPC.ai[3] > 0f ? Fire : Sand,
		_ => Fire
	};

	private void Trail() {
		if (Main.dedServ || !VfxArt.Visible(NPC.Center, 120f)) return;
		Lighting.AddLight(NPC.Center, Tint.ToVector3() * 0.45f);
		if (Age == Span - 1) Dissolve();
		if (Grounded && Main.rand.NextBool(4))
			// rooted magic sheds motes that rise and fade, like pollen or spray
			new RoundGlowParticle(NPC.Bottom + new Vector2(Main.rand.NextFloat(-NPC.width * 0.5f, NPC.width * 0.5f), -4f),
				new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.6f, 1.4f)), Bright, 0.5f, 40, 0.98f).Emit();
		if ((Age + NPC.whoAmI) % 3 != 0) return;
		Vector2 at = NPC.Center + Main.rand.NextVector2Circular(NPC.width * 0.4f, NPC.height * 0.4f);
		if (fromThreshold && !Grounded && NPC.velocity.LengthSquared() > 1f) {
			new SparkParticle(at, -NPC.velocity * 0.25f + Main.rand.NextVector2Circular(0.8f, 0.8f), Tint, 0.8f, 22).Emit();
			if (Main.rand.NextBool(2)) new RoundGlowParticle(at, Main.rand.NextVector2Circular(0.6f, 0.6f), Bright, 0.45f, 30).Emit();
		}
		else if (Kind is AttackKind.Frost) new ShardParticle(NPC.Bottom, new Vector2(0f, -1.2f), Ice * 0.6f, 0.5f, 40, 0.9f, 0.01f).Emit();
		else if (Kind is AttackKind.Jelly)
			new RoundGlowParticle(at + new Vector2(0f, 8f), new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), 0.9f), Main.rand.NextBool() ? JellyBody : JellyGlow, 0.45f, 36).Emit();
		else if (Kind is AttackKind.WaterSerpent) new RoundGlowParticle(at, new Vector2(0f, 0.8f), Ice, 0.35f, 40).Emit();
		else new RoundGlowParticle(at, -NPC.velocity * 0.08f, Tint, 0.7f, 26).Emit();
	}

	// Expiring magic comes apart into its own light instead of blinking out.
	private void Dissolve() {
		new RingParticle(NPC.Center, Tint, 4f, 40f, 18).Emit();
		for (int i = 0; i < 8; i++)
			new RoundGlowParticle(NPC.Center + Main.rand.NextVector2Circular(NPC.width * 0.5f, NPC.height * 0.5f),
				new Vector2(Main.rand.NextFloat(-0.8f, 0.8f), -Main.rand.NextFloat(0.5f, 1.8f)), i % 2 == 0 ? Tint : Bright, 0.6f, 30).Emit();
	}

	public override void HitEffect(NPC.HitInfo hit) {
		// The keeper's bubbles are full of scalding steam.
		if (NPC.life <= 0 && Kind == AttackKind.Bubble && NPC.ai[2] == 1f && Main.netMode != NetmodeID.MultiplayerClient)
			Spawn(Main.npc[(int)NPC.ai[1]], AttackKind.Steam, NPC.Center, Vector2.Zero);
		if (Main.dedServ) return;
		int count = NPC.life <= 0 ? 10 : 3;
		for (int i = 0; i < count; i++)
			new RoundGlowParticle(NPC.Center, Main.rand.NextVector2Circular(4f, 4f), Tint, 0.8f, 18).Emit();
		if (NPC.life <= 0) GuardianFx.Impact(NPC.Center, Element, fromThreshold ? 1.2f : 0.8f);
	}

	// Vanilla sprites, tinted per element: white or single-colour art that Terraria itself draws for its effects.
	// The animation is the vanilla frame strip plus scale and rotation from code, never painted glow.
	private static readonly Color LeafTint = new(150, 235, 110), FireTint = new(255, 140, 60), SandTint = new(240, 205, 125),
		HolyTint = new(255, 228, 140), WaterTint = new(120, 205, 255), SteamTint = new(230, 236, 246);

	private void Vfx(SpriteBatch batch, Vector2 at, string name, Color tint, float scale, float rotation = 0f, float alpha = 1f,
		bool foot = false, int frame = -1, Vector2? stretch = null) {
		Texture2D texture = ModContent.Request<Texture2D>("Terraria/Images/" + name).Value;
		int frames = VanillaVfx.Frames(name, texture), height = texture.Height / frames;
		Rectangle source = new(0, (frame >= 0 ? frame : (Age / 5 + NPC.whoAmI) % frames) % frames * height, texture.Width, height);
		batch.Draw(texture, at, source, tint * alpha, rotation, new Vector2(source.Width * 0.5f, foot ? height : height * 0.5f),
			(stretch ?? Vector2.One) * scale, SpriteEffects.None, 0f);
	}

	// The element's painted projectile, looping and pointed the way it flies (it is painted flying right).
	private void Flight(SpriteBatch batch) {
		float angle = NPC.velocity.LengthSquared() > 0.5f ? NPC.velocity.ToRotation() : NPC.localAI[3];
		NPC.localAI[3] = angle;
		Element.Fx.DrawFlight(batch, Age / 4 + NPC.whoAmI, NPC.Center, angle);
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		Vector2 at = NPC.Center - screenPos, foot = NPC.Bottom - screenPos;
		if (Telegraphing) Tell(spriteBatch, at, Tint);
		if (fromThreshold && Kind is AttackKind.LightMote or AttackKind.ReturnSpark or AttackKind.LightOrb) {
			Orb(spriteBatch, at, Tint, NPC.width * 0.5f * (1f + 0.08f * MathF.Sin(Age * 0.3f)));
			return false;
		}
		Radiance(spriteBatch, at);
		float flicker = 1f + 0.12f * MathF.Sin(Age * 0.5f + NPC.whoAmI);
		switch (Kind) {
			case AttackKind.Leaf:
				Piece(spriteBatch, NPC.velocity.ToRotation() + MathF.Sin(Age * 0.2f) * 0.4f);
				break;
			case AttackKind.Whirl:
			case AttackKind.Devil:
			case AttackKind.Frost:
				Eruption(spriteBatch);
				break;
			case AttackKind.Seed:
				if (NPC.ai[3] > 0f) {
					float growth = NPC.ai[3] == 2f ? 1f : 0.4f + NPC.localAI[1] / 117f;
					for (int i = -2; i <= 2; i++)
						Vfx(spriteBatch, foot + new Vector2(i * 16f, 0f), "Projectile_228", Color.White, 1.3f * growth, foot: true, frame: i + 2);
				}
				else Flight(spriteBatch);
				break;
			case AttackKind.Jelly:
				SpiritJelly(spriteBatch, at);
				break;
			case AttackKind.Bubble:
				Flight(spriteBatch);
				break;
			case AttackKind.WaterSerpent:
			case AttackKind.SandSerpent:
			case AttackKind.HolySerpent:
				// The head is the element's own bolt; the body is a chain of its pieces.
				if (NPC.ai[2] == 0f) Flight(spriteBatch);
				else Piece(spriteBatch, Age * 0.08f + NPC.ai[2]);
				break;
			case AttackKind.Ember:
			case AttackKind.LightMote:
			case AttackKind.ReturnSpark:
				Flight(spriteBatch);
				break;
			case AttackKind.Mirage:
				Reflection(spriteBatch, at);
				break;
			case AttackKind.LightFeather:
				Piece(spriteBatch, -NPC.velocity.X * 0.1f + MathHelper.PiOver2);
				break;
			case AttackKind.Steam:
				for (int i = 0; i < 6; i++)
					Vfx(spriteBatch, at + (Age * 0.04f + i).ToRotationVector2() * (10f + i * 3f), "Extra_91", SteamTint, 0.9f,
						i * 1.1f, 0.45f * Math.Min(1f, (Span - Age) / 30f));
				break;
		}
		return false;
	}
}
