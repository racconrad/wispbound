using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Guardians;

// The three guardians' elements, and blessed light, which is hers alone. She never throws an attack straight: she
// places summoning sigils (ThresholdSigil) where it will come from, they charge, burst, and the attack comes out of them.
// Nothing rings the player or fills the screen.
public partial class ThresholdGuardian
{
	private const int Leaves = 0, SteamBubbles = 1, Embers = 2, Feathers = 3, Orbs = 4, Motes = 6, Dawn = 7, Fan = 11;

	private static readonly int[][] Pools = {
		new[] { Leaves, SteamBubbles, Embers, Feathers, Fan },
		new[] { Orbs, Leaves, Feathers, Motes, Embers, Fan },
		new[] { Orbs, Motes, Dawn, Feathers, Embers, Leaves }
	};

	internal static GuardianElement ElementOfAttack(int attack) => ElementOf(attack);

	private int Pick() {
		int[] pool = Pools[Phase - 1];
		int attack = pool[Main.rand.Next(pool.Length)];
		// Never the same one twice in a row.
		return attack == (int)NPC.ai[2] ? pool[(Array.IndexOf(pool, attack) + 1) % pool.Length] : attack;
	}

	private void Spawn(AttackKind kind, Vector2 position, Vector2 velocity, int variant = 0) =>
		GuardianAttack.Spawn(NPC, kind, position, velocity, variant: variant);

	private int SigilCharge => 80 - Phase * 10;

	private void Sigil(int attack, Vector2 at, int delay) =>
		Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<ThresholdSigil>(), 0, 0f, Main.myPlayer,
			NPC.whoAmI, attack, SigilCharge + delay);

	// Where the sigils go for each attack; later ones charge a little longer, so they burst one after another.
	private void Cast(int attack, Player target) {
		Vector2 p = target.Center;
		switch (attack) {
			case Leaves:
				Sigil(attack, p + new Vector2(-260f, -80f), 0);
				Sigil(attack, p + new Vector2(260f, -80f), 16);
				break;
			case SteamBubbles:
				Sigil(attack, p + new Vector2(target.velocity.X * 20f, 120f), 0);
				break;
			case Embers:
				Sigil(attack, Hand(0) + new Vector2(-30f, 0f), 0);
				Sigil(attack, Hand(1) + new Vector2(30f, 0f), 14);
				break;
			case Feathers:
				for (int i = -1; i <= 1; i++) Sigil(attack, p + new Vector2(i * 200f, -300f), (i + 1) * 14);
				break;
			case Orbs:
				Sigil(attack, NPC.Center + new Vector2(0f, -110f), 0);
				break;
			case Motes:
				Sigil(attack, NPC.Center + NPC.DirectionTo(p) * 120f, 0);
				if (Phase >= 3) Sigil(attack, NPC.Center + NPC.DirectionTo(p).RotatedBy(0.8f) * 120f, 20);
				break;
			case Dawn:
				Sigil(attack, p + new Vector2(0f, -280f), 0);
				break;
			case Fan:
				Sigil(attack, NPC.Center + NPC.DirectionTo(p) * 90f, 0);
				break;
		}
	}

	// A sigil has burst: the attack leaves from it, aimed at where the player is now.
	internal void Unleash(int attack, Vector2 at) {
		Player target = Main.player[NPC.target];
		Vector2 aim = (target.Center - at).SafeNormalize(Vector2.UnitY);
		int up = Phase - 1;
		switch (attack) {
			case Leaves:
				for (int i = -1; i <= 1; i++) Spawn(AttackKind.Leaf, at, aim.RotatedBy(i * 0.25f) * 5f);
				break;
			case SteamBubbles:
				for (int i = 0; i < 3 + up; i++) Spawn(AttackKind.Bubble, at + new Vector2((i - 1) * 40f, 0f), new Vector2(0f, -1.5f), 2);
				break;
			case Embers:
				for (int i = -1; i <= 1; i++) Spawn(AttackKind.Ember, at, aim.RotatedBy(i * 0.3f) * 4.5f);
				break;
			case Feathers:
				for (int i = 0; i < 2; i++) Spawn(AttackKind.LightFeather, at + new Vector2((i - 0.5f) * 40f, 0f), Vector2.Zero);
				break;
			case Orbs:
				for (int i = 0; i < 3 + up; i++) Spawn(AttackKind.LightOrb, at + new Vector2((i - (2 + up) / 2f) * 48f, 0f), Vector2.Zero, i);
				break;
			case Motes:
				for (int i = -2; i <= 2; i++) Spawn(AttackKind.LightMote, at, aim.RotatedBy(i * 0.3f) * 5f);
				break;
			case Dawn:
				for (int i = -2; i <= 2; i++) Spawn(AttackKind.ReturnSpark, at, aim.RotatedBy(i * 0.22f) * 8f);
				break;
			case Fan:
				for (int i = -2; i <= 2; i++) Spawn(AttackKind.ReturnSpark, at, aim.RotatedBy(i * 0.24f) * (6.5f + up));
				break;
		}
	}
}
