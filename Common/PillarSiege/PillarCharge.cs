using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Cutscenes;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.PillarSiege;

/// <summary>The notice of a pillar's attack: its light is drawn into it until the shots leave. Seen only.</summary>
// ai[0]: pillar NPC index, ai[1]: ticks.
public class PillarCharge : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 600;
		Projectile.hide = true;
	}

	public override bool? CanDamage() => false;

	public override void AI() {
		NPC pillar = Main.npc[(int)Projectile.ai[0]];
		int age = (int)++Projectile.localAI[0];
		int pillarKind = System.Array.FindIndex(Pillars.All, p => p.Npc == pillar.type);
		if (!pillar.active || pillarKind < 0 || age > Projectile.ai[1]) {
			Projectile.Kill();
			return;
		}
		Projectile.Center = pillar.Center;
		if (Main.dedServ) return;
		Color color = Pillars.All[pillarKind].Color;
		if (age == 1) SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.5f, Volume = 1.5f }, pillar.Center);
		if (age % 12 == 1) new RingParticle(pillar.Center, color, 340f, 80f, 20).Emit();
		for (int i = 0; i < 4; i++) {
			Vector2 from = pillar.Center + Main.rand.NextVector2CircularEdge(260f, 260f);
			new SparkParticle(from, (pillar.Center - from) / 18f, color, 1.2f, 18, 1f).Emit();
		}
		if (age == (int)Projectile.ai[1]) {
			new RingParticle(pillar.Center, color, 80f, 320f, 24).Emit();
			new GlowParticle(pillar.Center, Vector2.Zero, Color.White, 3f, 12).Emit();
			SoundEngine.PlaySound(SoundID.Item117, pillar.Center);
		}
		Lighting.AddLight(pillar.Center, color.ToVector3() * (1f + age / Projectile.ai[1]));
	}
}
