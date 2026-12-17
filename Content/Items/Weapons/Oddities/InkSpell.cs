using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Weapons.Oddities;

// What the drawing becomes. ai0: 0 burst, 1 spear, 2 seeking bolt, 3 blot, 4 turret, 5 box, 6 whirl; ai1: the size, or for the turret 1 when it is the eye.
public class InkSpell : ModProjectile
{
	private static readonly Color Ink = new(120, 90, 230), Deep = new(50, 25, 110), Gold = new(255, 225, 120);
	private int Mode => (int)Projectile.ai[0];
	private Color Tint => Mode == 4 && Projectile.ai[1] > 0f ? Gold : Ink;
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetStaticDefaults() {
		ProjectileID.Sets.TrailCacheLength[Type] = 6;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 150;
		Projectile.ignoreWater = true;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	private void Stay(int size, int life, int cooldown = -1) {
		if (size > 0) Projectile.Resize(size, size);
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = life;
		Projectile.localNPCHitCooldown = cooldown;
	}

	public override void OnSpawn(Terraria.DataStructures.IEntitySource source) {
		switch (Mode) {
			case 0:
				Stay((int)Projectile.ai[1] * 2, 14);
				PixelFx.Pop(Projectile.Center, Ink, Projectile.ai[1] / 40f, 16);
				break;
			case 1:
				Projectile.penetrate = 6;
				Projectile.timeLeft = 60;
				break;
			case 3:
				Stay(0, 12);
				PixelFx.Pop(Projectile.Center, Ink, 0.8f, 6);
				break;
			case 4:
				Stay(28, Projectile.ai[1] > 0f ? 720 : 360);
				Projectile.friendly = false;
				break;
			case 5:
				Stay((int)Projectile.ai[1] * 2, 180, 20);
				PixelFx.Pop(Projectile.Center, Ink, Projectile.ai[1] / 40f, 12);
				break;
			case 6:
				Stay(140, 150, 15);
				break;
		}
	}

	private NPC Nearest(float reach) {
		NPC best = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < reach && (best == null || npc.Distance(Projectile.Center) < best.Distance(Projectile.Center))) best = npc;
		return best;
	}

	public override void AI() {
		if (Mode == 2) Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		switch (Mode) {
			case 0:
				PixelFx.Ring(Projectile.Center, Ink, Projectile.ai[1] * (1f - Projectile.timeLeft / 14f), 14, 0f, 1.2f, Projectile.timeLeft);
				break;
			case 2 when Projectile.timeLeft < 130:
				NPC target = Nearest(450f);
				if (target != null) Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * 12f, 0.1f);
				break;
			case 4:
				Projectile.rotation += 0.04f;
				if (Projectile.timeLeft % 8 == 0) PixelFx.Gather(Projectile.Center, Tint, 50f, 1);
				NPC prey = Nearest(700f);
				if (prey != null && Projectile.owner == Main.myPlayer && Projectile.timeLeft % (Projectile.ai[1] > 0f ? 11 : 22) == 0)
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.DirectionTo(prey.Center) * 11f, Projectile.type, Projectile.damage, 2f, Projectile.owner, 2f);
				break;
			case 5:
				if (Main.netMode != NetmodeID.MultiplayerClient)
					foreach (NPC npc in Main.ActiveNPCs)
						if (!npc.boss && npc.knockBackResist > 0f && npc.Hitbox.Intersects(Projectile.Hitbox)) {
							npc.velocity *= 0.85f;
							npc.netUpdate = true;
						}
				if (Main.rand.NextBool(2))
					VfxArt.SpawnDust(Projectile.Center + (Main.rand.NextBool() ? new Vector2(Main.rand.NextFloat(-0.5f, 0.5f) * Projectile.width, Main.rand.NextBool() ? -0.5f : 0.5f * Projectile.height)
						: new Vector2(Main.rand.NextBool() ? -0.5f : 0.5f * Projectile.width, Main.rand.NextFloat(-0.5f, 0.5f) * Projectile.height)), Vector2.Zero, DustID.TintableDustLighted, Ink, 1.2f);
				break;
			case 6:
				Projectile.rotation += 0.2f;
				PixelFx.Gather(Projectile.Center, Ink, 220f, 2);
				if (Main.netMode != NetmodeID.MultiplayerClient)
					foreach (NPC npc in Main.ActiveNPCs)
						if (!npc.boss && !npc.friendly && npc.knockBackResist > 0f && npc.Distance(Projectile.Center) < 320f) {
							npc.velocity += (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * 0.9f * npc.knockBackResist;
							npc.netUpdate = true;
						}
				break;
		}
		if (Mode is 1 or 2) PixelFx.Trail(Projectile, Tint, Mode == 1 ? 1.6f : 1f);
		else if (Mode is 3 or 4) VfxArt.SpawnDust(Projectile.Center, Vector2.Zero, DustID.TintableDustLighted, Tint, Mode == 3 ? 1.6f : 1.1f);
		Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.4f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		PixelFx.Pop(target.Center, Tint, 0.7f, 5);
		if (Mode != 5) return;
		target.AddBuff(BuffID.Slow, 90);
		target.AddBuff(BuffID.Confused, 60);
	}

	// The whirl ends with a burst.
	public override void OnKill(int timeLeft) {
		if (Mode == 6 && Projectile.owner == Main.myPlayer)
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, Projectile.type, Projectile.damage * 4, 6f, Projectile.owner, 0f, 110f);
	}

	// Ink in blocks: dark violet outlines with a lighter core, the bolt as a real gem bolt.
	public override bool PreDraw(ref Color lightColor) {
		var sb = Main.spriteBatch;
		Vector2 at = Projectile.Center - Main.screenPosition;
		switch (Mode) {
			case 1:
				Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
				PixelFx.Line(sb, at - dir * 24f, at + dir * 8f, Deep, Ink, 1);
				PixelFx.Block(sb, at + dir * 12f, new Color(215, 195, 255), 2);
				break;
			case 2:
				PixelFx.Bolt(Projectile, ProjectileID.AmethystBolt, Ink);
				break;
			case 3:
				PixelFx.Rect(sb, at, 4, 4, Deep);
				PixelFx.Rect(sb, at + new Vector2(-6f, 4f), 2, 2, Deep);
				PixelFx.Rect(sb, at + new Vector2(6f, -4f), 2, 2, Ink);
				break;
			case 4:
				for (int i = 0; i < 3; i++)
					PixelFx.Line(sb, at + (Projectile.rotation + i * MathHelper.TwoPi / 3f).ToRotationVector2() * 28f, at + (Projectile.rotation + (i + 1) * MathHelper.TwoPi / 3f).ToRotationVector2() * 28f, Deep, Tint);
				PixelFx.Block(sb, at, Tint, 2);
				break;
			case 5:
				Vector2 half = new Vector2(Projectile.width, Projectile.height) / 2f;
				Vector2[] corner = [-half, new(half.X, -half.Y), half, new(-half.X, half.Y)];
				for (int i = 0; i < 4; i++) PixelFx.Line(sb, at + corner[i], at + corner[(i + 1) % 4], Deep, Ink);
				break;
			case 6:
				for (int i = 0; i < 16; i++) {
					float turn = Projectile.rotation + i * 0.55f;
					PixelFx.Block(sb, at + turn.ToRotationVector2() * (70f - i * 4f), i % 2 == 0 ? Ink : Deep, i < 5 ? 2 : 1);
				}
				PixelFx.Rect(sb, at, 6, 6, Deep);
				PixelFx.Rect(sb, at, 2, 2, Ink);
				break;
		}
		return false;
	}
}
