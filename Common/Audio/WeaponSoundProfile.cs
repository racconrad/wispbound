using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace Wispbound.Common.Audio;

public enum ProjAudioRole : byte
{
	Primary,
	Secondary,
	Burst,
	Minion,
	ImpactOnly
}

public sealed class WeaponSoundProfile
{
	public SoundStyle? Use { get; init; }
	public SoundStyle? Launch { get; init; }
	public SoundStyle? Impact { get; init; }
	public SoundStyle? Special { get; init; }
	public bool CritSpecial { get; init; }
	public bool KillSpecial { get; init; }
	public bool KillSecondaryOnly { get; init; }
	public bool TileAudio { get; init; }
}

public static partial class WeaponAudioTable
{
	private static readonly Dictionary<string, WeaponSoundProfile> Items = new();
	private static readonly Dictionary<string, (WeaponSoundProfile Profile, ProjAudioRole Role)> Projs = new();
	private static readonly HashSet<string> SharedProjs = new() { "ShardBurst", "FairyRingZone" };

	static WeaponAudioTable() {
		RegisterCore();
		RegisterEarlyBiomes();
		RegisterNatureBiomes();
		RegisterLateBiomes();
		RegisterSkyHollow();
		RegisterMoon();
		RegisterRelics();
	}

	static partial void RegisterCore();
	static partial void RegisterEarlyBiomes();
	static partial void RegisterNatureBiomes();
	static partial void RegisterLateBiomes();
	static partial void RegisterSkyHollow();
	static partial void RegisterMoon();
	static partial void RegisterRelics();

	public static bool TryGetItem(Item item, out WeaponSoundProfile profile) {
		if (item?.ModItem is ModItem modItem && Items.TryGetValue(modItem.Name, out profile))
			return true;
		profile = null;
		return false;
	}

	public static bool TryGetProjectile(Projectile proj, int sourceItemType, out WeaponSoundProfile profile, out ProjAudioRole role) {
		string projName = proj.ModProjectile?.Name;
		if (sourceItemType > 0 && ItemLoader.GetItem(sourceItemType) is ModItem srcItem
			&& Items.TryGetValue(srcItem.Name, out profile)) {
			role = projName != null && Projs.TryGetValue(projName, out var entry)
				&& (entry.Profile == profile || SharedProjs.Contains(projName))
				? (projName == "ShardBurst" && srcItem.Name != "ShardCaster" ? ProjAudioRole.Secondary : entry.Role)
				: ProjAudioRole.Primary;
			return true;
		}
		if (projName != null && Projs.TryGetValue(projName, out var byProj)) {
			profile = byProj.Profile;
			role = byProj.Role;
			return true;
		}
		profile = null;
		role = ProjAudioRole.Primary;
		return false;
	}

	private static SoundStyle Cue(string id, in SoundStyle primary, float vol, float pitch = 0f,
		float pVar = 0.10f, int max = 2, SoundLimitBehavior limit = SoundLimitBehavior.ReplaceOldest,
		params SoundStyle[] extras) =>
		AudioLayers.Register("Wisp/Wpn/" + id, primary, vol, pitch, pVar, max, limit, extras);

	private static SoundStyle Imp(string id, in SoundStyle primary, float vol, float pitch = 0f,
		int max = 2, params SoundStyle[] extras) =>
		AudioLayers.Register("Wisp/Wpn/" + id, primary, vol, pitch, 0.14f, max, SoundLimitBehavior.IgnoreNew, extras);

	private static SoundStyle L(in SoundStyle style, float vol, float pitch = 0f,
		float pVar = 0.10f, int max = 2, SoundLimitBehavior limit = SoundLimitBehavior.IgnoreNew) =>
		AudioLayers.Layer(style, vol, pitch, pVar, max, limit);

	private static void Add(string itemName, WeaponSoundProfile profile,
		string[] primary = null, string[] secondary = null, string[] burst = null, string[] minion = null, string[] impactOnly = null) {
		Items[itemName] = profile;
		Bind(primary, profile, ProjAudioRole.Primary);
		Bind(secondary, profile, ProjAudioRole.Secondary);
		Bind(burst, profile, ProjAudioRole.Burst);
		Bind(minion, profile, ProjAudioRole.Minion);
		Bind(impactOnly, profile, ProjAudioRole.ImpactOnly);
	}

	private static void Bind(string[] names, WeaponSoundProfile profile, ProjAudioRole role) {
		if (names == null)
			return;
		foreach (string name in names)
			Projs[name] = (profile, role);
	}
}
