using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Events;

namespace Wispbound.Common.VanillaEvents;

// The Pumpkin Moon's three lords.
public class PumpkinFoes : FoeMoves
{
	protected override bool Fighting => Main.pumpkinMoon;

	protected override bool Knows(int type) => type is NPCID.MourningWood or NPCID.Pumpking or NPCID.HeadlessHorseman;

	protected override int Damage(NPC npc) => 55;

	protected override float Sight => 1200f;

	protected override bool Begin(NPC npc, Player target) {
		switch (npc.type) {
			case NPCID.MourningWood:
				// Burning splinters that take root and stay.
				for (int i = -2; i <= 1; i++)
					Shot(npc, ProjectileID.FlamingWood, npc.Center, Lob(npc.Center, target.Center + new Vector2(i * 130f + 65f, 0f), 60f), 30, Flight.Plant);
				Clock = 420;
				return true;
			case NPCID.Pumpking:
				for (int i = 0; i < 12; i++) {
					Vector2 way = (i * MathHelper.TwoPi / 12f).ToRotationVector2();
					Shot(npc, ProjectileID.FlamingScythe, npc.Center + way * 50f, way * 5f, 30 + i * 6);
				}
				Clock = 390;
				return true;
			case NPCID.HeadlessHorseman:
				// Lanterns light up around you and go off one after another.
				for (int i = 0; i < 5; i++)
					Shot(npc, ProjectileID.JackOLantern, target.Center + Main.rand.NextVector2CircularEdge(150f, 110f), Vector2.Zero, 45 + i * 16, Flight.Pop);
				Clock = 390;
				return true;
			default:
				return false;
		}
	}
}
