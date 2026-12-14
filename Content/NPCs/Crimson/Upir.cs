using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Crimson;

namespace Wispbound.Content.NPCs.Crimson;

public class Upir : ModNPC
{
	private int diveTimer;
	private int cooldown = 110;
	private int swoopDir = 1;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.VampireBat];

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.VampireBat);
		AIType = NPCID.VampireBat;
		AnimationType = NPCID.VampireBat;
		NPC.lifeMax = 96;
		NPC.defense = 9;
		NPC.damage = 25;
		NPC.value = Item.buyPrice(silver: 2);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
		!spawnInfo.PlayerSafe && !spawnInfo.Invasion && spawnInfo.Player.ZoneCrimson ? 0.10f : 0f;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
		entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheCrimson);
		entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.Upir"));
	}

	public override bool PreAI() {
		if (diveTimer > 0)
			return false;
		if (Main.netMode != NetmodeID.MultiplayerClient)
			TryStartDive();
		return diveTimer == 0;
	}

	public override void PostAI() {
		if (diveTimer == 0)
			return;
		if (diveTimer <= 38) {
			// 0.63 s hover telegraph drawing crimson motes inward.
			NPC.velocity *= 0.85f;
			if (!Main.dedServ && diveTimer % 6 == 1) {
				if (diveTimer == 1)
					SoundEngine.PlaySound(SoundID.NPCHit1 with { Pitch = 0.4f }, NPC.Center);
				for (int i = 0; i < 4; i++)
					Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2CircularEdge(24f, 24f), DustID.Blood, Vector2.Zero);
			}
			diveTimer++;
			return;
		}
		int phase = diveTimer - 38;
		// Steep U-shaped dive swoop dropping 3 crimson droplets along the arc.
		float arcY = phase < 18 ? 6.5f : -5.5f;
		NPC.velocity = new Vector2(swoopDir * 7.5f, arcY);
		NPC.spriteDirection = swoopDir;
		if (Main.netMode != NetmodeID.MultiplayerClient && phase is 10 or 18 or 26)
			Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
				ModContent.ProjectileType<UpirBloodDrop>(), 11, 1f, Main.myPlayer);
		if (++diveTimer > 74) {
			diveTimer = 0;
			cooldown = 200;
			if (Main.netMode != NetmodeID.MultiplayerClient)
				NPC.netUpdate = true;
		}
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) {
		if (diveTimer > 38 && NPC.life < NPC.lifeMax) {
			NPC.life = System.Math.Min(NPC.lifeMax, NPC.life + 15);
			NPC.HealEffect(15);
		}
	}

	private void TryStartDive() {
		if (cooldown > 0) {
			cooldown--;
			return;
		}
		NPC.TargetClosest();
		if (!NPC.HasValidTarget)
			return;
		Player p = Main.player[NPC.target];
		if (NPC.DistanceSQ(p.Center) > 340f * 340f)
			return;
		swoopDir = p.Center.X >= NPC.Center.X ? 1 : -1;
		diveTimer = 1;
		NPC.netUpdate = true;
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write((byte)diveTimer);
		writer.Write((sbyte)swoopDir);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		diveTimer = reader.ReadByte();
		swoopDir = reader.ReadSByte();
	}
}
