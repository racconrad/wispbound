using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Items.Events;
using Wispbound.Content.NPCs;
using Wispbound.Content.NPCs.Events;

namespace Wispbound.Common.Systems.Events;

/// <summary>A fern blooms near spawn and has to survive until dawn.</summary>
internal sealed class KupalaNight : WorldEvent
{
	private const float DefendRange = 1600f;
	private int timer;

	public override bool RollTrigger() {
		if (Main.dayTime || Main.time >= 60 || !NPC.downedBoss2 || Main.bloodMoon || !Main.rand.NextBool(8))
			return false;
		Anchor = EventWorld.Ground((Main.spawnTileX + 6) * 16, Main.spawnTileY * 16);
		return true;
	}

	public override void Begin() {
		base.Begin();
		timer = 0;
		EventWorld.Spawn(ModContent.NPCType<KupalaFern>(), Anchor);
	}

	public override void Update() {
		if (!NPC.AnyNPCs(ModContent.NPCType<KupalaFern>())) {
			EventSystem.End(false);
			return;
		}
		if (Main.dayTime) {
			EventSystem.End(true);
			return;
		}

		EventSystem.Progress = (float)(Main.time / Main.nightLength);
		int defenders = 0;
		foreach (Player _ in EventWorld.Players(Anchor, DefendRange))
			defenders++;
		if (++timer % 90 != 0 || EventWorld.CountEnemies() >= 6 + 2 * defenders)
			return;

		int type = Main.rand.Next(3) switch {
			0 => ModContent.NPCType<SpiritFairy>(),
			1 => ModContent.NPCType<SpiritCadejo>(),
			_ => ModContent.NPCType<VeilWanderer>(),
		};
		float side = Main.rand.NextBool() ? 1f : -1f;
		EventWorld.Spawn(type, EventWorld.Ground(Anchor.X + side * Main.rand.Next(40, 56) * 16, Anchor.Y - 160f));
	}

	public override void Cleanup(bool won) {
		if (!won)
			return;
		foreach (Player player in EventWorld.Players(Anchor, DefendRange))
			EventWorld.Give(player, ModContent.ItemType<FernFlower>());
	}
}
