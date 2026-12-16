using Wispbound.Common.Vfx.Rays;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	// Styles 30-39: the mechanical bosses.
	internal static partial class BossStyles
	{
		public const int RedBeam = 30, CursedFire = 31, DestroyerBeam = 32, Probe = 33, PrimeBeam = 34, PrimeBomb = 35, PrimeRing = 36;

		static partial void Mechanical() {
			Lines[RedBeam] = new(new Color(255, 40, 40), SoundID.Item33, 22f);
			Darts[CursedFire] = new(ProjectileID.CursedFlameHostile, new Color(120, 255, 60), SoundID.Item8 with { Volume = 0.6f }, 0.06f);
			Lines[DestroyerBeam] = new(new Color(255, 110, 60), SoundID.Item33, 26f);
			Darts[Probe] = new(ProjectileID.DeathLaser, new Color(255, 70, 70), SoundID.Item12 with { Volume = 0.6f });
			Lines[PrimeBeam] = new(new Color(110, 200, 255), SoundID.Item33, 28f, Ray: RayStyle.Electric);
			Darts[PrimeBomb] = new(ProjectileID.BombSkeletronPrime, new Color(255, 170, 60), SoundID.Item8 with { Volume = 0.6f }, 0.12f, DartLook.Spin);
			Darts[PrimeRing] = Darts[PrimeBomb] with { Gravity = 0f };
		}
	}
}
