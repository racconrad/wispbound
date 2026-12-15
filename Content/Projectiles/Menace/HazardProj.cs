using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Menace;

internal enum Hazard { Rock, Lightning, Geyser }

// A danger of the place itself. It always warns first and only hurts afterwards.
public class HazardProj : ModProjectile
{
	private const int Warn = 75, StrikeTicks = 14, GeyserTicks = 45;
	private const float Sky = 640f, Column = 180f;

	private Hazard Kind => (Hazard)(int)Projectile.ai[0];
	private ref float Age => ref Projectile.localAI[0];
	private bool Live => Age > Warn;

	public override string Texture => "Terraria/Images/Item_" + ItemID.StoneBlock;

	public override void SetDefaults() {
		Projectile.width = 20;
		Projectile.height = 20;
		Projectile.hostile = true;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 600;
		Projectile.aiStyle = -1;
	}

	public override bool CanHitPlayer(Player target) => Live;

	public override bool? CanDamage() => Live ? null : false;

	public override void AI() {
		Age++;
		if (!Live) {
			Warning();
			return;
		}
		if (Age == Warn + 1) Start();
		if (Kind == Hazard.Rock) {
			Projectile.tileCollide = true;
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.35f, 12f);
			Projectile.rotation += 0.2f;
		}
		else if (Age > Warn + (Kind == Hazard.Lightning ? StrikeTicks : GeyserTicks)) Projectile.Kill();
		else if (Kind == Hazard.Geyser && !Main.dedServ)
			for (int i = 0; i < 4; i++)
				Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-10f, 10f), 0f), DustID.Torch,
					new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), -Main.rand.NextFloat(5f, 11f)), 0, default, 2f).noGravity = true;
	}

	private void Warning() {
		if (Main.dedServ) return;
		if (Age == 1) SoundEngine.PlaySound(Kind == Hazard.Geyser ? SoundID.Item20 : Kind == Hazard.Rock ? SoundID.Item69 : SoundID.Item93, Projectile.Center);
		int dust = Kind switch { Hazard.Rock => DustID.Stone, Hazard.Lightning => DustID.Electric, _ => DustID.Torch };
		if (Main.rand.NextBool(2)) {
			Vector2 way = Kind == Hazard.Rock ? new Vector2(0f, Main.rand.NextFloat(1f, 4f)) : new Vector2(0f, -Main.rand.NextFloat(0.5f, 2.5f));
			Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-14f, 14f), 0f), dust, way).noGravity = Kind != Hazard.Rock;
		}
	}

	private void Start() {
		if (Main.dedServ) return;
		if (Kind == Hazard.Lightning) SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
		else if (Kind == Hazard.Geyser) SoundEngine.PlaySound(SoundID.Item74, Projectile.Center);
	}

	// Lightning and geysers hurt along a column above the spot.
	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		if (Kind == Hazard.Rock) return null;
		float height = Kind == Hazard.Lightning ? Sky : Column;
		return new Rectangle((int)Projectile.Center.X - 14, (int)(Projectile.Center.Y - height), 28, (int)height).Intersects(targetHitbox);
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) {
		if (Kind == Hazard.Geyser) target.AddBuff(BuffID.OnFire, 180);
		else if (Kind == Hazard.Lightning) target.AddBuff(BuffID.Electrified, 60);
	}

	public override void OnKill(int timeLeft) {
		if (Kind != Hazard.Rock || Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
		for (int i = 0; i < 14; i++) Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
	}

	public override bool PreDraw(ref Color lightColor) {
		if (!Live) return false;
		if (Kind == Hazard.Lightning)
			ResonanceVisualSystem.PixelBolt(Main.spriteBatch, Projectile.Center - new Vector2(0f, Sky), Projectile.Center,
				(int)Age / 3, new Color(255, 240, 130), 1f);
		else if (Kind == Hazard.Rock) {
			Texture2D stone = TextureAssets.Projectile[Type].Value;
			Vector2 at = Projectile.Center - Main.screenPosition;
			Main.EntitySpriteDraw(stone, at, null, lightColor, Projectile.rotation, stone.Size() / 2f, 1.6f, SpriteEffects.None);
		}
		return false;
	}
}
