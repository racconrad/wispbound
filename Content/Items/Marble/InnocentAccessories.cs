using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Marble.Innocent;

namespace Wispbound.Content.Items.Marble;

// Veiled Gaze: when you are hurt, the veil lifts and every nearby enemy facing you is turned to stone for a moment.
public class VeiledGaze : ModItem
{
	public override void SetDefaults() {
		Item.width = 36;
		Item.height = 56;
		Item.accessory = true;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 4);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<InnocentPlayer>().Gaze = true;
}

// Innocent Heart: below 40% life your body turns to marble: you take a fifth less damage but move slower.
public class InnocentHeart : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 56;
		Item.accessory = true;
		Item.expert = true;
		Item.rare = ItemRarityID.Expert;
		Item.value = Item.sellPrice(gold: 5);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<InnocentPlayer>().Heart = true;
}

public class InnocentPlayer : ModPlayer
{
	private const int GazeCooldown = 15 * 60, GazeRange = 400;
	public bool Gaze, Heart;
	private int gazeTimer;

	public override void ResetEffects() => Gaze = Heart = false;

	public override void PostUpdateEquips() {
		if (gazeTimer > 0) gazeTimer--;
		if (Heart && Player.statLife < Player.statLifeMax2 * 0.4f) {
			Player.endurance += 0.2f;
			Player.moveSpeed -= 0.15f;
		}
	}

	public override void OnHurt(Player.HurtInfo info) {
		if (!Gaze || gazeTimer > 0 || Player.whoAmI != Main.myPlayer) return;
		gazeTimer = GazeCooldown;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (!npc.CanBeChasedBy() || Vector2.DistanceSquared(npc.Center, Player.Center) > GazeRange * GazeRange) continue;
			// Only those looking at you: the gaze works both ways.
			if (npc.direction != System.Math.Sign(Player.Center.X - npc.Center.X)) continue;
			npc.AddBuff(ModContent.BuffType<Petrified>(), 90);
		}
		if (!Main.dedServ) ResonanceVisualSystem.AddRing(Player.Center, LastInnocent.GoldLight, GazeRange, pixel: true);
	}
}
