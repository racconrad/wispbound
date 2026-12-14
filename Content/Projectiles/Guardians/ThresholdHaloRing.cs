using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Accessories;

namespace Wispbound.Content.Projectiles.Guardians;

// The ring of the halo. ai[0] colour; ai[1] hidden. A projectile so other players see it too.
public partial class ThresholdHaloRing : ModProjectile
{
	private const int TurnTicks = 360;
	private Color shown;

	public HaloLight Light => HaloLight.All[(int)Projectile.ai[0] % HaloLight.All.Length];

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.netImportant = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 2;
	}

	public override bool? CanDamage() => false;

	public override bool? CanCutTiles() => false;

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		ThresholdHaloPlayer halo = owner.GetModPlayer<ThresholdHaloPlayer>();
		if (Projectile.owner == Main.myPlayer) {
			if (!halo.Worn || owner.dead) return;
			Projectile.timeLeft = 2;
			if (Projectile.ai[1] != (halo.Hidden ? 1f : 0f)) {
				Projectile.ai[1] = halo.Hidden ? 1f : 0f;
				Projectile.netUpdate = true;
			}
			if (++Projectile.localAI[0] >= TurnTicks) {
				Projectile.localAI[0] = 0f;
				// Always a different colour from the current one.
				Projectile.ai[0] = (Projectile.ai[0] + Main.rand.Next(1, HaloLight.All.Length)) % HaloLight.All.Length;
				Projectile.netUpdate = true;
			}
		}
		else if (owner.active && !owner.dead) Projectile.timeLeft = 2;
		Projectile.Center = owner.MountedCenter + new Vector2(0f, owner.gfxOffY);

		if (Main.dedServ) return;
		if (shown != Light.Color) Turn();
		if (Projectile.ai[1] == 1f) return;
		Lighting.AddLight(Projectile.Center, Light.Color.ToVector3() * 0.8f);
		if (Main.rand.NextBool(6))
			new GlowParticle(Projectile.Center + Main.rand.NextVector2CircularEdge(46f, 18f), -Vector2.UnitY * 0.7f, Light.Color, 0.4f, 30).Emit();
	}

	private void Turn() {
		bool first = shown == default;
		shown = Light.Color;
		if (first || Projectile.ai[1] == 1f || !VfxArt.Visible(Projectile.Center, 120f)) return;
		SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.35f, Pitch = 0.5f }, Projectile.Center);
		new RingParticle(Projectile.Center, shown, 14f, 70f, 22).Emit();
		for (int i = 0; i < 10; i++)
			new SparkParticle(Projectile.Center, (i * MathHelper.TwoPi / 10f).ToRotationVector2() * 5f, shown, 0.9f, 20).Emit();
	}
}
