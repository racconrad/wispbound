using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Weapons;

namespace Wispbound.Common.Vfx.Weapons;

// Extra life for the Lanternist weapons: they smoulder while held, flare on use and burst on hit.
public sealed class LanternistItemFx : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override bool AppliesToEntity(Item item, bool lateInstantiation) =>
		lateInstantiation && item.ModItem is MoonhoundBlade or WhisperBow or WispLanternStaff or LanternDisc;

	public override void HoldItem(Item item, Player player) {
		if (player.invis) return;
		Lighting.AddLight(player.MountedCenter, 0.12f, 0.3f, 0.35f);
		if (!Main.rand.NextBool(7)) return;
		Vector2 hand = player.MountedCenter + new Vector2(12f * player.direction + Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-6f, 10f));
		VfxArt.SpawnDust(hand, new Vector2(0f, -0.8f), DustID.TintableDustLighted, Main.rand.NextBool(3) ? GhostFire.Violet : GhostFire.Teal, 1f);
	}

	public override void UseAnimation(Item item, Player player) {
		if (item.ModItem is WispLanternStaff) {
			// the minion appears at the cursor, which only its owner knows
			if (player.whoAmI != Main.myPlayer) return;
			GhostFire.Ring(Main.MouseWorld);
			GhostFire.Burst(Main.MouseWorld);
		}
		else if (item.ModItem is not MoonhoundBlade) {
			GhostFire.Ring(player.MountedCenter + new Vector2(20f * player.direction, 0f));
		}
	}

	public override void MeleeEffects(Item item, Player player, Rectangle hitbox) {
		if (Main.GameUpdateCount % 3 == 0)
			GhostFire.Flame(Main.rand.NextVector2FromRectangle(hitbox), new Vector2(player.direction, -0.5f), Main.rand.NextBool(4));
	}

	public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
		GhostFire.Burst(target.Center);
}
