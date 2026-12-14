using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Town;

// A secret: when the priestess and the Dryad live side by side they cheer up and each leaves the other a little keeper,
// a moon for the Dryad and a woodland fairy for the priestess, while swearing they do not trust her.
public class MoonDryadBond : GlobalNPC
{
	private const float Near = 25 * 16f;

	private Vector2 keeper;
	private bool bonded;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) =>
		lateInstantiation && (npc.type == NPCID.Dryad || npc.type == ModContent.NPCType<MoonPriestess>());

	public static bool Active(NPC npc) => npc.TryGetGlobalNPC(out MoonDryadBond bond) && bond.bonded;

	private static int Other(NPC npc) => npc.type == NPCID.Dryad ? ModContent.NPCType<MoonPriestess>() : NPCID.Dryad;

	public override void PostAI(NPC npc) {
		int index = NPC.FindFirstNPC(Other(npc));
		bool near = index >= 0 && Vector2.DistanceSquared(Main.npc[index].Center, npc.Center) < Near * Near;
		if (near && !bonded) keeper = npc.Top;
		bonded = near;
		if (!bonded) return;
		float time = Main.GameUpdateCount * 0.03f + npc.whoAmI;
		Vector2 goal = npc.Top + new Vector2(MathF.Cos(time) * 30f, -10f + MathF.Sin(time * 2f) * 6f);
		keeper = Vector2.Lerp(keeper, goal, 0.06f);
		if (Main.netMode != NetmodeID.MultiplayerClient && Main.rand.NextBool(600))
			EmoteBubble.NewBubble(EmoteID.EmotionLove, new WorldUIAnchor(npc), 90);
		if (Main.dedServ) return;
		Lighting.AddLight(keeper, npc.type == NPCID.Dryad ? new Vector3(0.4f, 0.45f, 0.65f) : new Vector3(0.25f, 0.55f, 0.2f));
		if (Main.rand.NextBool(900))
			CombatText.NewText(npc.getRect(), new Color(235, 220, 255), Language.GetTextValue("Mods.Wispbound.Moon.Distrust"));
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (!bonded || npc.IsABestiaryIconDummy) return;
		bool moon = npc.type == NPCID.Dryad;
		Texture2D texture = ModContent.Request<Texture2D>(moon
			? "Wispbound/Content/NPCs/Town/PriestessMoon" : "Wispbound/Content/Projectiles/Guardians/GladePet").Value;
		Rectangle frame = moon ? texture.Frame() : texture.Frame(1, 4, 0, (int)(Main.GameUpdateCount / 6 % 4));
		spriteBatch.Draw(texture, (keeper - screenPos).Floor(), frame, Color.White, 0f, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
	}

	public override void GetChat(NPC npc, ref string chat) {
		if (bonded && Main.rand.NextBool(3)) chat = Language.GetTextValue("Mods.Wispbound.Moon.Distrust");
	}
}
