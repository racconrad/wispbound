using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.VanillaEvents.Eternia;

// A wave of mana leaving the crystal both ways: it strikes each enemy it crosses and throws them back.
public class EterniaSweepProj : ModProjectile
{
	private const int Duration = 50;
	private const float Speed = 30f, Tall = 320f, Height = 600f;
	private static readonly Color Mana = new(90, 150, 255);

	private int Age => Duration - Projectile.timeLeft;
	private float Reach => Age * Speed;

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 4000;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Duration;
	}

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		if (!Main.dedServ) Look();
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (!EterniaSpells.Enemy(npc) || Math.Abs(npc.Center.Y - Projectile.Center.Y) > Height) continue;
			float distance = Math.Abs(npc.Center.X - Projectile.Center.X);
			if (distance > Reach || distance <= Reach - Speed) continue;
			int away = npc.Center.X < Projectile.Center.X ? -1 : 1;
			npc.GetGlobalNPC<EterniaCreatures>().Shove(away * EterniaLevel.SweepShove * (EterniaSpells.Boss(npc) ? 0.3f : 1f));
			npc.SimpleStrikeNPC(EterniaLevel.SweepDamage, away, knockBack: 8f);
		}
	}

	private void Look() {
		if (Age == 1) SoundEngine.PlaySound(SoundID.Item84, Projectile.Center);
		for (int side = -1; side <= 1; side += 2) {
			Vector2 front = Projectile.Center + new Vector2(side * Reach, 30f);
			for (int i = 0; i < 3; i++)
				new SparkParticle(front - new Vector2(0f, Main.rand.NextFloat(Tall * 0.6f)), new Vector2(side * 6f, -1f), Mana, 1.3f, 22, 0.9f).Emit();
		}
		if (Age % 12 == 0) VfxShake.Cue(Projectile.Center);
	}

	public override bool PreDraw(ref Color lightColor) {
		float fade = Math.Min(1f, Projectile.timeLeft / 14f);
		for (int side = -1; side <= 1; side += 2)
			for (int echo = 0; echo < 3; echo++) {
				Vector2 foot = Projectile.Center + new Vector2(side * (Reach - echo * 34f), 60f) - Main.screenPosition;
				Vector2 top = foot - new Vector2(-side * 40f, Tall - echo * 60f);
				float strength = fade * (1f - echo * 0.3f);
				VfxArt.Beam(Main.spriteBatch, foot, top, Mana, 54f - echo * 12f, strength * 0.8f);
				VfxArt.Beam(Main.spriteBatch, foot, top, Color.White, 12f, strength);
			}
		return false;
	}
}
