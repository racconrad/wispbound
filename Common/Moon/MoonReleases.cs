using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Common.Moon;

// What each moon does when its tide is let go. Runs on the wielder's own client.
internal static class MoonReleases
{
	private const float Sight = 1200f, DashSpeed = 18f;
	private const int DrowsyTicks = 360, SigilFloor = 400;

	public static void TryRelease(Player player) {
		MoonPowers powers = player.GetModPlayer<MoonPowers>();
		// A press that cannot release anything does nothing.
		if (player.dead || powers.Cooldown > 0 || MoonTide.Full(player) is not { } weapon) return;
		MoonBlessing blessing = weapon.GetGlobalItem<MoonBlessing>();
		MoonStyle style = MoonStyles.Of(weapon);
		// On another mod's weapon every moon is the same plain surge of damage.
		Blessing kind = style == MoonStyle.Foreign ? Blessing.Edge : blessing.Kind;
		Vector2 at = player.Center, from = player.Center;
		// A moon that has nothing to act on keeps its tide.
		switch (kind) {
			case Blessing.Fullness:
				if (!MoonStrikes.Release(player, style, powers.Recent() * (powers.Sigil ? 100 : 75) / 100, out at)) return;
				break;
			case Blessing.Reverie:
				if (!Lull(player)) return;
				powers.Start(kind, style);
				break;
			case Blessing.Echo:
				if (!Rewind(player, powers, out from)) return;
				break;
			case Blessing.Impulse:
				powers.Dash((Main.MouseWorld - player.Center).SafeNormalize(new Vector2(player.direction, 0f)) * DashSpeed, style);
				player.RefreshMovementAbilities();
				player.wingTime = player.wingTimeMax;
				break;
			case Blessing.Harvest:
				if (style == MoonStyle.Magic) {
					player.ManaEffect(player.statManaMax2 - player.statMana);
					player.statMana = player.statManaMax2;
				}
				powers.Start(kind, style);
				break;
			default:
				powers.Start(kind, style);
				break;
		}
		blessing.Tide = 0f;
		powers.Cooldown = MoonPowers.Gap;
		if (powers.Sigil) Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, Vector2.Zero,
			ModContent.ProjectileType<MoonSigilBurstProj>(), Math.Max(SigilFloor, powers.Recent() * 40 / 100), 6f, player.whoAmI,
			kind == Blessing.Impulse ? 1f : 0f, (int)kind);
		// The pillar is the magic shape of Plenitude; the other shapes are their own sight.
		if (kind != Blessing.Fullness || style == MoonStyle.Magic)
			Projectile.NewProjectile(player.GetSource_FromThis(), at, Vector2.Zero, ModContent.ProjectileType<MoonAuraProj>(),
				0, 0f, player.whoAmI, (int)kind, from.X, from.Y);
		SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.4f + (int)blessing.Kind * 0.1f }, player.Center);
		CombatText.NewText(player.getRect(), MoonTide.Tint(blessing.Kind), MoonBlessing.Name(blessing.Kind), true);
	}

	// Bosses grow drowsy and take more; lesser enemies lose their way.
	private static bool Lull(Player player) {
		bool any = false;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (!npc.CanBeChasedBy() || npc.Distance(player.Center) > Sight) continue;
			bool boss = npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type];
			npc.AddBuff(boss ? ModContent.BuffType<MoonDrowsyBuff>() : BuffID.Confused, DrowsyTicks);
			any = true;
		}
		return any;
	}

	private static bool Rewind(Player player, MoonPowers powers, out Vector2 from) {
		from = player.Center;
		if (!powers.Remember(out Vector2 position, out int life) || Collision.SolidCollision(position, player.width, player.height))
			return false;
		player.position = position;
		player.velocity = Vector2.Zero;
		player.fallStart = (int)(position.Y / 16f);
		// Standing still after the jump would otherwise leave the others seeing the old spot.
		if (Main.netMode == NetmodeID.MultiplayerClient) NetMessage.SendData(MessageID.PlayerControls, number: player.whoAmI);
		if (life > player.statLife) player.Heal(Math.Min(life, player.statLifeMax2) - player.statLife);
		return true;
	}
}
