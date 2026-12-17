using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Wispbound.Common.Config;

// Each player picks their own: none of this changes how a fight plays.
public class WispboundClientConfig : ModConfig
{
	public override ConfigScope Mode => ConfigScope.ClientSide;

	internal static WispboundClientConfig Now => ModContent.GetInstance<WispboundClientConfig>();

	[Header("Extras")]
	[DefaultValue(true)]
	public bool DeathRecap;

	[DefaultValue(true)]
	public bool LaughingCat;

	[DefaultValue(true)]
	public bool FourthWall;

	[DefaultValue(true)]
	public bool CampfireTalks;

	[Header("Bosses")]
	[DefaultValue(true)]
	public bool BossIntroAnimation;

	[DefaultValue(true)]
	public bool BossIntroTitle;

	[DefaultValue(true)]
	public bool BossIntroCamera;

	[DefaultValue(true)]
	public bool BossAttackCinematics;

	[DefaultValue(true)]
	public bool BossAttackCamera;

	// Summonings, boss deaths and the omen.
	[DefaultValue(true)]
	public bool SceneEffects;

	[Header("Town")]
	[DefaultValue(true)]
	public bool PriestessPortrait;

	[Header("Effects")]
	// Share of the mod's particles that are actually created; lower it on slow machines.
	[Range(0, 100)]
	[Increment(10)]
	[Slider]
	[DefaultValue(100)]
	public int ParticleAmount;

	[DefaultValue(true)]
	public bool ScreenShake;

	// Wandering wisps, drifting motes off crystals and veins, glowing pools: the caves' idle life.
	[DefaultValue(true)]
	public bool AmbientEffects;

	// Heat, water and sky shaders over the whole screen during boss fights: the costliest effect on a weak graphics card.
	[DefaultValue(true)]
	public bool ScreenFilters;

	// Sword crescents, mace trails and their sparks.
	[DefaultValue(true)]
	public bool WeaponEffects;

	// Rounds and gauges by the cursor instead of over the head.
	[DefaultValue(false)]
	public bool AmmoAtCursor;

	// The motion and flourish of using a weapon.
	[DefaultValue(true)]
	public bool UseAnimations;

	// The night's brightness follows the moon.
	[DefaultValue(true)]
	public bool MoonLighting;

	public override void OnChanged() => Effects.Refresh(this);
}

// The effect settings read every frame, cached so hot paths do not look the config up each call.
public static class Effects
{
	public static int ParticleAmount { get; private set; } = 100;
	public static bool ScreenShake { get; private set; } = true;
	public static bool Ambient { get; private set; } = true;
	public static bool Filters { get; private set; } = true;
	public static bool Scenes { get; private set; } = true;
	public static bool Weapons { get; private set; } = true;
	public static bool UseAnimations { get; private set; } = true;
	public static bool MoonLight { get; private set; } = true;

	internal static void Refresh(WispboundClientConfig config) {
		ParticleAmount = config.ParticleAmount;
		ScreenShake = config.ScreenShake;
		Ambient = config.AmbientEffects;
		Filters = config.ScreenFilters;
		Scenes = config.SceneEffects;
		Weapons = config.WeaponEffects;
		UseAnimations = config.UseAnimations;
		MoonLight = config.MoonLighting;
	}

	// True when a new particle may be made at the chosen amount.
	public static bool Roll() => ParticleAmount >= 100 || ParticleAmount > 0 && Terraria.Main.rand.Next(100) < ParticleAmount;
}
