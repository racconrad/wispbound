using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Events;

namespace Wispbound.Common.VanillaEvents;

// The Martians fight as a machine army: the saucer boxes you in, officers shield the rest, guns do odd things.
public class MartianFoes : FoeMoves
{
	private const int Shield = 240;

	protected override bool Fighting => Main.invasionType == InvasionID.MartianMadness && Main.invasionSize > 0;

	protected override bool Knows(int type) => type is NPCID.MartianSaucerCore or NPCID.MartianOfficer or NPCID.RayGunner
		or NPCID.GigaZapper or NPCID.GrayGrunt or NPCID.MartianEngineer or NPCID.BrainScrambler or NPCID.MartianWalker;

	protected override int Damage(NPC npc) => 45;

	protected override float Sight => 1200f;

	protected override bool Begin(NPC npc, Player target) {
		Vector2 toward = Toward(npc.Center, target.Center);
		switch (npc.type) {
			case NPCID.MartianSaucerCore:
				// Bolts appear all around and close in; the way out is between two of them.
				for (int i = 0; i < 8; i++) {
					Vector2 out_ = (i * MathHelper.PiOver4).ToRotationVector2();
					Shot(npc, ProjectileID.MartianTurretBolt, target.Center + out_ * 260f, -out_ * 5f, 55);
				}
				Clock = 360;
				return true;
			case NPCID.MartianOfficer:
				Announce(npc, 30);
				foreach (NPC ally in Main.ActiveNPCs) {
					if (ally.Distance(npc.Center) > 400f || !ally.TryGetGlobalNPC(out MartianFoes crew)) continue;
					crew.Ward = Shield;
					ally.netUpdate = true;
				}
				Clock = 600;
				return true;
			case NPCID.RayGunner:
				Shot(npc, ProjectileID.RayGunnerLaser, npc.Center, toward * 9f, 30, Flight.Ricochet);
				Clock = 330;
				return true;
			case NPCID.GigaZapper:
				Shot(npc, ProjectileID.MartianTurretBolt, npc.Center, toward * 3f, 45, Flight.Big);
				Clock = 360;
				return true;
			case NPCID.GrayGrunt:
				for (int i = 0; i < 2; i++) Shot(npc, ProjectileID.BrainScramblerBolt, npc.Center, toward * 6f, 30, Flight.Wave);
				Clock = 360;
				return true;
			default:
				return false;
		}
	}

	protected override void Show(NPC npc) {
		if (Ward > 0 && !Main.dedServ && Ward % 8 == 0)
			Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2CircularEdge(npc.width * 0.8f, npc.height * 0.7f), DustID.Electric, Vector2.Zero).noGravity = true;
	}
}
