using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Cutscenes;

namespace Wispbound.Common.SuperHot;

// Everything that is not the player stops while the player does nothing.
public class SuperHotTime : ModSystem
{
	public static bool Frozen { get; private set; }

	public override void Load() {
		On_NPC.UpdateNPC += (orig, npc, index) => { if (!Frozen) orig(npc, index); };
		On_Projectile.Update += (orig, projectile, index) => { if (!Frozen) orig(projectile, index); };
		On_Item.UpdateItem += (orig, item, index) => { if (!Frozen) orig(item, index); };
		On_Gore.Update += (orig, gore) => { if (!Frozen) orig(gore); };
		On_Dust.UpdateDust += orig => { if (!Frozen) orig(); };
		On_NPC.SpawnNPC += orig => { if (!Frozen) orig(); };
		On_Main.UpdateTime += orig => { if (!Frozen) orig(); };
		On_WorldGen.UpdateWorld += orig => { if (!Frozen) orig(); };
		On_Wiring.UpdateMech += orig => { if (!Frozen) orig(); };
	}

	public override void OnWorldUnload() => Frozen = false;

	// Decided once the player has read their keys and before anything else moves.
	public override void PostUpdatePlayers() =>
		Frozen = SuperHotWorld.On && SuperHotRules.Frozen(Acting(Main.LocalPlayer), Main.GameUpdateCount);

	// Looking around costs nothing; moving, using something or being carried does.
	private static bool Acting(Player player) {
		if (player.dead || player.controlLeft || player.controlRight || player.controlJump || player.controlUp || player.controlDown
			|| player.itemAnimation > 0 || player.velocity.LengthSquared() > 0.25f || player.sleeping.isSleeping || CutsceneSystem.Playing)
			return true;
		foreach (Projectile shot in Main.ActiveProjectiles)
			if (shot.owner == player.whoAmI && Main.projHook[shot.type]) return true;
		return false;
	}
}
