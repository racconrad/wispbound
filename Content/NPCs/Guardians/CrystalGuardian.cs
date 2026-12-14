using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Items.Fae.Unseelie;
using Wispbound.Content.Items.Materials.Guardians;

namespace Wispbound.Content.NPCs.Guardians;

// While she fights, HushDarknessSystem closes the light in around nearby players.
public class CrystalGuardian : SpecialGuardian
{
	public override GuardianElement Element => GuardianElement.Crystal;
	protected override int EssenceType => ModContent.ItemType<CrystalCore>();
	protected override int AccessoryType => ModContent.ItemType<HushBell>();

	// Only in a cavern open enough for the fight: no solid tile in a 21 x 14 area above the spawn point.
	protected override bool Condition(NPCSpawnInfo info) =>
		info.Player.ZoneRockLayerHeight && !info.Player.ZoneDungeon
		&& !Collision.SolidTiles(info.SpawnTileX - 10, info.SpawnTileX + 10, info.SpawnTileY - 14, info.SpawnTileY - 1);

	// Crystal holds still in the air and turns slowly around the player, like a prism on a string.
	protected override Vector2 Stalk(Player target, float t) => target.Center + (t * 0.012f).ToRotationVector2() * 240f;
	protected override float FightSpeed => 3.5f;

	protected override void Cast(int attack, Player target) {
		switch (attack) {
			case 0:
				Ring(12);
				break;
			case 1:
				for (int i = 0; i < 7; i++)
					Spawn(AttackKind.LightMote, target.Center + (i * MathHelper.TwoPi / 7f).ToRotationVector2() * 260f, Vector2.Zero);
				break;
			case 2:
				Rain(target);
				break;
			default:
				Ring(18);
				Rain(target);
				break;
		}
	}

	private void Ring(int count) {
		for (int i = 0; i < count; i++)
			Spawn(AttackKind.ReturnSpark, NPC.Center, (i * MathHelper.TwoPi / count).ToRotationVector2() * 7f);
	}

	private void Rain(Player target) {
		for (int i = -2; i <= 2; i++)
			Spawn(AttackKind.LightFeather, target.Center + new Vector2(i * 80f, -260f), Vector2.Zero);
	}
}
