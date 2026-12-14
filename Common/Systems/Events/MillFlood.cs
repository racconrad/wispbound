using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Events;

namespace Wispbound.Common.Systems.Events;

/// <summary>Waves while the water pressure climbs, then the Reed Bailiff.</summary>
internal sealed class MillFlood : WorldEvent
{
	private const int WaveTicks = 60 * 75;
	private int timer;
	private bool bossSpawned;

	public override bool CanSummon(Player player) => player.ZoneJungle;

	public override void Begin() {
		base.Begin();
		timer = 0;
		bossSpawned = false;
	}

	public override void Update() {
		int defenders = EventWorld.Players(Anchor, 2000f).Count();
		int bailiff = ModContent.NPCType<ReedBailiff>();
		if (Abandoned(defenders > 0) || (bossSpawned && !NPC.AnyNPCs(bailiff))) {
			EventSystem.End(false);
			return;
		}

		EventSystem.Progress = System.Math.Min(1f, ++timer / (float)WaveTicks);
		if (bossSpawned)
			return;

		if (timer >= WaveTicks) {
			bossSpawned = EventWorld.Spawn(bailiff, Anchor - new Microsoft.Xna.Framework.Vector2(0f, 240f)) != null;
			if (bossSpawned)
				EventWorld.Announce("MillFlood.Boss");
		}
		else if (timer % 100 == 0 && EventWorld.CountEnemies() < 4 + 2 * defenders) {
			int type = Main.rand.NextBool(3) ? NPCID.Snatcher : NPCID.Hornet;
			float side = Main.rand.NextBool() ? 1f : -1f;
			EventWorld.Spawn(type, EventWorld.Ground(Anchor.X + side * Main.rand.Next(28, 45) * 16, Anchor.Y - 160f));
		}
	}

	public override void OnKill(NPC npc) {
		if (npc.type == ModContent.NPCType<ReedBailiff>())
			EventSystem.End(true);
	}
}
