using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Marble.Serpent;

public class MarbleSerpentBody : WormBody
{
	public override void SetStaticDefaults() {
		NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
		NPCID.Sets.RespawnEnemyID[Type] = ModContent.NPCType<MarbleSerpentHead>();
	}

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.DiggerBody);
		NPC.aiStyle = -1;
		// The width is also the spacing between segments: a little under one ring, so turns leave no gap.
		NPC.width = NPC.height = 26;
		NPC.damage = 40;
		NPC.defense = 30;
		NPC.HitSound = SoundID.Tink;
	}

	public override void Init() => MarbleSerpentHead.Shape(this);

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
		SerpentArt.Draw(NPC, spriteBatch, screenPos, drawColor, NPC.frame.Height / 2f);

	public override void HitEffect(NPC.HitInfo info) => SerpentArt.Crumble(NPC);
}

public class MarbleSerpentTail : WormTail
{
	public override void SetStaticDefaults() {
		NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
		NPCID.Sets.RespawnEnemyID[Type] = ModContent.NPCType<MarbleSerpentHead>();
	}

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.DiggerTail);
		NPC.aiStyle = -1;
		NPC.width = NPC.height = 26;
		NPC.damage = 35;
		NPC.defense = 36;
		NPC.HitSound = SoundID.Tink;
	}

	public override void Init() => MarbleSerpentHead.Shape(this);

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
		SerpentArt.Draw(NPC, spriteBatch, screenPos, drawColor, 14f);

	public override void HitEffect(NPC.HitInfo info) => SerpentArt.Crumble(NPC);
}
