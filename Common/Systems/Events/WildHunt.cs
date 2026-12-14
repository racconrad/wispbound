using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Events;

namespace Wispbound.Common.Systems.Events;

/// <summary>Hardmode night invasion: thin out the riders to draw out the Huntmaster.</summary>
internal sealed class WildHunt : WorldEvent
{
	private int timer;
	private int kills;
	private int needed;
	private bool bossSpawned;

	private static List<Player> Hunted() => EventWorld.Players(Vector2.Zero)
		.Where(player => player.ZoneOverworldHeight).ToList();

	public override bool CanSummon(Player player) => Main.hardMode && !Main.dayTime && player.ZoneOverworldHeight;

	public override void Begin() {
		base.Begin();
		timer = kills = 0;
		bossSpawned = false;
		needed = 25 + 10 * System.Math.Max(0, Hunted().Count - 1);
	}

	public override void Update() {
		List<Player> players = Hunted();
		int master = ModContent.NPCType<HuntMaster>();
		if (Abandoned(players.Count > 0) || Main.dayTime || (bossSpawned && !NPC.AnyNPCs(master))) {
			EventSystem.End(false);
			return;
		}
		if (players.Count == 0)
			return;

		Anchor = players[0].Center;
		EventSystem.Progress = System.Math.Min(1f, kills / (float)needed);
		Player prey = Main.rand.Next(players);
		if (!bossSpawned && kills >= needed) {
			bossSpawned = EventWorld.Spawn(master, prey.Center - new Vector2(0f, 600f)) != null;
			if (bossSpawned)
				EventWorld.Announce("WildHunt.Boss");
		}
		else if (!bossSpawned && ++timer % 60 == 0 && EventWorld.CountEnemies() < 3 + 2 * players.Count) {
			float side = Main.rand.NextBool() ? 1f : -1f;
			EventWorld.Spawn(ModContent.NPCType<SpectralRider>(),
				EventWorld.Ground(prey.Center.X + side * Main.rand.Next(60, 80) * 16, prey.Center.Y - 240f));
		}
	}

	public override void OnKill(NPC npc) {
		if (npc.type == ModContent.NPCType<HuntMaster>())
			EventSystem.End(true);
		else if (npc.type == ModContent.NPCType<SpectralRider>() && ++kills == needed / 2)
			EventWorld.Announce("WildHunt.Half");
	}
}
