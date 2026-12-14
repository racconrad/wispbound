using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.Jungle;

namespace Wispbound.Content.NPCs.Jungle;

public class JungleKodama : ModNPC
{
	private int blinkTimer;
	private int cooldown = 90;
	private Vector2 treeTarget;

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.ZombieMushroom];

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.ZombieMushroom);
		AIType = NPCID.ZombieMushroom;
		AnimationType = NPCID.ZombieMushroom;
		NPC.lifeMax = 95;
		NPC.defense = 10;
		NPC.damage = 24;
		NPC.value = Item.buyPrice(silver: 2);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
		!spawnInfo.PlayerSafe && !spawnInfo.Invasion && spawnInfo.Player.ZoneJungle ? 0.10f : 0f;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
		entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Jungle);
		entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.Kodama"));
	}

	public override bool PreAI() {
		if (blinkTimer > 0)
			return false;
		if (Main.netMode != NetmodeID.MultiplayerClient)
			TryStartTreeBlink();
		return blinkTimer == 0;
	}

	public override void PostAI() {
		if (blinkTimer == 0)
			return;
		NPC.velocity.X *= 0.8f;
		if (!Main.dedServ && blinkTimer % 8 == 1) {
			SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.7f, Volume = 0.4f }, NPC.Center);
			for (int i = 0; i < 4; i++) {
				VfxArt.SpawnDust(NPC.Center, Main.rand.NextVector2Circular(2f, 2f), DustID.TintableDustLighted, VfxPalette.For(this), 1f, ambient: false);
				VfxArt.SpawnDust(treeTarget, Main.rand.NextVector2Circular(2.4f, 2.4f), DustID.TintableDustLighted, VfxPalette.For(this), 1f, ambient: false);
			}
		}
		if (++blinkTimer <= 42)
			return;
		if (Main.netMode != NetmodeID.MultiplayerClient) {
			NPC.Center = treeTarget;
			NPC.velocity = Vector2.Zero;
			if (NPC.HasValidTarget) {
				Vector2 dir = (Main.player[NPC.target].Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, dir * 5.8f,
					ModContent.ProjectileType<KodamaHostilePulse>(), 12, 1f, Main.myPlayer);
			}
			cooldown = 190;
			NPC.netUpdate = true;
		}
		blinkTimer = 0;
	}

	private void TryStartTreeBlink() {
		if (cooldown > 0) {
			cooldown--;
			return;
		}
		NPC.TargetClosest();
		if (!NPC.HasValidTarget)
			return;
		Player p = Main.player[NPC.target];
		if (NPC.DistanceSQ(p.Center) > 360f * 360f)
			return;
		if (!JungleStatusNPC.FindTreeNode(p.Center, 16, out treeTarget))
			treeTarget = p.Center + new Vector2(p.Center.X > NPC.Center.X ? -96f : 96f, -32f);
		blinkTimer = 1;
		NPC.netUpdate = true;
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write((byte)blinkTimer);
		writer.WriteVector2(treeTarget);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		blinkTimer = reader.ReadByte();
		treeTarget = reader.ReadVector2();
	}
}
