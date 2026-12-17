using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Wispbound.Content.Items;
using Wispbound.Content.NPCs.Events;

namespace Wispbound.Common.Systems.Events;

/// <summary>A storm that may break over the sky while it rains: lightning, more enemies, sometimes a Raiju.</summary>
internal sealed class SkyStorm : WorldEvent
{
	private const int Duration = 60 * 120;
	private int timer, nextBolt;
	private bool rolled;

	private static List<Player> Exposed() => EventWorld.Players(Vector2.Zero)
		.Where(player => player.ZoneSkyHeight).ToList();

	// One roll per rain, taken when someone first reaches the sky.
	public override bool RollTrigger() {
		if (!Main.raining)
			return rolled = false;
		if (rolled)
			return false;
		List<Player> players = Exposed();
		if (players.Count == 0)
			return false;
		rolled = true;
		Anchor = players[0].Center;
		return Main.rand.NextBool(2);
	}

	public override void Begin() {
		base.Begin();
		timer = 0;
		nextBolt = 90;
	}

	public override void Update() {
		List<Player> players = Exposed();
		if (Abandoned(players.Count > 0)) {
			EventSystem.End(false);
			return;
		}

		int raiju = ModContent.NPCType<RaijuBeast>();
		bool hunting = NPC.AnyNPCs(raiju);
		if (!hunting && (timer >= Duration || !Main.raining)) {
			EventSystem.End(timer >= Duration / 2);
			return;
		}

		timer++;
		EventSystem.Progress = System.Math.Min(1f, timer / (float)Duration);
		if (players.Count == 0)
			return;

		Anchor = players[0].Center;
		if (--nextBolt <= 0) {
			nextBolt = Main.rand.Next(90, 200);
			Strike(Main.rand.Next(players));
		}
		if (timer == Duration / 2 && !ShelvedBosses.Is<RaijuBeast>() && Main.rand.NextBool(3)
			&& EventWorld.Spawn(raiju, Main.rand.Next(players).Center - new Vector2(0f, 480f)) != null)
			ChatNotice.Broadcast("Mods.Wispbound.Events.SkyStorm.Raiju", new Color(150, 220, 190));
	}

	// Anywhere around someone, never aimed; it earths itself on whatever ground lies below.
	private static void Strike(Player near) {
		Vector2 at = near.Center + new Vector2(Main.rand.NextFloat(-1100f, 1100f), Main.rand.NextFloat(-350f, 350f));
		Point tile = at.ToTileCoordinates();
		for (int down = 0; down < 30; down++)
			if (WorldGen.InWorld(tile.X, tile.Y + down, 2) && WorldGen.SolidTile(tile.X, tile.Y + down)) {
				at.Y = (tile.Y + down) * 16f;
				break;
			}
		Projectile.NewProjectile(new EntitySource_WorldEvent(), at, Vector2.Zero,
			ModContent.ProjectileType<StormBolt>(), Main.hardMode ? 35 : 18, 2f, Main.myPlayer, StormBolt.WarningTicks);
	}

	public override void Cleanup(bool won) {
		if (!won)
			return;
		foreach (Player player in Exposed())
			EventWorld.Give(player, ModContent.ItemType<StormShard>(), Main.rand.Next(6, 11));
	}
}
