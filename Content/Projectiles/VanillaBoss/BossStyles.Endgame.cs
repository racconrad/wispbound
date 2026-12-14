using Wispbound.Common.Vfx.Rays;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	internal static partial class BossStyles
	{
		public const int Prism = 50, Fire = 51, Ice = 52, Storm = 53, PhantasmEye = 54, MoonBolt = 55;
		public const int RainbowLine = 56, PhantasmLine = 57, StormStrike = 58;

		static partial void Endgame() {
			Darts[Prism] = new(ProjectileID.HallowBossRainbowStreak, new Color(255, 170, 230), SoundID.Item9 with { Volume = 0.6f });
			Darts[Fire] = new(ProjectileID.CultistBossFireBall, new Color(255, 130, 40), SoundID.Item34 with { Volume = 0.6f }, 0f, DartLook.Spin);
			Darts[Ice] = new(ProjectileID.CultistBossIceMist, new Color(120, 210, 255), SoundID.Item30 with { Volume = 0.6f });
			Darts[Storm] = new(ProjectileID.CultistBossLightningOrb, new Color(130, 190, 255), SoundID.Item122 with { Volume = 0.5f }, 0f, DartLook.Spin);
			Darts[PhantasmEye] = new(ProjectileID.PhantasmalEye, new Color(110, 240, 210), SoundID.Item8 with { Volume = 0.6f });
			Darts[MoonBolt] = new(ProjectileID.PhantasmalBolt, new Color(110, 240, 210), SoundID.Item8 with { Volume = 0.6f });
			Lines[RainbowLine] = new(new Color(255, 190, 240), SoundID.Item9, 26f, ProjectileID.HallowBossRainbowStreak, Ray: RayStyle.Prism);
			Lines[StormStrike] = new(new Color(130, 190, 255), SoundID.Item122 with { Volume = 0.6f }, 26f, Ray: RayStyle.Electric);
			Lines[PhantasmLine] = new(new Color(110, 240, 210), SoundID.Item33, 24f, Ray: RayStyle.Shadow);
		}
	}
}
