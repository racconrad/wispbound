using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace Wispbound.Common.Config;

// Each player picks their own: none of this changes how a fight plays.
public class WispboundClientConfig : ModConfig
{
	public override ConfigScope Mode => ConfigScope.ClientSide;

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

	public override void OnChanged() => Effects.Refresh(this);
}

// The effect settings read every frame, cached so hot paths do not look the config up each call.
public static class Effects
{
	public static int ParticleAmount { get; private set; } = 100;
	public static bool ScreenShake { get; private set; } = true;
	public static bool Ambient { get; private set; } = true;
	public static bool Filters { get; private set; } = true;

	internal static void Refresh(WispboundClientConfig config) {
		ParticleAmount = config.ParticleAmount;
		ScreenShake = config.ScreenShake;
		Ambient = config.AmbientEffects;
		Filters = config.ScreenFilters;
	}

	// True when a new particle may be made at the chosen amount.
	public static bool Roll() => ParticleAmount >= 100 || ParticleAmount > 0 && Terraria.Main.rand.Next(100) < ParticleAmount;
}
