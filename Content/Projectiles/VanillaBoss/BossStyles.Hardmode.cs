using Wispbound.Common.Vfx.Rays;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	internal static partial class BossStyles
	{
		public const int PlanteraSeed = 40;
		public const int PlanteraThorn = 41;
		public const int PlanteraThornLine = 42;
		public const int GolemFire = 43;
		public const int GolemFireLine = 44;
		public const int FishronBolt = 45;
		public const int FishronBubbleLine = 46;
		public const int QueenLance = 47;

		static partial void Hardmode() {
			Darts[PlanteraSeed] = new(ProjectileID.PoisonSeedPlantera, new Color(150, 230, 90), SoundID.Item17 with { Volume = 0.6f });
			Darts[PlanteraThorn] = new(ProjectileID.ThornBall, new Color(220, 70, 140), SoundID.Item17 with { Volume = 0.6f }, 0f, DartLook.Spin);
			Darts[GolemFire] = new(ProjectileID.Fireball, new Color(255, 150, 50), SoundID.Item34 with { Volume = 0.6f });
			Darts[FishronBolt] = new(ProjectileID.WaterBolt, new Color(80, 190, 255), SoundID.Item85 with { Volume = 0.6f });
			Darts[QueenLance] = new(ProjectileID.QueenSlimeMinionBlueSpike, new Color(190, 140, 255), SoundID.Item101 with { Volume = 0.6f });
			Lines[PlanteraThornLine] = new(new Color(220, 70, 140), SoundID.Item17, 30f, ProjectileID.ThornBall, Ray: RayStyle.Poison);
			Lines[GolemFireLine] = new(new Color(255, 140, 40), SoundID.Item34, 34f, ProjectileID.Fireball, Ray: RayStyle.Fire);
			Lines[FishronBubbleLine] = new(new Color(100, 200, 255), SoundID.Item85, 28f, ProjectileID.Bubble, Ray: RayStyle.Poison);
		}
	}
}
