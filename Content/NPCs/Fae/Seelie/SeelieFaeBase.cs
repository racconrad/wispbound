using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Fae.Seelie;

public abstract partial class SeelieFaeBase : ModNPC
{
	protected abstract SeelieKind Kind { get; }
	protected abstract int BuffType { get; }
	protected abstract int CaughtItemType { get; }

	protected SeelieSpec Spec => SeelieCatalog.Get(Kind);

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = 4;
		Main.npcCatchable[Type] = true;
		NPCID.Sets.CountsAsCritter[Type] = true;
		NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;
		NPCID.Sets.CantTakeLunchMoney[Type] = true;
	}

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.FairyCritterPink);
		NPC.aiStyle = -1;
		AIType = 0;
		AnimationType = 0;
		NPC.width = 18;
		NPC.height = 18;
		NPC.noGravity = true;
		NPC.catchItem = CaughtItemType;
	}

	public override Color? GetAlpha(Color drawColor) =>
		Spec.IsKodama ? Color.Lerp(drawColor, Color.White, 0.55f) : Color.White;

	public override float SpawnChance(NPCSpawnInfo spawnInfo) => SeelieSpawn.Chance(Kind, spawnInfo);

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			SeelieSpawn.BiomeTag(Kind),
			new FlavorTextBestiaryInfoElement($"Mods.Wispbound.Bestiary.{Spec.NpcName}"),
		});
	}

	public override void FindFrame(int frameHeight) {
		int dir = NPC.direction == 0 ? 1 : NPC.direction;
		NPC.spriteDirection = -dir;
		// Frames differ in height per fairy: keep each one centred on its small hitbox.
		DrawOffsetY = (frameHeight - NPC.height) / 2 - 4;

		if (Spec.IsKodama) {
			UpdateKodamaFrame(frameHeight);
			return;
		}

		NPC.frameCounter += 1.0;
		if (NPC.frameCounter >= 5.0) {
			NPC.frameCounter = 0.0;
			NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * 4);
		}
	}

	private void UpdateKodamaFrame(int frameHeight) {
		int rattle = (int)NPC.localAI[1];
		if (rattle > 0) {
			int step = (rattle / 4) % 4;
			int idx = step switch { 1 => 1, 2 => 2, 3 => 3, _ => 0 };
			NPC.frame.Y = idx * frameHeight;
		}
		else {
			NPC.frame.Y = 0;
		}
	}
}
