using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Critters;

// A night thief of the forest: takes what lies on the ground and runs. Harmless, and gives everything back when caught.
public partial class Raccoon : ModNPC
{
	internal static readonly int[] Gifts = [ItemID.OldShoe, ItemID.TinCan, ItemID.FishingSeaweed, ItemID.Acorn, ItemID.Worm, ItemID.GoldCoin];

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = 6;
		NPCID.Sets.CountsAsCritter[Type] = true;
	}

	public override void SetDefaults() {
		NPC.width = 40;
		NPC.height = 26;
		// The game draws an NPC 4 px below its hitbox; the art already ends on the feet.
		DrawOffsetY = -4;
		NPC.lifeMax = 25;
		NPC.damage = 0;
		NPC.defense = 0;
		NPC.knockBackResist = 0.6f;
		NPC.aiStyle = -1;
		NPC.npcSlots = 0.3f;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath1;
		// A bug net catches it in its box, ready to follow you home.
		NPC.catchItem = ModContent.ItemType<Items.Pets.RaccoonPetItem>();
	}

	// It hands the loot back before going into the box.
	public override void OnCaughtBy(Player player, Item item, bool failed) {
		if (!failed && Server) DropHeld();
	}

	public override float SpawnChance(NPCSpawnInfo info) =>
		!Main.dayTime && info.Player.ZoneForest && info.Player.ZoneOverworldHeight && !NPC.AnyNPCs(Type) ? 0.05f : 0f;

	// Never leaves with someone's things.
	public override bool CheckActive() => held == 0;

	public override void OnKill() {
		DropHeld();
		if (Main.rand.NextBool(5)) Item.NewItem(NPC.GetSource_Death(), NPC.Hitbox, Main.rand.Next(Gifts));
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
		bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement($"Mods.Wispbound.Bestiary.{Name}"));

	public override void SendExtraAI(BinaryWriter writer) => writer.Write(held);

	public override void ReceiveExtraAI(BinaryReader reader) => held = reader.ReadInt32();

	// The loot rides on its head so everyone sees what it took.
	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (held <= 0) return;
		Main.instance.LoadItem(held);
		Texture2D item = TextureAssets.Item[held].Value;
		Rectangle frame = Main.itemAnimations[held]?.GetFrame(item) ?? item.Frame();
		Vector2 at = NPC.Top - screenPos + new Vector2(0f, NPC.gfxOffY - 6f);
		spriteBatch.Draw(item, at, frame, drawColor, 0f, frame.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
	}
}
