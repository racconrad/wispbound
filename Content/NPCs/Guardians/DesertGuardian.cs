using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Pets;

namespace Wispbound.Content.NPCs.Guardians;

public class DesertGuardian : GuardianBase
{
	public override GuardianElement Element => GuardianElement.Desert;
	protected override int EssenceType => ModContent.ItemType<DesertWill>();
	protected override int PetType => ModContent.ItemType<OasisCinder>();

	protected override bool InHome(NPCSpawnInfo info) =>
		info.Player.ZoneDesert && info.Player.ZoneOverworldHeight && Main.dayTime && !Main.raining && !Sandstorm.Happening
		// An oasis: open water close by.
		&& Nearby(info, t => t.LiquidAmount > 0 && t.LiquidType == LiquidID.Water);

	// Dune skimmer: long fast sweeps from one side of the player to the other, low over the sand.
	protected override Vector2 Stalk(Player target, float t) =>
		target.Center + new Vector2(MathF.Sin(t * 0.035f + NPC.whoAmI) * 320f, -70f);
	protected override float FightSpeed => 8.5f;

	protected override void Cast(int attack, Player target) {
		switch (attack) {
			case 0:
				Serpent(AttackKind.SandSerpent, NPC.Center, new Vector2(Math.Sign(target.Center.X - NPC.Center.X) * 5f, -4f), 8);
				break;
			case 1:
				for (int i = 0; i < 5; i++) Spawn(AttackKind.Ember, NPC.Center, (i * MathHelper.TwoPi / 5f).ToRotationVector2() * 5f, variant: i + 1);
				break;
			case 2:
				for (int i = 1; i <= 2; i++) {
					Vector2 ring = ((i - 1) * MathHelper.Pi).ToRotationVector2();
					Spawn(AttackKind.Devil, target.Center + ring * new Vector2(360f, 180f), Vector2.Zero, variant: i);
				}
				break;
			default:
				for (int i = 0; i < 3; i++)
					Spawn(AttackKind.Mirage, target.Center + (i * MathHelper.TwoPi / 3f).ToRotationVector2() * 240f, Vector2.Zero, variant: i);
				break;
		}
	}
}
