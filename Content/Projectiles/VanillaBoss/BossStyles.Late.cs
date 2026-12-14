using Wispbound.Common.Vfx.Rays;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	internal static partial class BossStyles
	{
		public const int IceShard = 20, IceColumn = 21, BloodLaser = 22, Hungry = 23, QueenCrystal = 24;

		static partial void Late() {
			Darts[IceShard] = new(ProjectileID.FrostShard, new Color(150, 220, 255), SoundID.Item30 with { Volume = 0.6f }, 0.18f);
			Lines[IceColumn] = new(new Color(150, 220, 255), SoundID.Item28, 34f, ProjectileID.FrostShard, Ray: RayStyle.Frost);
			Lines[BloodLaser] = new(new Color(220, 30, 50), SoundID.Item33, 26f, Ray: RayStyle.Poison);
			Darts[Hungry] = new(0, new Color(235, 60, 70), SoundID.Item8 with { Volume = 0.6f }, 0f, DartLook.Aimed, NPCID.TheHungry);
			Darts[QueenCrystal] = new(ProjectileID.QueenSlimeMinionBlueSpike, new Color(190, 140, 255), SoundID.Item101 with { Volume = 0.6f }, 0.12f);
		}
	}
}
