using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.NPCs.Guardians;

public partial class GuardianAttack
{
	public override void AI() {
		if (NPC.localAI[0]++ == 0f) Setup();
		if (Main.netMode != NetmodeID.MultiplayerClient) {
			if (Age > Span || !Sustained()) {
				NPC.active = false;
				if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
				return;
			}
			if (Age % 30 == 0) NPC.netUpdate = true;
		}
		if (BreakOnWall()) return;
		NPC.TargetClosest(false);
		Player target = Main.player[NPC.target];
		Vector2 toPlayer = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
		float wave = MathF.Sin(Age * 0.07f + NPC.whoAmI * 1.7f);

		switch (Kind) {
			case AttackKind.Leaf: Flock(toPlayer, wave); break;
			case AttackKind.Whirl: Roam(target, 2.4f, wave); break;
			case AttackKind.Seed: Sprout(); break;
			case AttackKind.Jelly:
				float stroke = 1.4f + Math.Max(0f, MathF.Sin(Age * 0.12f)) * 2.2f;
				NPC.velocity = Vector2.Lerp(NPC.velocity, toPlayer.RotatedBy(wave * 0.45f) * stroke, 0.06f);
				break;
			case AttackKind.Bubble when NPC.ai[2] == 2f: Rise(); break;
			case AttackKind.Bubble:
				NPC.velocity = Vector2.Lerp(NPC.velocity, toPlayer * 1.1f + new Vector2(wave, MathF.Cos(Age * 0.05f)) * 0.4f, 0.03f);
				break;
			case AttackKind.Devil when NPC.ai[2] > 0f: Spiral(target); break;
			case AttackKind.Frost:
			case AttackKind.Devil:
				Crawl(target);
				break;
			case AttackKind.WaterSerpent:
			case AttackKind.SandSerpent:
			case AttackKind.HolySerpent:
				Slither(target);
				break;
			case AttackKind.Ember when NPC.ai[2] > 0f: Dash(toPlayer); break;
			case AttackKind.Ember: Wander(target, toPlayer, wave); break;
			case AttackKind.Mirage: Mimic(target, wave); break;
			case AttackKind.LightFeather: FallLikeFeather(toPlayer, wave); break;
			case AttackKind.LightMote: Swell(toPlayer); break;
			case AttackKind.ReturnSpark: GoAndReturn(); break;
			case AttackKind.LightOrb: Launch(toPlayer); break;
			case AttackKind.Steam: NPC.velocity = new Vector2(wave * 0.4f, -0.5f); break;
		}
		if (slowCap > 0f && NPC.velocity.LengthSquared() > slowCap * slowCap) NPC.velocity = Vector2.Normalize(NPC.velocity) * slowCap;
		Trail();
	}

	// Birds, not bullets: each leaf only leans towards the player, so hits scatter the flock.
	private void Flock(Vector2 toPlayer, float wave) {
		if (NPC.ai[2] == 1f && Age < 140) {
			NPC owner = Main.npc[(int)NPC.ai[1]];
			Vector2 spot = owner.Center + (Age * 0.09f + NPC.whoAmI).ToRotationVector2() * (70f + wave * 45f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * 0.12f, 0.2f);
			return;
		}
		NPC.velocity = Vector2.Lerp(NPC.velocity, toPlayer.RotatedBy(wave * 0.35f) * 6f, 0.05f);
	}

	private void Roam(Player target, float speed, float wave) {
		float side = Math.Sign(target.Center.X - NPC.Center.X);
		NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(side * speed + wave * 0.8f, (target.Center.Y - NPC.Center.Y) * 0.01f), 0.03f);
	}

	// A seed falls, takes root and becomes a thorn patch that can be cut down.
	private void Sprout() {
		if (NPC.ai[3] > 0f) {
			Bloom();
			NPC.velocity = Vector2.Zero;
			NPC.knockBackResist = 0f;
			// Sized from the state, so a client that only received the sync grows the patch too.
			if (NPC.width != 60) {
				Vector2 foot = NPC.Bottom;
				NPC.width = 60;
				NPC.height = 28;
				NPC.Bottom = foot;
			}
			return;
		}
		NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.2f, 8f);
		if (Age < 12 || !Collision.SolidCollision(NPC.position, NPC.width, NPC.height)) return;
		NPC.ai[3] = 1f;
		NPC.position.Y -= NPC.velocity.Y;
	}

	// Frost and dust devils hug the ground on their way to the player.
	private void Crawl(Player target) {
		float side = Math.Sign(target.Center.X - NPC.Center.X);
		NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, side * 3f, 0.025f);
		int x = (int)(NPC.Center.X / 16f), y = (int)(NPC.Bottom.Y / 16f) - 8;
		int floor = y;
		while (floor < y + 40 && WorldGen.InWorld(x, floor, 2) && !WorldGen.SolidTile(x, floor)) floor++;
		NPC.velocity.Y = MathHelper.Clamp((floor * 16f - NPC.height * 0.5f - NPC.Center.Y) * 0.1f, -6f, 6f);
		if (Kind == AttackKind.Devil && NPC.ai[3] == 0f) SwallowEmber();
	}

	private void SwallowEmber() {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		foreach (NPC other in Main.ActiveNPCs) {
			if (other.ModNPC is not GuardianAttack { Kind: AttackKind.Ember } || !other.Hitbox.Intersects(NPC.Hitbox)) continue;
			other.active = false;
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: other.whoAmI);
			NPC.ai[3] = 1f;
			NPC.netUpdate = true;
			return;
		}
	}

	private void Slither(Player target) {
		if (NPC.ai[2] > 0f) {
			NPC ahead = Main.npc[(int)NPC.ai[1]];
			NPC.velocity = Vector2.Zero;
			NPC.Center = ahead.Center + (NPC.Center - ahead.Center).SafeNormalize(Vector2.UnitX) * 16f;
			return;
		}
		// Sand lunges straight and fast; water coils in wide waves.
		(float grip, float coil, float speed) = Kind switch {
			AttackKind.SandSerpent => (0.05f, 0.015f, 7f),
			AttackKind.WaterSerpent => (0.022f, 0.075f, 5f),
			_ => (0.03f, 0.03f, 5.8f)
		};
		float turn = MathHelper.WrapAngle((target.Center - NPC.Center).ToRotation() - NPC.velocity.ToRotation());
		float heading = NPC.velocity.ToRotation() + MathHelper.Clamp(turn, -grip, grip) + MathF.Cos(Age * 0.11f) * coil;
		NPC.velocity = heading.ToRotationVector2() * speed;
	}

	private void Wander(Player target, Vector2 toPlayer, float wave) {
		NPC.ai[3] = NPC.DistanceSQ(target.Center) < 170f * 170f ? 1f : 0f;
		Vector2 stray = (Age * 0.03f + wave * 0.8f + NPC.whoAmI).ToRotationVector2() * 1.6f;
		NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.ai[3] > 0f ? toPlayer * 5f : stray + toPlayer * 0.7f, 0.05f);
	}

	// Copies of the guardian that move as a reflection of the player.
	private void Mimic(Player target, float wave) {
		float flipX = NPC.ai[2] == 1f ? 1f : -1f, flipY = NPC.ai[2] == 0f ? 1f : -1f;
		Vector2 echo = new(target.velocity.X * flipX, target.velocity.Y * flipY + wave * 0.3f);
		if (NPC.DistanceSQ(target.Center) > 380f * 380f) echo += (target.Center - NPC.Center).SafeNormalize(Vector2.Zero) * 3f;
		NPC.velocity = Vector2.Lerp(NPC.velocity, echo, 0.12f);
	}
}
