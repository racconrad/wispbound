using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Buffs;

namespace Wispbound.Content.Mounts;

// The Oracle's book: the rider stands on its cover and always hovers above the ground. Like the Flying Carpet, holding
// jump while falling keeps it level for a few seconds; it sheds ink the whole time it moves.
public class OracleBook : ModMount
{
	private const int Frames = 11, Hover = 30, GlideTicks = 300;
	// Sheet frames: 0 and 3 closed and flat, 1 open, 7-10 the covers beating.
	private const int Flat = 0, Open = 1, FlapStart = 7, FlapCount = 4;
	private const int CoverTop = 14;
	public static readonly Color Ink = new(28, 22, 48);
	public static readonly Color InkGlow = new(150, 110, 240);

	public override void SetStaticDefaults() {
		MountData.buff = ModContent.BuffType<OracleBookBuff>();
		MountData.heightBoost = Hover;
		MountData.fallDamage = 0f;
		MountData.runSpeed = 7f;
		MountData.dashSpeed = 7f;
		MountData.acceleration = 0.16f;
		MountData.jumpHeight = 12;
		MountData.jumpSpeed = 7.5f;
		MountData.flightTimeMax = 0;
		MountData.fatigueMax = 0;
		MountData.blockExtraJumps = false;
		MountData.spawnDust = DustID.Shadowflame;
		MountData.totalFrames = Frames;
		MountData.playerYOffsets = Enumerable(Frames, Hover);
		MountData.xOffset = 0;
		MountData.yOffset = 0;
		MountData.bodyFrame = 0;
		MountData.playerHeadOffset = Hover;
		MountData.standingFrameCount = MountData.idleFrameCount = MountData.runningFrameCount = 1;
		MountData.standingFrameStart = MountData.idleFrameStart = MountData.runningFrameStart = Flat;
		MountData.inAirFrameCount = MountData.swimFrameCount = MountData.flyingFrameCount = 1;
		MountData.inAirFrameStart = MountData.swimFrameStart = MountData.flyingFrameStart = Flat;
		if (!Main.dedServ) {
			MountData.textureWidth = MountData.backTexture.Width();
			MountData.textureHeight = MountData.backTexture.Height();
		}
	}

	private static int[] Enumerable(int count, int value) {
		int[] values = new int[count];
		Array.Fill(values, value);
		return values;
	}

	public override void UpdateEffects(Player player) {
		OracleRider rider = player.GetModPlayer<OracleRider>();
		bool grounded = player.velocity.Y == 0f;
		if (grounded) rider.Glide = GlideTicks;
		rider.Gliding = !grounded && player.controlJump && player.velocity.Y > 0f && rider.Glide > 0;
		if (rider.Gliding) {
			rider.Glide--;
			player.velocity.Y = 1E-05f;
			player.fallStart = (int)(player.position.Y / 16f);
		}
		Lighting.AddLight(player.Bottom, InkGlow.ToVector3() * 0.25f);
		if (Main.dedServ) return;
		Vector2 book = player.Bottom + new Vector2(-player.direction * 18f, -6f);
		float speed = player.velocity.Length();
		// A thick wake of ink behind it while it moves, drops falling from its pages, and a faint violet shine.
		if (speed > 1f || rider.Gliding)
			new SmokeParticle(book + Main.rand.NextVector2Circular(6f, 3f), -player.velocity * 0.15f, Ink, 0.5f, 1.1f, 34, 0.92f, 0.01f).Emit();
		if (Main.rand.NextBool(rider.Gliding ? 3 : 7))
			new SmokeParticle(player.Bottom + new Vector2(Main.rand.NextFloat(-20f, 20f), 0f), new Vector2(0f, 1.5f), Ink, 0.35f, 0.2f, 40, 0.98f, 0.12f).Emit();
		if ((rider.Gliding || speed > 3f) && Main.rand.NextBool(2))
			new GlowParticle(book, -player.velocity * 0.1f + Main.rand.NextVector2Circular(0.5f, 0.5f), InkGlow, 0.5f, 28).Emit();
	}

	public override bool UpdateFrame(Player mountedPlayer, int state, Vector2 velocity) {
		OracleRider rider = mountedPlayer.GetModPlayer<OracleRider>();
		Mount mount = mountedPlayer.mount;
		if (rider.Gliding || velocity.Y < 0f) {
			mount._frameCounter += 1f;
			mount._frame = FlapStart + (int)(mount._frameCounter / (rider.Gliding ? 10f : 8f)) % FlapCount;
		}
		else mount._frame = velocity.Y > 0f ? Open : Flat;
		return false;
	}

	// The book is drawn under the rider's feet with a slow hover, whatever the mount's hitbox does.
	public override bool Draw(List<DrawData> playerDrawData, int drawType, Player drawPlayer, ref Texture2D texture, ref Texture2D glowTexture,
		ref Vector2 drawPosition, ref Rectangle frame, ref Color drawColor, ref Color glowColor, ref float rotation, ref SpriteEffects spriteEffects,
		ref Vector2 drawOrigin, ref float drawScale, float shadow) {
		float bob = MathF.Round(MathF.Sin(Main.GameUpdateCount * 0.06f + drawPlayer.whoAmI) * 2f) * 1f;
		Vector2 feet = drawPlayer.Bottom - new Vector2(0f, Hover) - Main.screenPosition;
		drawPosition = new Vector2(MathF.Round(feet.X / 2f) * 2f, MathF.Round((feet.Y + frame.Height / 2f - CoverTop + bob) / 2f) * 2f);
		drawOrigin = frame.Size() * 0.5f;
		rotation = drawPlayer.velocity.X * 0.02f;
		// Lit by its own violet glow, so it reads even in dark caves.
		drawColor = Color.Lerp(drawColor, Color.White, 0.45f);
		// A trail of fading violet copies of the book along the path it just flew.
		if (shadow == 0f && drawType == 0) {
			OracleRider rider = drawPlayer.GetModPlayer<OracleRider>();
			for (int i = OracleRider.TrailLength - 1; i >= 1; i--) {
				Vector2 past = rider.Trail(i);
				if (past == Vector2.Zero || Vector2.DistanceSquared(past, drawPlayer.Bottom) < 16f) continue;
				float fade = (1f - i / (float)OracleRider.TrailLength) * 0.45f;
				Vector2 at = drawPosition + (past - drawPlayer.Bottom);
				playerDrawData.Add(new DrawData(texture, at, frame, InkGlow with { A = 0 } * fade, rotation, drawOrigin, drawScale, spriteEffects));
			}
		}
		return true;
	}
}

// Glide time and state, and the standing pose: the rider is on its feet, not seated.
public class OracleRider : ModPlayer
{
	public const int TrailLength = 8;
	public int Glide;
	public bool Gliding;
	private readonly Vector2[] trail = new Vector2[TrailLength];
	private int head;

	// The rider's feet i ticks ago (0 is now), or zero before the trail has filled.
	public Vector2 Trail(int i) => trail[(head - i + TrailLength * 2) % TrailLength];

	public override void PostUpdate() {
		if (!Player.mount.Active || Player.mount.Type != ModContent.MountType<OracleBook>()) {
			System.Array.Clear(trail);
			return;
		}
		head = (head + 1) % TrailLength;
		trail[head] = Player.Bottom;
		Player.bodyFrame.Y = 0;
		Player.legFrame.Y = 0;
	}
}
