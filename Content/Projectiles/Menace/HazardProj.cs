using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Menace;

internal enum Hazard { Rock, Lightning, Geyser, Icicle, Prism, Blood, SandSpout, Spore, Void }

// A danger of the place itself. It always warns first and only hurts afterwards.
public class HazardProj : ModProjectile
{
	private const int Warn = 75, StrikeTicks = 14, GeyserTicks = 45;
	private const float Sky = 640f, Column = 180f;

	private Hazard Kind => (Hazard)(int)Projectile.ai[0];
	private ref float Age => ref Projectile.localAI[0];
	private bool Live => Age > Warn;

	internal static bool Falls(Hazard kind) => kind is Hazard.Rock or Hazard.Icicle or Hazard.Prism or Hazard.Blood;

	private static int Matter(Hazard kind) => kind switch {
		Hazard.Rock => DustID.Stone,
		Hazard.Icicle => DustID.IceTorch,
		Hazard.Prism => DustID.PinkFairy,
		Hazard.Blood => DustID.Blood,
		Hazard.Lightning => DustID.Electric,
		Hazard.SandSpout => DustID.Sand,
		Hazard.Spore => DustID.JungleSpore,
		Hazard.Void => DustID.Shadowflame,
		_ => DustID.Torch,
	};

	private static int Body(Hazard kind) => kind switch {
		Hazard.Icicle => ItemID.IceBlock,
		Hazard.Prism => ItemID.CrystalShard,
		Hazard.Blood => ItemID.Ichor,
		_ => ItemID.StoneBlock,
	};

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
		if (Falls(Kind)) {
			Projectile.tileCollide = true;
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.35f, 12f);
			Projectile.rotation += 0.2f;
		}
		else if (Age > Warn + (Kind == Hazard.Lightning ? StrikeTicks : GeyserTicks)) Projectile.Kill();
		else if (Kind != Hazard.Lightning && !Main.dedServ)
			for (int i = 0; i < 4; i++)
				Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-10f, 10f), 0f), Matter(Kind),
					new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), -Main.rand.NextFloat(5f, 11f)), 0, default, 2f).noGravity = true;
	}

	private void Warning() {
		if (Main.dedServ) return;
		if (Age == 1) SoundEngine.PlaySound(Falls(Kind) ? SoundID.Item69 : Kind == Hazard.Lightning ? SoundID.Item93 : SoundID.Item20, Projectile.Center);
		int dust = Matter(Kind);
		if (Main.rand.NextBool(2)) {
			Vector2 way = Falls(Kind) ? new Vector2(0f, Main.rand.NextFloat(1f, 4f)) : new Vector2(0f, -Main.rand.NextFloat(0.5f, 2.5f));
			Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-14f, 14f), 0f), dust, way).noGravity = !Falls(Kind);
		}
	}

	private void Start() {
		if (Main.dedServ) return;
		if (Kind == Hazard.Lightning) SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
		else if (!Falls(Kind)) SoundEngine.PlaySound(SoundID.Item74, Projectile.Center);
	}

	// Lightning and geysers hurt along a column above the spot.
	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		if (Falls(Kind)) return null;
		float height = Kind == Hazard.Lightning ? Sky : Column;
		return new Rectangle((int)Projectile.Center.X - 14, (int)(Projectile.Center.Y - height), 28, (int)height).Intersects(targetHitbox);
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) {
		(int buff, int time) = Kind switch {
			Hazard.Geyser => (BuffID.OnFire, 180),
			Hazard.Lightning => (BuffID.Electrified, 60),
			Hazard.Icicle => (BuffID.Chilled, 90),
			Hazard.Blood => (BuffID.Bleeding, 240),
			Hazard.SandSpout => (BuffID.Slow, 90),
			Hazard.Spore => (BuffID.Poisoned, 240),
			Hazard.Void => (BuffID.Weak, 240),
			_ => (0, 0),
		};
		if (buff > 0) target.AddBuff(buff, time);
	}

	public override void OnKill(int timeLeft) {
		if (!Falls(Kind) || Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
		for (int i = 0; i < 14; i++) Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, Matter(Kind));
	}

	public override bool PreDraw(ref Color lightColor) {
		if (!Live) return false;
		if (Kind == Hazard.Lightning)
			ResonanceVisualSystem.PixelBolt(Main.spriteBatch, Projectile.Center - new Vector2(0f, Sky), Projectile.Center,
				(int)Age / 3, new Color(255, 240, 130), 1f);
		else if (Falls(Kind)) {
			Main.instance.LoadItem(Body(Kind));
			Texture2D stone = TextureAssets.Item[Body(Kind)].Value;
			Vector2 at = Projectile.Center - Main.screenPosition;
			Main.EntitySpriteDraw(stone, at, null, lightColor, Projectile.rotation, stone.Size() / 2f, 1.6f, SpriteEffects.None);
		}
		return false;
	}
}
