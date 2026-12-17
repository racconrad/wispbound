using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;

namespace Wispbound.Common.VanillaEvents.Eternia;

// The walls burn whoever tries to cross them on foot, in or out; teleporting across is allowed.
// Each client judges only its own player, and only within reach of the arena.
public class EterniaWalls : ModPlayer
{
	// Farther than this in one tick is a teleport, not a step.
	private const float Leap = 200f;
	// How far above and below the arena the walls still exist, and how near a death still counts as part of the fight.
	private const float Above = 1600f, Below = 160f, FightRange = 2400f;
	private const int BurnTicks = 180, Grace = 60 * 5;

	private Vector2 last;
	private uint warned;
	private bool tracked, fighter, returning;

	private static Rectangle Area => EterniaArena.Area;

	private bool Inside(Vector2 center) => center.X > Area.Left && center.X < Area.Right;

	public override void PostUpdate() {
		if (Player.whoAmI != Main.myPlayer) return;
		if (returning && !Player.dead) Return();
		if (!DD2Event.Ongoing || Area.IsEmpty || Player.dead) {
			tracked = false;
			return;
		}
		Vector2 center = Player.Center;
		bool within = center.Y > Area.Top - Above && center.Y < Area.Bottom + Below;
		if (tracked && within && Inside(center) != Inside(last) && Vector2.Distance(center, last) < Leap) {
			Player.position.X = last.X - Player.width / 2f;
			Player.velocity.X = -Math.Sign(center.X - last.X) * 4f;
			Player.AddBuff(BuffID.OnFire3, BurnTicks);
			EterniaBarriers.Flash = 20;
			// Said when someone tries to leave, not on every touch.
			if (Inside(last) && Main.GameUpdateCount - warned > 60 * 3) {
				warned = Main.GameUpdateCount;
				ChatNotice.Popup(EventHud.Text("Wall"), new Color(255, 140, 90));
			}
		}
		last = Player.Center;
		tracked = true;
	}

	public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource) {
		if (Player.whoAmI == Main.myPlayer)
			fighter = DD2Event.Ongoing && !Area.IsEmpty && Vector2.Distance(Player.Center, Area.Center.ToVector2()) < FightRange;
	}

	// A fighter comes back by the crystal, shielded for a moment, so a distant spawn point cannot lock them out.
	// The game places the player after this hook, so the move waits for the next update.
	public override void OnRespawn() {
		if (Player.whoAmI != Main.myPlayer) return;
		returning = fighter && DD2Event.Ongoing;
		fighter = false;
	}

	private void Return() {
		returning = false;
		int crystal = NPC.FindFirstNPC(NPCID.DD2EterniaCrystal);
		if (crystal < 0) return;
		Player.Teleport(Main.npc[crystal].Bottom - new Vector2(Player.width / 2f, Player.height), TeleportationStyleID.RecallPotion);
		if (Main.netMode == NetmodeID.MultiplayerClient) NetMessage.SendData(MessageID.PlayerControls, number: Player.whoAmI);
		Player.velocity = Vector2.Zero;
		Player.immune = true;
		Player.immuneTime = Grace;
		tracked = false;
	}
}
