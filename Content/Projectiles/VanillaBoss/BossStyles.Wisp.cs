using Wispbound.Common.Vfx.Rays;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	// The mod's own bosses, the sky sisters included (ids 60-69).
	internal static partial class BossStyles
	{
		public const int Rock = 60, Curse = 61, Needle = 62, Hex = 63, DragonFire = 64, Brine = 65, Ink = 66, Paper = 67, Eater = 68;
		public const int CaveIn = 60, Gaze = 61, Soul = 62, Pestle = 63, Breath = 64, Geyser = 65, SunRay = 66, MoonRay = 67, InkLine = 68;

		static partial void Wisp() {
			Darts[Rock] = new(ProjectileID.BoulderStaffOfEarth, new Color(255, 140, 50), SoundID.Item69 with { Volume = 0.6f }, 0.16f, DartLook.Spin);
			Darts[Curse] = new(ProjectileID.DemonSickle, new Color(200, 150, 255), SoundID.Item8 with { Volume = 0.6f }, 0f, DartLook.Spin);
			Darts[Needle] = new(ProjectileID.BoneArrow, new Color(120, 255, 190), SoundID.Item17 with { Volume = 0.6f });
			Darts[Hex] = new(ProjectileID.Skull, new Color(160, 230, 90), SoundID.Item8 with { Volume = 0.6f }, 0f, DartLook.Upright);
			Darts[DragonFire] = new(ProjectileID.Fireball, new Color(255, 110, 40), SoundID.Item34 with { Volume = 0.6f }, 0f, DartLook.Spin);
			Darts[Brine] = new(ProjectileID.WaterBolt, new Color(70, 210, 210), SoundID.Item85 with { Volume = 0.6f });
			Darts[Ink] = new(ProjectileID.BlackBolt, new Color(70, 130, 235), SoundID.Item21 with { Volume = 0.6f }, 0f, DartLook.Spin);
			Darts[Paper] = new(ProjectileID.PaperAirplaneA, new Color(245, 232, 200), SoundID.Item1 with { Volume = 0.8f });
			Darts[Eater] = new(0, new Color(165, 115, 240), SoundID.NPCDeath13 with { Volume = 0.4f }, 0f, DartLook.Aimed, NPCID.EaterofSouls);
			Lines[InkLine] = new(new Color(70, 130, 235), SoundID.Item33, 22f, Ray: RayStyle.Shadow);
			Lines[CaveIn] = new(new Color(255, 140, 50), SoundID.Item69, 34f, ProjectileID.BoulderStaffOfEarth, Ray: RayStyle.Fire);
			Lines[Gaze] = new(new Color(240, 220, 80), SoundID.Item33, 26f, Ray: RayStyle.Shadow);
			Lines[Soul] = new(new Color(110, 255, 180), SoundID.Item33, 22f, Ray: RayStyle.Shadow);
			Lines[Pestle] = new(new Color(190, 150, 90), SoundID.Item14, 52f, Ray: RayStyle.Poison);
			Lines[Breath] = new(new Color(255, 100, 30), SoundID.Item34, 40f, ProjectileID.Fireball, Ray: RayStyle.Fire);
			Lines[SunRay] = new(new Color(255, 196, 80), SoundID.Item33, 30f, Ray: RayStyle.Fire);
			Lines[MoonRay] = new(new Color(120, 150, 255), SoundID.Item33, 30f, Ray: RayStyle.Frost);
			Lines[Geyser] = new(new Color(80, 200, 230), SoundID.Item85, 36f, ProjectileID.Bubble, Ray: RayStyle.Frost);
		}
	}
}
