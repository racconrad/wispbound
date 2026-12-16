using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss;

/// <summary>What a mechanical boss leaves behind while it charges. Seen only.</summary>
// ai[0]: boss index, ai[1]: ticks, ai[2]: look.
public class MechTrail : ModProjectile
{
	public enum Look { Destroyer, Retinazer, Spazmatism, Prime }

	private const int Ghosts = 6;
	private readonly Vector2[] past = new Vector2[Ghosts];

	private Look Style => (Look)(int)Projectile.ai[2];
	private NPC Boss => Main.npc[(int)Projectile.ai[0]];
	private Color Tone => Style switch {
		Look.Destroyer => new Color(120, 200, 255),
		Look.Retinazer => new Color(255, 50, 50),
		Look.Spazmatism => new Color(120, 255, 60),
		_ => new Color(255, 210, 120),
	};

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 2000;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 600;
	}

	public override bool ShouldUpdatePosition() => false;

	public override bool? CanDamage() => false;

	public override void AI() {
		NPC boss = Boss;
		if (!boss.active || ++Projectile.localAI[0] > Projectile.ai[1]) {
			Projectile.Kill();
			return;
		}
		Projectile.Center = boss.Center;
		if (Main.dedServ) return;
		if (Projectile.localAI[0] == 1f) Wave();
		for (int i = Ghosts - 1; i > 0; i--) past[i] = past[i - 1];
		past[0] = boss.Center;
		for (int i = 0; i < 4; i++)
			new SparkParticle(boss.Center + Main.rand.NextVector2Circular(boss.width / 2f, boss.height / 2f), -boss.velocity * 0.2f, Tone, 1.1f, 20, 0.92f).Emit();
		if (Style != Look.Destroyer || Projectile.localAI[0] % 4 != 0) return;
		foreach (NPC segment in Main.ActiveNPCs)
			if (segment.type == NPCID.TheDestroyerBody && segment.realLife == boss.whoAmI && Main.rand.NextBool(5))
				new SparkParticle(segment.Center, Main.rand.NextVector2Circular(5f, 5f), Tone, 1f, 18, 0.9f).Emit();
	}

	private void Wave() {
		new RingParticle(Projectile.Center, Tone, 20f, 180f, 22).Emit();
		new GlowParticle(Projectile.Center, Vector2.Zero, Tone, 2f, 14).Emit();
		VfxShake.At(Projectile.Center, 6f, 0.2f, 1800f);
	}

	public override void OnKill(int timeLeft) {
		if (!Main.dedServ && Boss.active) Wave();
	}

	// Fading copies of the boss where it has just been; the worm has its sparks instead.
	public override bool PreDraw(ref Color lightColor) {
		if (Style == Look.Destroyer || !Boss.active) return false;
		NPC boss = Boss;
		Texture2D texture = TextureAssets.Npc[boss.type].Value;
		for (int i = Ghosts - 1; i > 0; i--)
			if (past[i] != Vector2.Zero)
				Main.spriteBatch.Draw(texture, past[i] - Main.screenPosition, boss.frame, Tone * (0.5f * (1f - i / (float)Ghosts)), boss.rotation,
					boss.frame.Size() / 2f, boss.scale, SpriteEffects.None, 0f);
		return false;
	}
}
