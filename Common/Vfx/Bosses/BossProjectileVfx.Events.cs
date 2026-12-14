using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Events;

namespace Wispbound.Common.Vfx.Bosses;

internal static partial class BossProjectileVfx
{
	private static void Events(Projectile p) {
		Color frost = new(145, 225, 240);
		Color noon = new(255, 218, 105);
		Color storm = new(255, 240, 145);
		Color water = new(110, 205, 205);
		switch (p.ModProjectile) {
			case HuntArrow:
				new RibbonParticle(p.Center, -p.velocity * 0.15f, frost, 2f, 10, curl: 0f).Emit(); break;
			case HuntHound:
				new SmokeParticle(p.Bottom, p.localAI[0] < 38 ? -Vector2.UnitY : -p.velocity * 0.12f,
					frost, 0.4f, 0.9f, 10, additive: true).Emit(); break;
			case EchoRider when p.ai[0] > 0:
				new RibbonParticle(p.Bottom, -p.velocity * 0.18f, frost * 0.6f, 4f, 14, curl: -0.06f).Emit(); break;
			case NoonSickle:
				Vector2 rim = p.rotation.ToRotationVector2() * 16f;
				new ShardParticle(p.Center + rim, -p.velocity * 0.08f, noon, 0.7f, 8, gravity: 0f).Emit(); break;
			case MirageFlare:
				bool hot = p.localAI[0] >= Math.Max(36, p.ai[0]);
				float x = ((Main.GameUpdateCount / 6 % 5) - 2f) * 24f;
				new SmokeParticle(p.Center + new Vector2(x, -6f), -Vector2.UnitY * (hot ? 2f : 0.4f),
					noon, 0.35f, hot ? 0.75f : 0.45f, 8, additive: true).Emit(); break;
			case ThunderBall:
				Vector2 spoke = (Main.GameUpdateCount * 0.7f).ToRotationVector2();
				new SparkParticle(p.Center + spoke * 8f, spoke * 2f, storm, 0.9f, 8).Emit(); break;
			case SparkAftershock:
				Vector2 end = new(p.ai[0], p.ai[1]);
				float along = (Main.GameUpdateCount / 6 % 7) / 6f;
				new SparkParticle(Vector2.Lerp(p.Center, end, along), (end - p.Center).SafeNormalize(Vector2.UnitX),
					storm * (p.localAI[0] >= 46 ? 0.8f : 0.3f), 0.45f, 6).Emit(); break;
			case EventHazard:
				float stripX = ((Main.GameUpdateCount / 6 % 9) - 4f) * 110f;
				new SparkParticle(p.Center + new Vector2(stripX, -6f), new Vector2(2f, 0f),
					storm * (p.ai[0] <= 0 ? 0.8f : 0.25f), 0.45f, 6).Emit(); break;
			case BailiffMillstone:
				new SmokeParticle(p.Bottom, new Vector2(-p.ai[0], -0.5f), new Color(130, 160, 130),
					0.35f, p.localAI[0] >= 42 ? 0.9f : 0.5f, 8).Emit(); break;
			case SeizureNet:
				Vector2 weight = p.rotation.ToRotationVector2() * 15f;
				new ShardParticle(p.Center + weight, -p.velocity * 0.1f, new Color(170, 190, 120),
					0.49f, 6, gravity: 0f).Emit(); break;
		}
	}
}
