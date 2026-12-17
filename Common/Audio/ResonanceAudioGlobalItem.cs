using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Common.Audio;

public sealed class ResonanceAudioGlobalItem : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
		entity.ModItem?.Mod is Wispbound && (entity.ModItem is IMarkSource || WeaponAudioTable.TryGetItem(entity, out _));

	public override void SetDefaults(Item entity) {
		if (WeaponAudioTable.TryGetItem(entity, out WeaponSoundProfile profile) && profile.Use is SoundStyle use)
			entity.UseSound = use;
	}

	public override void UseAnimation(Item item, Player player) {
		if (Main.dedServ || ItemID.Sets.SkipsInitialUseSound[item.type])
			return;
		if (!WeaponAudioTable.TryGetItem(item, out WeaponSoundProfile profile)) {
			if (item.UseSound is SoundStyle style)
				WeaponAudio.PlayExtras(style, player.Center);
			return;
		}

		if (item.UseSound is SoundStyle current) {
			AudioLayers.PlayExtras(current, player.Center);
			if (profile.Use is SoundStyle expected && current.Identifier == expected.Identifier)
				WeaponAudio.PlayQuietMarkUse(item, player.Center);
			else if ((player.altFunctionUse == 2 ? profile.Special : profile.Use) is SoundStyle swapped)
				AudioLayers.Play(swapped, player.Center);
		}
		else if (profile.Use is SoundStyle fallbackUse) {
			AudioLayers.Play(fallbackUse, player.Center);
			WeaponAudio.PlayQuietMarkUse(item, player.Center);
		}

		if (player.altFunctionUse == 2 && item.ModItem?.Name == "KamaitachiSickle" && profile.Special is SoundStyle dashCue)
			AudioLayers.Play(dashCue, player.Center);
		if (player.whoAmI == Main.myPlayer && item.ModItem?.Name == "GroundCoil")
			player.GetModPlayer<WeaponAudioPlayer>().ResetGroundCoilCharge();
	}

	public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		if (Main.dedServ || !WeaponAudioTable.TryGetItem(item, out WeaponSoundProfile profile))
			return;
		if (profile.Impact is SoundStyle impact)
			AudioLayers.Play(impact, target.Center);
		if (hit.Crit && profile.CritSpecial && profile.Special is SoundStyle critCue)
			AudioLayers.Play(critCue, target.Center);
	}
}

public sealed class WeaponAudioPlayer : ModPlayer
{
	private float groundCoilCharge;
	private int groundCoilTier;

	public void ResetGroundCoilCharge() {
		groundCoilCharge = 0f;
		groundCoilTier = 0;
	}

	public override void UpdateDead() => ResetGroundCoilCharge();

	public override void PostUpdate() {
		if (Main.dedServ || Main.myPlayer != Player.whoAmI)
			return;
		if (Player.HeldItem?.ModItem?.Name != "GroundCoil" || Player.dead) {
			ResetGroundCoilCharge();
			return;
		}

		float moved = Math.Abs(Player.position.X - Player.oldPosition.X);
		bool running = moved > 1f && moved < 32f;
		groundCoilCharge = Math.Clamp(groundCoilCharge + (running ? moved / 900f : -1f / 180f), 0f, 1f);
		int tier = groundCoilCharge >= 0.98f ? 2 : groundCoilCharge >= 0.5f ? 1 : 0;
		if (tier > groundCoilTier && WeaponAudioTable.TryGetItem(Player.HeldItem, out var profile) && profile.Special is SoundStyle cue) {
			AudioLayers.Play(cue with { Pitch = tier == 2 ? cue.Pitch + 0.25f : cue.Pitch }, Player.Center);
		}
		groundCoilTier = tier;
	}
}
