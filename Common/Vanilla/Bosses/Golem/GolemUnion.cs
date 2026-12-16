using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Systems.Temple;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.VanillaBoss;
using Wispbound.Common.Config;

namespace Wispbound.Common.Vanilla.Bosses.Golem;

/// <summary>Now and then the free head returns to the body and the two bring the sanctum down together.</summary>
public sealed class GolemUnion : GlobalNPC
{
	private const int Every = 1500, Gather = 90, Charge = 180, Damage = 40;
	// Kept on the body; both sides count it and the server corrects the clients.
	private int clock;

	public override bool InstancePerEntity => true;

	public override bool IsLoadingEnabled(Mod mod) => !BossPatternNPC.Overhauled;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => npc.type is NPCID.Golem or NPCID.GolemHeadFree;

	private static bool Joining(NPC body) => body.GetGlobalNPC<GolemUnion>().clock >= Every;

	private static Vector2 Neck(NPC body) => body.Center + new Vector2(0f, -body.height * 0.5f - 20f);

	public override bool PreAI(NPC npc) {
		NPC body = GolemPhases.Body;
		if (body == null || !GolemPhases.HeadFree || !WispboundWorldConfig.Now.BossAttacks)
			return true;
		if (npc.type == NPCID.GolemHeadFree) {
			if (!Joining(body))
				return true;
			npc.velocity = Vector2.Zero;
			npc.Center = Vector2.Lerp(npc.Center, Neck(body), body.GetGlobalNPC<GolemUnion>().clock < Every + Gather ? 0.07f : 0.4f);
			return false;
		}
		clock++;
		if (clock == Every || clock == Every + Gather)
			npc.netUpdate = true;
		if (clock >= Every + Gather + Charge) {
			Unleash(npc);
			clock = 0;
			npc.netUpdate = true;
		}
		if (!Joining(npc))
			return true;
		npc.velocity.X = 0f;
		if (clock > Every + Gather)
			Gathering(npc, (clock - Every - Gather) / (float)Charge);
		return false;
	}

	// Embers drawn into the chest, faster as the blow comes.
	private static void Gathering(NPC body, float progress) {
		if (Main.dedServ)
			return;
		for (int i = 0; i < 1 + (int)(progress * 6f); i++) {
			Vector2 from = body.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(160f, 320f);
			Dust ember = Dust.NewDustPerfect(from, DustID.GoldFlame, (body.Center - from) / 26f, 0, default, 1.4f + progress);
			ember.noGravity = true;
		}
	}

	// Two rings of light, the roof coming down, and no platform left standing.
	private static void Unleash(NPC body) {
		SoundEngine.PlaySound(SoundID.Item122, body.Center);
		if (!Main.dedServ) {
			ImpactVfx.Drama(body.Center, new Color(255, 180, 50), 1.4f);
			VfxShake.BossIntro(body.Center);
		}
		if (Main.netMode == NetmodeID.MultiplayerClient)
			return;
		SanctumPlatforms.Break();
		for (int i = 0; i < 24; i++) {
			Vector2 way = (i * MathHelper.TwoPi / 24f).ToRotationVector2();
			BossPatternNPC.Shot(body, ProjectileID.EyeBeam, body.Center, way * (i % 2 == 0 ? 8f : 5f), Damage);
		}
		for (int i = 0; i < 14; i++) {
			float x = body.Center.X + Main.rand.NextFloat(-700f, 700f);
			BossPatternNPC.Shot(body, ModContent.ProjectileType<TempleRubble>(), new Vector2(x, TempleRubble.Roof(x, body.Center.Y)),
				Vector2.Zero, Damage, BossPatternNPC.Ground(new Vector2(x, body.Center.Y)).Y, Main.rand.Next(30, 100));
		}
	}

	public override void SendExtraAI(NPC npc, BitWriter bits, BinaryWriter writer) => writer.Write((short)clock);

	public override void ReceiveExtraAI(NPC npc, BitReader bits, BinaryReader reader) => clock = reader.ReadInt16();
}
