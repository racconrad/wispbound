using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Marble.Innocent;

// A reflection of the Last Innocent cast from under her veil: a gold copy of her body that stands beside the prey,
// turns its lane toward them for ai[0] ticks, lunges through and fades. ai[2]: the boss.
public sealed class InnocentEcho : ModProjectile
{
	private const int Dash = 26, Fade = 14;
	public override string Texture => "Terraria/Images/Projectile_14";
	private float Age => Projectile.localAI[0];
	private float Tell => Projectile.ai[0];
	private NPC Boss => Main.npc[(int)Projectile.ai[2]];

	public override void SetDefaults() {
		Projectile.width = 40;
		Projectile.height = 90;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 600;
	}

	public override bool CanHitPlayer(Player target) => Age >= Tell && Age < Tell + Dash;

	public override void AI() {
		Projectile.localAI[0]++;
		if (!Boss.active || Boss.ModNPC is not LastInnocent) { Projectile.Kill(); return; }
		Player prey = Main.player[Boss.target];
		if ((int)Age == 1 && !Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.2f, Volume = 0.5f, MaxInstances = 4 }, Projectile.Center);
			new RingParticle(Projectile.Center, LastInnocent.GoldLight, 10f, 90f, 16).Emit();
			for (int i = 0; i < 10; i++)
				new WispOrbParticle(Projectile.Center + Main.rand.NextVector2Circular(30f, 60f), new Vector2(0f, -1f), LastInnocent.GoldLight, 3f, 24).Emit();
		}
		if (Age < Tell) {
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation = (prey.Center - Projectile.Center).ToRotation();
			return;
		}
		if ((int)Age == (int)Tell) {
			Projectile.velocity = Projectile.rotation.ToRotationVector2() * 16f;
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.3f, Volume = 0.8f, MaxInstances = 4 }, Projectile.Center);
				VfxShake.Directional(Projectile.Center, Projectile.velocity, 3f);
			}
		}
		if (Age >= Tell + Dash) Projectile.velocity *= 0.8f;
		if (!Main.dedServ && Age < Tell + Dash) new WispOrbParticle(Projectile.Center + Main.rand.NextVector2Circular(20f, 50f), -Projectile.velocity * 0.1f, LastInnocent.GoldLight, 3f, 16).Emit();
		if (Age >= Tell + Dash + Fade) Projectile.Kill();
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Age < Tell)
			WarnLine.Draw(Main.spriteBatch, Projectile.Center - Main.screenPosition, Projectile.Center + Projectile.rotation.ToRotationVector2() * 560f - Main.screenPosition,
				LastInnocent.GoldLight, Age / Tell, WarnStyle.Lane);
		float alpha = System.Math.Min(1f, Age / 12f) * (Age > Tell + Dash ? 1f - (Age - Tell - Dash) / Fade : 1f);
		if (Boss.ModNPC is LastInnocent innocent) innocent.DrawEcho(Main.spriteBatch, Projectile.Center, alpha);
		return false;
	}
}
