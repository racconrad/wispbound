using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vanilla.Bosses;

namespace Wispbound.Content.Projectiles.VanillaBoss;

// What the Wall of Flesh throws. ai[0]: kind; ai[1]: 1 once bile has become a burning pool.
public partial class WallGore : ModProjectile
{
	public enum Kind { Chunk, Vein, Eye, Bile }

	public const float Weight = 0.24f;
	private const int Solid = 24, Warning = 50, Sprouting = 8, Standing = 34, Reach = 180;

	private Kind Mode => (Kind)(int)Projectile.ai[0];
	private bool Pool => Mode == Kind.Bile && Projectile.ai[1] == 1f;
	private ref float Age => ref Projectile.localAI[0];

	public override string Texture => "Terraria/Images/Item_" + ItemID.RottenChunk;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 22;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 240;
	}

	// How far out of the floor a vein stands right now.
	private float Height => Age < Warning ? 0f
		: Age < Warning + Sprouting ? Reach * (Age - Warning) / Sprouting
		: Age < Warning + Sprouting + Standing ? Reach
		: Reach * MathHelper.Clamp(1f - (Age - Warning - Sprouting - Standing) / 12f, 0f, 1f);

	public override bool? CanDamage() => Mode == Kind.Vein && Height < 16f || Mode == Kind.Eye && Age < 40f ? false : null;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Mode == Kind.Vein
		? targetHitbox.Intersects(new Rectangle((int)Projectile.Center.X - 14, (int)(Projectile.Center.Y - Height), 28, (int)Height))
		: null;

	public override void AI() {
		Age++;
		switch (Mode) {
			case Kind.Vein:
				Projectile.velocity = Vector2.Zero;
				if (Age >= Warning + Sprouting + Standing + 12) Projectile.Kill();
				break;
			case Kind.Eye:
				Hunt();
				break;
			default:
				if (Pool) break;
				Projectile.velocity.Y += Weight;
				Projectile.rotation += Projectile.velocity.X * 0.03f;
				// It starts inside the wall: only solid once clear of it.
				Projectile.tileCollide = Age > Solid;
				break;
		}
		if (!Main.dedServ) Shed();
	}

	// Drifts out, hangs while it looks, then rams where the player is.
	private void Hunt() {
		if (Age < 40f) Projectile.velocity *= 0.93f;
		else if (Age < 72f) Projectile.velocity *= 0.8f;
		Player target = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
		if (Age < 72f) Projectile.rotation = (target.Center - Projectile.Center).ToRotation();
		else if (Age == 72f) {
			Projectile.velocity = Projectile.DirectionTo(target.Center) * 15f;
			Projectile.timeLeft = 120;
			Projectile.netUpdate = true;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (Mode != Kind.Bile) return true;
		if (Pool) return false;
		Projectile.ai[1] = 1f;
		Projectile.velocity = Vector2.Zero;
		Projectile.tileCollide = false;
		Vector2 foot = Projectile.Bottom;
		Projectile.width = 96;
		Projectile.height = 22;
		Projectile.Bottom = foot;
		Projectile.timeLeft = 180;
		Projectile.netUpdate = true;
		return false;
	}

	// A chunk bursts into drops of blood where it lands.
	public override void OnKill(int timeLeft) {
		if (!Main.dedServ) Burst();
		if (Mode != Kind.Chunk || Main.netMode == NetmodeID.MultiplayerClient) return;
		for (int i = -1; i <= 1; i += 2)
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - new Vector2(0f, 10f), new Vector2(i * 4f, -3f),
				ModContent.ProjectileType<BossDart>(), Projectile.damage, 0f, Main.myPlayer, BossStyles.BloodDrop);
	}
}
