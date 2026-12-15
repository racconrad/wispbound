using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Menace;

namespace Wispbound.Content.NPCs.Menace;

// Something that follows one player. It is heard for a while before it is seen, and can be left behind.
public class Stalker : ModNPC
{
	private const int Heard = 600, Hunt = 5400;
	private const float Lost = 1900f;

	// The game's own wraith, darkened, until it has art of its own.
	public override string Texture => "Terraria/Images/NPC_" + NPCID.Wraith;

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.Wraith];
		NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
	}

	public override void SetDefaults() {
		(int life, int damage, int defense) = NPC.downedPlantBoss ? (1600, 70, 22) : Main.hardMode ? (700, 45, 16) : (160, 20, 6);
		NPC.width = 24;
		NPC.height = 44;
		NPC.lifeMax = life;
		NPC.damage = damage;
		NPC.defense = defense;
		NPC.knockBackResist = 0.15f;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.aiStyle = -1;
		NPC.value = life * 12;
		NPC.alpha = 255;
		NPC.HitSound = SoundID.NPCHit54;
		NPC.DeathSound = SoundID.NPCDeath52;
	}

	public override bool CheckActive() => false;

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) => NPC.ai[0] > Heard;

	public override Color? GetAlpha(Color drawColor) => new Color(90, 50, 130) * NPC.Opacity;

	public override void AI() {
		NPC.ai[0]++;
		// Nothing can touch or chase what is only being heard. It keeps the player it was born for.
		NPC.dontTakeDamage = NPC.ai[0] <= Heard;
		Player target = Main.player[NPC.target];
		if (Main.netMode != NetmodeID.MultiplayerClient && (NPC.ai[0] > Heard + Hunt || !Common.Menace.Menace.At(target)
			|| NPC.Distance(target.Center) > Lost)) {
			Fade();
			return;
		}
		NPC.direction = NPC.spriteDirection = target.Center.X < NPC.Center.X ? -1 : 1;
		if (NPC.ai[0] <= Heard) {
			Lurk(target);
			return;
		}
		NPC.alpha = System.Math.Max(60, NPC.alpha - 5);
		Vector2 want = NPC.DirectionTo(target.Center) * (Main.masterMode ? 3.6f : 3f);
		NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.04f);
		if (!Main.dedServ && Main.rand.NextBool(4))
			Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(14f, 24f), DustID.Shadowflame, -NPC.velocity * 0.2f, 120).noGravity = true;
	}

	// Keeps its distance, just out of sight, and lets itself be heard.
	private void Lurk(Player target) {
		Vector2 perch = target.Center + new Vector2((NPC.Center.X < target.Center.X ? -1 : 1) * 640f, -80f);
		NPC.velocity = (perch - NPC.Center) * 0.02f;
		if (!Main.dedServ && NPC.ai[0] % 150 == 1)
			SoundEngine.PlaySound(SoundID.Zombie53 with { Volume = 0.3f + NPC.ai[0] / Heard * 0.5f, Pitch = -0.7f }, NPC.Center);
	}

	private void Fade() {
		for (int i = 0; i < 20; i++) Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame);
		NPC.active = false;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
	}

	public override void FindFrame(int frameHeight) =>
		NPC.frame.Y = (int)(Main.GameUpdateCount / 8 % Main.npcFrameCount[Type]) * frameHeight;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
		bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.Stalker"));
}
