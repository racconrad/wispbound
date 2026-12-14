using Wispbound.Common.Vfx.Rays;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	internal enum DartLook : byte { Aimed, Spin, Upright }

	// Texture is a vanilla projectile id, or an NPC id when Npc is set. Gravity is added to velocity.Y every tick.
	internal readonly record struct DartStyle(int Projectile, Color Tint, SoundStyle Sound, float Gravity = 0f, DartLook Look = DartLook.Aimed, int Npc = 0);

	// Sprite, when set, is a vanilla projectile id repeated along the line.
	internal readonly record struct LineStyle(Color Color, SoundStyle Sound, float Thickness = 30f, int Sprite = 0, RayStyle Ray = RayStyle.Neutral);

	// Style ids live in the boss group files (BossStyles.<Group>.cs) so each group owns its own range:
	// core 0-9, Early 10-19, Late 20-29, Mechanical 30-39, Hardmode 40-49, Endgame 50-59.
	internal static partial class BossStyles
	{
		// Moonlight spat by lunar-blessed enemies.
		public const int MoonDart = 90;
		// The Old One's Army bosses, in their own projectiles.
		public const int DarkBolt = 91, OgreSpit = 92, BetsyFire = 93;

		public static readonly Dictionary<int, DartStyle> Darts = new();
		public static readonly Dictionary<int, LineStyle> Lines = new();

		static BossStyles() {
			Darts[BossDart.Style.Gel] = new(ProjectileID.SpikedSlimeSpike, new Color(90, 150, 255), SoundID.Item17, 0.18f);
			Darts[BossDart.Style.Blood] = new(ProjectileID.BloodShot, new Color(235, 60, 70), SoundID.Item8 with { Volume = 0.6f });
			Darts[BossDart.Style.Eye] = new(0, new Color(235, 60, 70), SoundID.Item8 with { Volume = 0.6f }, 0f, DartLook.Aimed, NPCID.ServantofCthulhu);
			Darts[BossDart.Style.Bone] = new(ProjectileID.SkeletonBone, new Color(235, 225, 195), SoundID.Item8 with { Volume = 0.6f }, 0f, DartLook.Spin);
			Darts[BossDart.Style.Skull] = new(ProjectileID.Skull, new Color(170, 110, 240), SoundID.Item8 with { Volume = 0.6f }, 0f, DartLook.Upright);
			Darts[BossDart.Style.Ruby] = new(ProjectileID.RubyBolt, new Color(235, 40, 70), SoundID.Item43 with { Volume = 0.6f });
			Lines[BossLine.Style.Gel] = new(new Color(90, 150, 255), SoundID.Item95, Ray: RayStyle.Poison);
			Lines[BossLine.Style.Gaze] = new(new Color(235, 50, 60), SoundID.Item33, 22f);
			Lines[BossLine.Style.Bone] = new(new Color(235, 225, 195), SoundID.Item69, 30f, ProjectileID.SkeletonBone);
			Darts[MoonDart] = new(ProjectileID.SapphireBolt, new Color(150, 190, 255), SoundID.Item8 with { Volume = 0.6f });
			Darts[DarkBolt] = new(ProjectileID.DD2DarkMageBolt, new Color(180, 110, 240), SoundID.Item8 with { Volume = 0.6f });
			Darts[OgreSpit] = new(ProjectileID.DD2OgreSpit, new Color(150, 200, 70), SoundID.Item17, 0.25f, DartLook.Spin);
			Darts[BetsyFire] = new(ProjectileID.DD2BetsyFireball, new Color(255, 120, 60), SoundID.Item73 with { Volume = 0.6f });
			Early();
			Late();
			Mechanical();
			Hardmode();
			Endgame();
			Wisp();
		}

		static partial void Early();
		static partial void Late();
		static partial void Mechanical();
		static partial void Hardmode();
		static partial void Endgame();
		static partial void Wisp();
	}
}
