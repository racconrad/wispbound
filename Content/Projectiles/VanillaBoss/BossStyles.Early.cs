using Wispbound.Common.Vfx.Rays;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	// Eater of Worlds, Brain of Cthulhu, Queen Bee and the Skeletron bone lob (ids 10-19).
	internal static partial class BossStyles
	{
		public const int CorruptSpit = 10, BloodDrop = 11, Stinger = 12, Honey = 13, BoneLob = 14;
		public const int CorruptEruption = 10, CrimsonIllusion = 11, HoneyBeam = 12;

		static partial void Early() {
			Darts[CorruptSpit] = new(ProjectileID.CursedFlameHostile, new Color(120, 220, 90), SoundID.Item17 with { Volume = 0.6f }, 0.12f);
			Darts[BloodDrop] = new(ProjectileID.BloodShot, new Color(200, 30, 60), SoundID.Item8 with { Volume = 0.6f });
			Darts[Stinger] = new(ProjectileID.HornetStinger, new Color(255, 200, 60), SoundID.Item17 with { Volume = 0.6f });
			Darts[Honey] = new(ProjectileID.IchorSplash, new Color(255, 170, 40), SoundID.Item85 with { Volume = 0.5f }, 0.15f);
			Darts[BoneLob] = new(ProjectileID.SkeletonBone, new Color(235, 225, 195), SoundID.Item8 with { Volume = 0.6f }, 0.16f, DartLook.Spin);
			Lines[CorruptEruption] = new(new Color(140, 90, 220), SoundID.Item95, 40f, ProjectileID.VilethornBase, Ray: RayStyle.Shadow);
			Lines[CrimsonIllusion] = new(new Color(220, 40, 70), SoundID.Item33, 20f, Ray: RayStyle.Shadow);
			Lines[HoneyBeam] = new(new Color(255, 190, 50), SoundID.Item33, 26f, Ray: RayStyle.Poison);
		}
	}
}
