using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Events;
using Wispbound.Content.Projectiles.Abyss;
using Wispbound.Content.Projectiles.Boss;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Common.Vfx.Bosses;

internal static partial class BossProjectileVfx
{
	public static bool Handles(Projectile p) => p.ModProjectile is ElderRoot or WispPath
		or JoyNoteProj or DawnChordProj or JoyGlissandoProj
		or SorrowTearProj or SorrowDirgeProj or SorrowBellProj
		or HuntArrow or HuntHound or EchoRider or NoonSickle or MirageFlare
		or ThunderBall or SparkAftershock or EventHazard or BailiffMillstone or SeizureNet;

	public static void Tick(Projectile p) {
		if (Main.dedServ || !VfxArt.Visible(p.Center, 2000f)) return;
		// These additions follow the actual hazard, never the safe center of a cage or musical rest.
		if ((Main.GameUpdateCount + (ulong)p.whoAmI) % 6 != 0) return;
		ForestAbyss(p);
		Songbirds(p);
		Events(p);
	}

	public static void Draw(Projectile p, in VfxTrail trail) {
		if (Main.dedServ || !VfxArt.Visible(p.Center, 160f) || p.velocity.LengthSquared() < 4f) return;
		Color color;
		float width;
		VfxTrails.TrailShape shape;
		switch (p.ModProjectile) {
			case JoyNoteProj:
				color = BossColors.Alkonost; width = 5f; shape = VfxTrails.TrailShape.Plume; break;
			case SorrowTearProj or SorrowDirgeProj:
				color = BossColors.Sirin; width = 4f; shape = VfxTrails.TrailShape.Taper; break;
			case HuntArrow or HuntHound:
				color = new Color(130, 225, 235); width = 3f; shape = VfxTrails.TrailShape.Taper; break;
			case EchoRider when p.ai[0] > 0:
				color = new Color(130, 225, 235); width = 9f; shape = VfxTrails.TrailShape.Plume; break;
			case NoonSickle:
				color = new Color(255, 198, 75); width = 9f; shape = VfxTrails.TrailShape.Blade; break;
			default: return;
		}
		VfxTrails.QueueProjectile(p.Center, trail, Color.White, color, width, 0.65f, shape);
	}

	public static void End(Projectile p, Vector2 position) {
		if (Main.dedServ || !VfxArt.Visible(position, 100f)) return;
		switch (p.ModProjectile) {
			case SorrowBellProj when p.ai[0] == 0 && p.localAI[0] >= System.Math.Max(36, p.ai[1]):
				new RingParticle(position, BossColors.Sirin, 12f, 64f, 16,
					aspect: new Vector2(1f, 0.35f)).Emit(); break;
			case NoonSickle:
				new ShardParticle(position, -p.velocity * 0.2f, BossColors.Alkonost, 1.12f, 14).Emit(); break;
			case ThunderBall:
				for (int i = 0; i < 3; i++)
					new SparkParticle(position, (i * MathHelper.TwoPi / 3f).ToRotationVector2() * 3f,
						new Color(255, 240, 140), 1.44f, 12).Emit();
				break;
			case BailiffMillstone:
				new SmokeParticle(position, -Vector2.UnitY, new Color(125, 150, 125), 0.75f, 2f, 18).Emit(); break;
			case HuntArrow or HuntHound or EchoRider:
				new RibbonParticle(position, -p.velocity * 0.3f - Vector2.UnitY, new Color(130, 220, 240), 3f, 18).Emit(); break;
			case JoyNoteProj or SorrowTearProj or SorrowDirgeProj:
				new RibbonParticle(position, -Vector2.UnitY * 2f, VfxPalette.For(p.ModProjectile), 3f, 16).Emit(); break;
			case SeizureNet:
				new ShardParticle(position, Vector2.UnitY, new Color(175, 190, 120), 0.84f, 12).Emit(); break;
		}
	}
}
