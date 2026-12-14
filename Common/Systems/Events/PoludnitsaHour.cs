using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Events;

namespace Wispbound.Common.Systems.Events;

/// <summary>Now and then the Lady of Noon walks the surface desert; she leaves when the noon window closes.</summary>
internal sealed class PoludnitsaHour : WorldEvent
{
	private const double Noon = 27000.0;
	private const double Leaves = 36000.0;

	private static Player Wanderer() => EventWorld.Players(Vector2.Zero)
		.FirstOrDefault(player => player.ZoneDesert && player.ZoneOverworldHeight);

	public override bool RollTrigger() {
		if (ShelvedBosses.Is<Poludnitsa>() || !Main.dayTime || Main.time < Noon || Main.time >= Noon + 60 || !Main.rand.NextBool(4))
			return false;
		Player player = Wanderer();
		if (player == null)
			return false;
		Anchor = player.Center;
		return true;
	}

	public override void Begin() {
		base.Begin();
		EventWorld.Spawn(ModContent.NPCType<Poludnitsa>(), Anchor - new Vector2(0f, 400f));
	}

	public override void Update() {
		Player player = Wanderer();
		if (Abandoned(player != null) || !Main.dayTime || Main.time > Leaves
			|| !NPC.AnyNPCs(ModContent.NPCType<Poludnitsa>())) {
			EventSystem.End(false);
			return;
		}
		if (player != null)
			Anchor = player.Center;
	}

	public override void OnKill(NPC npc) {
		if (npc.type == ModContent.NPCType<Poludnitsa>())
			EventSystem.End(true);
	}
}
