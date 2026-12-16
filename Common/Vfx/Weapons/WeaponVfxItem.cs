using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Swords;

namespace Wispbound.Common.Vfx.Weapons;

public sealed class WeaponVfxItem : GlobalItem
{
	private const int CastGapTicks = 10;
	private static readonly ulong[] LastCast = new ulong[Main.maxPlayers + 1];

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	// Swung swords show their own sprite trailing instead of shedding particles.
	private static bool Trailed(Item item) => WispboundWorldConfig.Now.Swords && SwordRules.IsSword(item);

	public override void UseAnimation(Item item, Player player) {
		// Rapid-fire weapons would otherwise bury the player in their own muzzle effect.
		// Unsigned difference: still correct after the update counter restarts in a new world.
		if (Trailed(item) || WeaponLooks.For(item) is not { } look || Main.GameUpdateCount - LastCast[player.whoAmI] < CastGapTicks) return;
		LastCast[player.whoAmI] = Main.GameUpdateCount;
		Vector2 aim = player.whoAmI == Main.myPlayer
			? (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX)
			: Vector2.UnitX * player.direction;
		WeaponVfx.Use(look, player, aim);
	}

	public override void MeleeEffects(Item item, Player player, Rectangle hitbox) {
		if (!Trailed(item) && Main.GameUpdateCount % 4 == 0 && WeaponLooks.For(item) is { } look)
			WeaponVfx.Shed(look, Main.rand.NextVector2FromRectangle(hitbox), Vector2.UnitX * player.direction);
	}

	public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		if (WeaponLooks.For(item) is { } look)
			WeaponVfx.Impact(look, Vector2.Clamp(player.MountedCenter, target.TopLeft, target.BottomRight));
	}
}
