using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Corruption;

namespace Wispbound.Content.NPCs.Corruption;

public class Likho : ModNPC
{
	private int glareTimer;
	private int cooldown = 100;
	private Vector2 aimDir;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.Wraith];

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.Wraith);
		AIType = NPCID.Wraith;
		AnimationType = NPCID.Wraith;
		NPC.lifeMax = 92;
		NPC.defense = 10;
		NPC.damage = 26;
		NPC.value = Item.buyPrice(silver: 2);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
		!spawnInfo.PlayerSafe && !spawnInfo.Invasion && spawnInfo.Player.ZoneCorrupt ? 0.10f : 0f;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
		entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheCorruption);
		entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.Likho"));
	}

	public override bool PreAI() {
		if (glareTimer > 0)
			return false;
		if (Main.netMode != NetmodeID.MultiplayerClient)
			TryStartGlare();
		return glareTimer == 0;
	}

	public override void PostAI() {
		if (glareTimer == 0)
			return;
		NPC.velocity *= 0.85f;
		if (!Main.dedServ && glareTimer % 6 == 1) {
			if (glareTimer == 1)
				SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
			for (int i = 0; i < 4; i++) {
				Dust d = Dust.NewDustPerfect(NPC.Center - new Vector2(0, 8), DustID.CursedTorch, Main.rand.NextVector2Circular(2.2f, 2.2f));
				d.noGravity = true;
			}
		}
		if (++glareTimer <= 40)
			return;
		if (Main.netMode != NetmodeID.MultiplayerClient) {
			Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center - new Vector2(0, 8), aimDir * 5.6f,
				ModContent.ProjectileType<LikhoGlanceBolt>(), 12, 1f, Main.myPlayer);
			cooldown = 200;
			NPC.netUpdate = true;
		}
		glareTimer = 0;
	}

	private void TryStartGlare() {
		if (cooldown > 0) {
			cooldown--;
			return;
		}
		NPC.TargetClosest();
		if (!NPC.HasValidTarget)
			return;
		Player p = Main.player[NPC.target];
		if (NPC.DistanceSQ(p.Center) > 340f * 340f || !Collision.CanHitLine(NPC.position, NPC.width, NPC.height, p.position, p.width, p.height))
			return;
		aimDir = (p.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
		glareTimer = 1;
		NPC.netUpdate = true;
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write((byte)glareTimer);
		writer.WriteVector2(aimDir);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		glareTimer = reader.ReadByte();
		aimDir = reader.ReadVector2();
	}
}
