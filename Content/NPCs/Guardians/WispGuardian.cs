using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Items.Fae.Unseelie;
using Wispbound.Content.Items.Materials.Guardians;

namespace Wispbound.Content.NPCs.Guardians;

public class WispGuardian : SpecialGuardian
{
	public override GuardianElement Element => GuardianElement.Wisp;
	protected override int EssenceType => ModContent.ItemType<WillOWispCore>();
	protected override int AccessoryType => ModContent.ItemType<MarshLanternCharm>();

	protected override bool Condition(NPCSpawnInfo info) => info.Player.ZoneUnderworldHeight;

	// A will-o'-wisp keeps its distance: it drifts far ahead of the player and bobs, always just out of reach.
	protected override Vector2 Stalk(Player target, float t) =>
		target.Center + new Vector2(target.direction * 260f, -90f + MathF.Sin(t * 0.09f) * 40f);
	protected override float FightSpeed => 4.5f;

	protected override void Cast(int attack, Player target) {
		switch (attack) {
			case 0:
				Embers(6);
				break;
			case 1:
				for (int i = -1; i <= 1; i++)
					Spawn(AttackKind.Ember, NPC.Center, NPC.DirectionTo(target.Center).RotatedBy(i * 0.4f) * 6f);
				break;
			case 2:
				// Lure: wandering marsh-lights appear around the player instead of coming from her.
				for (int i = 0; i < 6; i++)
					Spawn(AttackKind.Ember, target.Center + (i * MathHelper.TwoPi / 6f).ToRotationVector2() * 280f, Vector2.Zero);
				break;
			default:
				Embers(10);
				break;
		}
	}

	private void Embers(int count) {
		for (int i = 0; i < count; i++)
			Spawn(AttackKind.Ember, NPC.Center, (i * MathHelper.TwoPi / count).ToRotationVector2() * 5f, variant: i + 1);
	}
}
