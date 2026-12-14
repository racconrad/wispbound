using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Events;

namespace Wispbound.Common.VanillaEvents;

// One soldier of each pillar, after its element: solar heat, vortex gravity, nebula tricks, stardust that reforms.
public class PillarFoes : FoeMoves
{
	private const int Blaze = 240;
	private bool reformed;

	// These only exist while their pillar stands.
	protected override bool Fighting => true;

	protected override bool Knows(int type) => type is NPCID.SolarSpearman or NPCID.VortexRifleman or NPCID.NebulaBrain or NPCID.StardustSoldier;

	protected override int Damage(NPC npc) => 70;

	protected override bool Begin(NPC npc, Player target) {
		switch (npc.type) {
			case NPCID.SolarSpearman:
				Announce(npc, 30);
				State = Blaze;
				npc.netUpdate = true;
				Clock = 600;
				return true;
			case NPCID.VortexRifleman:
				Shot(npc, ProjectileID.VortexAcid, npc.Center, Toward(npc.Center, target.Center) * 9f, 40, Flight.Warp);
				Clock = 390;
				return true;
			case NPCID.NebulaBrain: {
				// The shot comes from the far side of you.
				Vector2 mirrored = target.Center * 2f - npc.Center;
				Shot(npc, ProjectileID.NebulaLaser, mirrored, Toward(mirrored, target.Center) * 8f, 50);
				Clock = 330;
				return true;
			}
			default:
				return false;
		}
	}

	protected override void Show(NPC npc) {
		if (npc.type != NPCID.SolarSpearman || State <= 0 || Main.dedServ) return;
		Vector2 rim = Main.rand.NextVector2CircularEdge(100f, 100f);
		Dust.NewDustPerfect(npc.Center + rim, DustID.SolarFlare, -rim * 0.02f, 0, default, 1.6f).noGravity = true;
		if (!Main.LocalPlayer.dead && npc.Distance(Main.LocalPlayer.Center) < 110f) Main.LocalPlayer.AddBuff(BuffID.OnFire3, 60);
	}

	public override bool CheckDead(NPC npc) {
		if (npc.type != NPCID.StardustSoldier || reformed) return true;
		reformed = true;
		npc.life = npc.lifeMax * 2 / 5;
		npc.netUpdate = true;
		Vanish(npc, 30);
		return false;
	}
}
