using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.GlobalNPCs.VanillaBosses;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.VanillaEvents;

// The blood moon: bites that keep bleeding, eyes that hatch from the dead and a whirlpool that drags you in.
public class BloodFoes : FoeMoves
{
	private const int Whirl = 180;

	protected override bool Fighting => Main.bloodMoon;

	protected override bool Knows(int type) => type is NPCID.BloodZombie or NPCID.Drippler or NPCID.BloodNautilus;

	protected override int Damage(NPC npc) => 20;

	protected override float Sight => 800f;

	protected override bool Begin(NPC npc, Player target) {
		if (npc.type != NPCID.BloodNautilus) return false;
		Announce(npc, 40, BossTell.Kind.Call);
		State = 40 + Whirl;
		npc.netUpdate = true;
		Clock = 600;
		return true;
	}

	// The pull is each player's own to feel, so every screen applies it to its player.
	protected override void Show(NPC npc) {
		if (npc.type != NPCID.BloodNautilus || State is <= 0 or > Whirl || Main.dedServ) return;
		Vector2 way = npc.Center - Main.LocalPlayer.Center;
		if (way.Length() < 700f && !Main.LocalPlayer.dead) Main.LocalPlayer.velocity += way.SafeNormalize(Vector2.Zero) * 0.3f;
		Vector2 rim = (State * 0.2f).ToRotationVector2() * (60f + State);
		Dust.NewDustPerfect(npc.Center + rim, DustID.Blood, -rim * 0.04f, 0, default, 2f).noGravity = true;
	}

	public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo) {
		if (npc.type == NPCID.BloodZombie) target.AddBuff(BuffID.Bleeding, 60 * 10);
	}

	public override void HitEffect(NPC npc, NPC.HitInfo hit) {
		if (npc.type != NPCID.Drippler || npc.life > 0 || !Main.bloodMoon || Main.netMode == NetmodeID.MultiplayerClient) return;
		for (int side = -1; side <= 1; side += 2) {
			int eye = NPC.NewNPC(npc.GetSource_Death(), (int)npc.Center.X + side * 20, (int)npc.Center.Y, NPCID.DemonEye);
			if (eye >= Main.maxNPCs) continue;
			Main.npc[eye].velocity = new Vector2(side * 4f, -3f);
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: eye);
		}
	}
}
