using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;
using Wispbound.Content.Items.Accessories;
using Wispbound.Content.Items.Materials.Guardians;

namespace Wispbound.Content.NPCs.Guardians;

public partial class StormGuardian : SpecialGuardian
{
	public override GuardianElement Element => GuardianElement.Storm;
	protected override int EssenceType => ModContent.ItemType<StormCore>();
	protected override int AccessoryType => ModContent.ItemType<StormEye>();

	// The storm guardian also keeps watch over the sky temple.
	protected override bool Condition(NPCSpawnInfo info) =>
		(info.Player.ZoneOverworldHeight && info.Player.ZoneRain)
		|| (IriySystem.GuardCooldown == 0 && IriySystem.IsNearTemple(info.Player.Center, 40));

	public override void OnSpawn(Terraria.DataStructures.IEntitySource source) {
		if (IriySystem.IsNearTemple(NPC.Center, 40)) IriySystem.GuardCooldown = 60 * 60;
	}

	// Erratic: every 40 ticks she snaps to a new point around the player, like lightning picking a path.
	protected override Vector2 Stalk(Player target, float t) =>
		target.Center + ((int)(t / 40f) * 2.4f + NPC.whoAmI).ToRotationVector2() * 210f;
	protected override float FightSpeed => 11f;

	protected override void Cast(int attack, Player target) {
		switch (attack) {
			case 0:
				Bolts(target);
				break;
			case 1:
				for (int i = -2; i <= 2; i++)
					Spawn(AttackKind.ReturnSpark, NPC.Center, NPC.DirectionTo(target.Center).RotatedBy(i * 0.22f) * 10f);
				break;
			case 2:
				Serpent(AttackKind.HolySerpent, NPC.Center, NPC.DirectionTo(target.Center) * 9f, 10);
				break;
			default:
				Bolts(target);
				for (int i = 0; i < 14; i++)
					Spawn(AttackKind.ReturnSpark, NPC.Center, (i * MathHelper.TwoPi / 14f).ToRotationVector2() * 8f);
				break;
		}
	}

	// A row of bolts falling from above the player.
	private void Bolts(Player target) {
		for (int i = -3; i <= 3; i++)
			Spawn(AttackKind.LightFeather, target.Center + new Vector2(i * 95f + Main.rand.NextFloat(-25f, 25f), -420f), Vector2.Zero);
	}
}
