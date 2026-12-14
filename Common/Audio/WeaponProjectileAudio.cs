using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Common.Audio;

// Launch, hit and burst sounds of weapon projectiles, taken from the per-weapon table.
public sealed class WeaponProjectileAudio : GlobalProjectile
{
	private WeaponSoundProfile profile;
	private ProjAudioRole role;
	private bool resolved;

	public override bool InstancePerEntity => true;

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
		lateInstantiation && (entity.ModProjectile == null || entity.ModProjectile.Mod == Mod);

	// Runs on the first update rather than OnSpawn so that other clients hear it too.
	public override void PostAI(Projectile projectile) {
		if (resolved) return;
		resolved = true;
		if (projectile.hostile) return;
		int source = projectile.GetGlobalProjectile<ResonanceGlobalProjectile>().SourceItemType;
		if (source > 0 && ItemLoader.GetItem(source)?.Mod != Mod) source = 0;
		if (!WeaponAudioTable.TryGetProjectile(projectile, source, out profile, out role)) return;
		if (role is ProjAudioRole.Primary or ProjAudioRole.Secondary) Play(profile.Launch, projectile.Center);
		else if (role == ProjAudioRole.Burst) Play(profile.Special, projectile.Center);
	}

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (profile == null) return;
		Play(profile.Impact, target.Center);
		if (hit.Crit && profile.CritSpecial) Play(profile.Special, target.Center);
	}

	public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
		// Walkers "collide" every tick under gravity; only real hits make a sound.
		if (profile is { TileAudio: true } && Vector2.DistanceSquared(projectile.velocity, oldVelocity) > 4f)
			Play(profile.Impact, projectile.Center);
		return true;
	}

	public override void OnKill(Projectile projectile, int timeLeft) {
		if (profile is { KillSpecial: true } && role != ProjAudioRole.ImpactOnly
			&& (!profile.KillSecondaryOnly || role == ProjAudioRole.Secondary))
			Play(profile.Special, projectile.Center);
	}

	private static void Play(SoundStyle? style, Vector2 position) {
		if (style is SoundStyle sound) AudioLayers.Play(sound, position);
	}
}
