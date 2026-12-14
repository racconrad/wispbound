using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Dungeon;

/// <summary>Dust marks a spot on the floor, then something bursts out of it. ai[0] warning left, ai[1] kind.</summary>
public class GroundHex : ModProjectile
{
	public const int Ember = 0, Hand = 1, Quake = 2;
	private const int Burst = 18;

	public override string Texture => "Terraria/Images/Projectile_0";

	private int Kind => (int)Projectile.ai[1];
	private int Dusty => Kind == Ember ? DustID.Torch : Kind == Hand ? DustID.Bone : DustID.Smoke;
	private static Point Size(int kind) => kind == Ember ? new(40, 96) : kind == Hand ? new(40, 72) : new(160, 32);

	internal static Vector2 FloorBelow(Vector2 from) {
		int x = (int)(from.X / 16f), y = (int)(from.Y / 16f);
		for (int i = 0; i < 20 && WorldGen.InWorld(x, y, 2) && !WorldGen.SolidTile(x, y); i++)
			y++;
		return new Vector2(from.X, y * 16f);
	}

	internal static void Spawn(NPC caster, Vector2 floor, int kind, int damage, int delay) {
		Projectile.NewProjectile(caster.GetSource_FromAI(), floor - new Vector2(0f, Size(kind).Y / 2f), Vector2.Zero,
			ModContent.ProjectileType<GroundHex>(), damage, 3f, Main.myPlayer, delay, kind);
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 120;
	}

	public override bool ShouldUpdatePosition() => false;

	private Color Glow => Kind == Ember ? new Color(255, 130, 40) : Kind == Hand ? new Color(180, 110, 255) : new Color(255, 215, 120);

	public override bool PreDraw(ref Color lightColor) {
		Point size = Size(Kind);
		Vector2 floor = Projectile.Center + new Vector2(0f, size.Y / 2f);
		if (Projectile.ai[0] > 0f) {
			DangerGlow.Mark(floor, Glow, size.X * 1.2f, size.Y);
			return false;
		}
		float fade = MathHelper.Clamp(Projectile.timeLeft / (float)Burst, 0f, 1f);
		Vector2 at = floor - Main.screenPosition;
		if (Kind == Quake)
			VfxArt.SoftRing(Main.spriteBatch, at, Glow, size.X / 2f * (1.2f - fade * 0.4f), 12f, fade, 0f, new Vector2(1f, 0.3f));
		else {
			VfxArt.Beam(Main.spriteBatch, at, at - new Vector2(0f, size.Y), Glow, size.X, 0.9f * fade);
			VfxArt.Beam(Main.spriteBatch, at, at - new Vector2(0f, size.Y * 0.8f), Color.White, size.X * 0.3f, 0.8f * fade);
		}
		DangerGlow.Halo(floor, Glow, size.X * 1.4f);
		return false;
	}

	public override bool CanHitPlayer(Player target) => Projectile.ai[0] <= 0f;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Point size = Size(Kind);
		return new Rectangle((int)Projectile.Center.X - size.X / 2, (int)Projectile.Center.Y - size.Y / 2, size.X, size.Y)
			.Intersects(targetHitbox);
	}

	public override void AI() {
		Point size = Size(Kind);
		Vector2 floor = Projectile.Center + new Vector2(0f, size.Y / 2f);
		if (Projectile.ai[0] > 0f) {
			if (--Projectile.ai[0] <= 0f) {
				Projectile.timeLeft = Burst;
				if (!Main.dedServ)
					SoundEngine.PlaySound(Kind == Ember ? SoundID.Item74 : SoundID.Item70, Projectile.Center);
			}
			else if (!Main.dedServ)
				VfxArt.SpawnDust(floor + new Vector2(Main.rand.NextFloat(-size.X, size.X) / 2f, -2f), new Vector2(0f, -1f),
					Dusty, default, 1.1f, ambient: false);
			return;
		}
		if (Main.dedServ)
			return;
		for (int i = 0; i < 6; i++)
			VfxArt.SpawnDust(floor + new Vector2(Main.rand.NextFloat(-size.X, size.X) / 2f, -Main.rand.NextFloat(size.Y)),
				new Vector2(0f, -2.5f), Dusty, default, Kind == Quake ? 1.2f : 1.7f, ambient: false);
	}
}
