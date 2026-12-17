using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Cutscenes;

namespace Wispbound.Common.SuperHot;

// Everything that is not the player stops while the player does nothing.
public class SuperHotTime : ModSystem
{
	public static bool Frozen { get; private set; }

	// Eased 0..1 version of Frozen for the visuals: the one creeping tick must not make them blink.
	public static float Stillness { get; private set; }

	private int idle;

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

	public override void OnWorldUnload() => (Frozen, Stillness) = (false, 0f);

	// Decided once the player has read their keys and before anything else moves.
	public override void PostUpdatePlayers() {
		bool acting = Acting(Main.LocalPlayer);
		Frozen = SuperHotWorld.On && SuperHotRules.Frozen(acting, Main.GameUpdateCount);
		Stillness = MathHelper.Lerp(Stillness, SuperHotWorld.On && !acting ? 1f : 0f, 0.12f);
		if (!SuperHotWorld.On) return;
		if (acting && idle >= 30) Resume(Main.LocalPlayer.Center);
		idle = acting ? 0 : idle + 1;
	}

	// Time picks up again: a ring of white sparks spreads from the player.
	private static void Resume(Vector2 at) {
		if (Main.dedServ) return;
		for (int i = 0; i < 24; i++)
			Dust.NewDustPerfect(at, DustID.WhiteTorch, Vector2.UnitX.RotatedBy(i / 24f * MathHelper.TwoPi) * 4f, 0, default, 1.4f).noGravity = true;
	}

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
