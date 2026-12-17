using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.NPCs.Jungle;

namespace Wispbound.Common.Systems.Mire;

// Fireflies and glowing spores drifting in the swamp; client only.
public class MireAmbience : ModSystem
{
	private static readonly Color Spore = new(170, 255, 190);

	public override void PostUpdateEverything() {
		if (Main.dedServ || Main.GameUpdateCount % 5 != 0 || !MireWorld.Inside(Main.LocalPlayer.Center)) return;
		Vector2 at = Main.LocalPlayer.Center + new Vector2(Main.rand.NextFloat(-700f, 700f), Main.rand.NextFloat(-380f, 380f));
		if (!MireWorld.Inside(at) || Collision.SolidCollision(at, 2, 2)) return;
		VfxArt.SpawnDust(at, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), Main.rand.NextFloat(-0.4f, 0.1f)), DustID.TintableDustLighted, Spore, 1.1f);
	}
}

// Critters, then the jungle's own hunters, once Plantera's arena is taken for a swamp.
public class MireSpawns : GlobalNPC
{
	public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
		if (!MireWorld.Inside(spawnInfo.Player.Center)) return;
		foreach (int critter in new[] { NPCID.Frog, NPCID.Firefly, NPCID.Grubby, NPCID.Sluggy, NPCID.Buggy })
			pool[critter] = 1.2f;
		if (!Main.hardMode) return;
		pool[NPCID.MossHornet] = 0.5f;
		pool[NPCID.JungleCreeper] = 0.4f;
		pool[NPCID.AngryTrapper] = 0.4f;
		pool[NPCID.GiantTortoise] = 0.25f;
		if (spawnInfo.Water) pool[NPCID.Arapaima] = 0.8f;
		pool[ModContent.NPCType<JungleKodama>()] = 0.4f;
	}
}
