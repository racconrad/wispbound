using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Pets;

namespace Wispbound.Content.NPCs.Guardians;

public class ForestGuardian : GuardianBase
{
	public override GuardianElement Element => GuardianElement.Forest;
	protected override int EssenceType => ModContent.ItemType<ForestWill>();
	protected override int PetType => ModContent.ItemType<GladeSeed>();

	protected override bool InHome(NPCSpawnInfo info) =>
		info.Player.ZoneOverworldHeight && !info.Player.ZoneCorrupt && !info.Player.ZoneCrimson
		// Noon to midnight.
		&& (Main.dayTime ? Main.time >= 27000 : Main.time <= 16200)
		&& Nearby(info, t => t.HasTile && t.TileType is TileID.LivingWood or TileID.LeafBlock);

	// Rooted: she settles low beside the player and barely moves, letting her leaves and seeds do the hunting.
	protected override Vector2 Stalk(Player target, float t) =>
		target.Center + new Vector2((NPC.Center.X < target.Center.X ? -1f : 1f) * 200f, -30f + MathF.Sin(t * 0.04f) * 12f);
	protected override float FightSpeed => 3f;

	protected override void Cast(int attack, Player target) {
		switch (attack) {
			case 0:
				Flock(8);
				break;
			case 1:
				Spawn(AttackKind.Whirl, target.Center + new Vector2(Main.rand.NextBool() ? 360f : -360f, 0f), Vector2.Zero);
				break;
			case 2:
				for (int i = -1; i <= 1; i++)
					Spawn(AttackKind.Seed, NPC.Center, new Vector2((target.Center.X - NPC.Center.X) * 0.014f + i * 2.5f, -4f));
				break;
			default:
				Flock(14);
				break;
		}
	}

	// A ring of leaves that circles her before it sweeps at the player.
	private void Flock(int count) {
		for (int i = 0; i < count; i++)
			Spawn(AttackKind.Leaf, NPC.Center + (i * MathHelper.TwoPi / count).ToRotationVector2() * 50f, Vector2.Zero, variant: 1);
	}
}
