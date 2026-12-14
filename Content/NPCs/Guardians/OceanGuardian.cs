using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Pets;

namespace Wispbound.Content.NPCs.Guardians;

public class OceanGuardian : GuardianBase
{
	public override GuardianElement Element => GuardianElement.Ocean;
	protected override int EssenceType => ModContent.ItemType<OceanWill>();
	protected override int PetType => ModContent.ItemType<TidePearl>();

	protected override bool InHome(NPCSpawnInfo info) =>
		info.Player.ZoneBeach
		// Midnight to dawn.
		&& !Main.dayTime && Main.time > 16200;

	// Tidal: she rides a slow figure-eight above the player, like a swell rising and falling.
	protected override Vector2 Stalk(Player target, float t) =>
		target.Center + new Vector2(MathF.Sin(t * 0.025f) * 230f, MathF.Sin(t * 0.05f) * 80f - 120f);
	protected override float FightSpeed => 5f;

	protected override void Cast(int attack, Player target) {
		switch (attack) {
			case 0:
				for (int i = -2; i <= 2; i++) Spawn(AttackKind.Jelly, NPC.Center, new Vector2(i * 2.5f, -3f));
				break;
			case 1:
				for (int i = 0; i < 6; i++)
					Spawn(AttackKind.Bubble, target.Center + Main.rand.NextVector2CircularEdge(260f, 200f), Main.rand.NextVector2Circular(1f, 1f));
				break;
			case 2:
				// A tide of bubbles rising under the player.
				for (int i = -3; i <= 3; i++)
					Spawn(AttackKind.Bubble, target.Center + new Vector2(i * 90f, 280f + Math.Abs(i) * 30f), new Vector2(0f, -2f), variant: 2);
				break;
			default:
				// Whirlpool: a ring of bubbles around the player, drifting sideways as it closes in.
				for (int i = 0; i < 10; i++) {
					Vector2 dir = (i * MathHelper.TwoPi / 10f).ToRotationVector2();
					Spawn(AttackKind.Bubble, target.Center + dir * 300f, dir.RotatedBy(MathHelper.PiOver2) * 2f);
				}
				break;
		}
	}
}
