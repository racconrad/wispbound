using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Config;

namespace Wispbound.Common.Flails;

// What the spin looks like: echoes of the head, a band of light that thickens with each level, the mace's own
// matter, and a shockwave where a full throw first meets something. All of it on every screen.
public partial class FlailCharge
{
	private const int Echoes = 8;

	// Where the head has been, measured from the hand so that walking does not smear it.
	// Made on first use: a copied instance would otherwise share one array with every other mace.
	private Vector2[] trail;
	private int stored;
	private bool shocked;

	private void Look(Projectile projectile) {
		if (Main.dedServ || !Effects.Weapons) return;
		Vector2 hand = Main.player[projectile.owner].MountedCenter;
		trail ??= new Vector2[Echoes];
		Array.Copy(trail, 0, trail, 1, Echoes - 1);
		trail[0] = projectile.Center - hand;
		stored = Math.Min(Echoes, stored + 1);
		var (main, edge, dust) = FlailLooks.For(projectile.type);
		if (Main.rand.Next(4) < level)
			Dust.NewDustPerfect(projectile.Center + Main.rand.NextVector2Circular(10f, 10f), dust, -projectile.velocity * 0.15f, 0, default, 0.8f + level * 0.3f).noGravity = true;
		if (level > 1 && Main.rand.NextBool(5 - level))
			new SparkParticle(projectile.Center, Main.rand.NextVector2Circular(3f, 3f), edge, 0.9f, 18, 0.92f).Emit();
		Lighting.AddLight(projectile.Center, main.ToVector3() * (0.25f * level));
		if (level == 3 && projectile.ai[0] == Thrown) Shock(projectile, main, edge, dust);
	}

	private void Shock(Projectile projectile, Color main, Color edge, int dust) {
		if (shocked) return;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.friendly || npc.dontTakeDamage || !npc.Hitbox.Intersects(projectile.Hitbox)) continue;
			shocked = true;
			Vector2 at = projectile.Center;
			new GlowParticle(at, Vector2.Zero, edge, 2f, 12).Emit();
			new RingParticle(at, edge, 8f, 90f, 16).Emit();
			new RingParticle(at, main, 8f, 160f, 26).Emit();
			for (int i = 0; i < 24; i++) {
				new ShardParticle(at, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 10f), i % 2 == 0 ? main : edge, 0.9f, 34, 0.93f, 0.15f).Emit();
				Dust.NewDustPerfect(at, dust, Main.rand.NextVector2Circular(7f, 7f), 0, default, 1.7f).noGravity = true;
			}
			VfxShake.At(at, 6f);
			SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.6f, Pitch = 0.2f }, at);
			return;
		}
	}

	public override bool PreDraw(Projectile projectile, ref Color lightColor) {
		if (stored < 2 || !Effects.Weapons || !WispboundWorldConfig.Now.Maces) return true;
		var (main, edge, _) = FlailLooks.For(projectile.type);
		Vector2 hand = Main.player[projectile.owner].MountedCenter;
		if (projectile.ai[0] == Spinning) {
			int turn = Math.Sign(trail[1].X * trail[0].Y - trail[1].Y * trail[0].X);
			for (int i = 0; i < level; i++)
				SwingSmear.Draw(hand, trail[0].ToRotation(), turn, 1.1f * level, trail[0].Length() + 6f * i, edge, main, 0.9f);
		}
		Main.instance.LoadProjectile(projectile.type);
		Texture2D texture = TextureAssets.Projectile[projectile.type].Value;
		Rectangle frame = texture.Frame(1, Main.projFrames[projectile.type], 0, projectile.frame);
		for (int i = stored - 1; i > 0; i -= 2 - level / 3)
			Main.spriteBatch.Draw(texture, hand + trail[i] - Main.screenPosition, frame, main * (0.12f * level * (1f - i / (float)Echoes)),
				projectile.rotation, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
		return true;
	}
}
