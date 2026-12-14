using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.VanillaEvents.Eternia;

// The crystal's great ray on one boss: it gathers overhead, then takes a share of the boss's life. ai[0]: the boss.
public class EterniaLaserProj : ModProjectile
{
	private const int Charge = 45, Fire = 36;
	private const float Height = 900f, Width = 150f;
	private static readonly Color Violet = new(170, 90, 255), Sky = new(110, 190, 255);

	private int Age => Charge + Fire - Projectile.timeLeft;
	private NPC Target => Main.npc[(int)Projectile.ai[0]];

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 4000;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Charge + Fire;
	}

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		if (Target.active) Projectile.Center = Target.Center;
		if (!Main.dedServ) Look();
		if (Age != Charge || Main.netMode == NetmodeID.MultiplayerClient || !EterniaSpells.Enemy(Target)) return;
		// Half the defense is added back so the ray really takes its share.
		Target.SimpleStrikeNPC(Target.lifeMax * EterniaLevel.LaserPercent / 100 + Target.defense / 2, 0);
	}

	private void Look() {
		Vector2 source = Projectile.Center - new Vector2(0f, Height * 0.45f);
		if (Age == 1) SoundEngine.PlaySound(SoundID.Item15 with { Volume = 1.2f }, Projectile.Center);
		if (Age < Charge) {
			for (int i = 0; i < 4; i++) {
				Vector2 from = Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(60f, 150f);
				new SparkParticle(source + from, -from / 14f, i % 2 == 0 ? Violet : Sky, 1.3f, 18, 0.97f).Emit();
			}
			return;
		}
		if (Age == Charge) {
			SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
			VfxShake.BossDeath(Projectile.Center);
			new RingParticle(Projectile.Center, Sky, 10f, 220f, 30).Emit();
		}
		for (int i = 0; i < 5; i++)
			new SparkParticle(Projectile.Center, Main.rand.NextVector2Circular(12f, 7f), i % 2 == 0 ? Violet : Sky, 1.4f, 26, 0.92f).Emit();
		Lighting.AddLight(Projectile.Center, 0.8f, 0.6f, 1.4f);
	}

	public override bool PreDraw(ref Color lightColor) {
		Vector2 foot = Projectile.Center - Main.screenPosition, top = foot - new Vector2(0f, Height);
		var sb = Main.spriteBatch;
		if (Age < Charge) {
			// A thin thread marks where it will fall.
			VfxArt.Beam(sb, top, foot, Violet, 4f, Age / (float)Charge);
			VfxArt.Flare(sb, foot - new Vector2(0f, Height * 0.45f), Sky, 0f, new Vector2(30f + Age * 2f), Age / (float)Charge);
			return false;
		}
		float fired = (Age - Charge) / (float)Fire;
		float open = Math.Min(1f, fired * 6f) * (1f - fired * fired);
		float wide = Width * open * (1f + 0.08f * MathF.Sin(Age * 0.9f));
		VfxArt.Beam(sb, top, foot, Violet, wide, 0.7f);
		VfxArt.Beam(sb, top, foot, Sky, wide * 0.6f, 0.9f);
		VfxArt.Beam(sb, top, foot, Color.White, wide * 0.25f, 1f);
		VfxArt.Flare(sb, foot, Color.White, 0f, new Vector2(wide * 2.2f, wide), 0.9f);
		return false;
	}
}
