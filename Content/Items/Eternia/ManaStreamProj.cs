using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Items.Eternia;

// Only the sight of mana arcing into a coffer. ai[0], ai[1]: the coffer's mouth; ai[2]: how many.
public class ManaStreamProj : ModProjectile
{
	private const int Flight = 34;
	private static readonly Color Mana = new(120, 255, 160);

	private Vector2 Mouth => new(Projectile.ai[0], Projectile.ai[1]);

	public override string Texture => "Terraria/Images/Item_" + ItemID.DD2EnergyCrystal;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Flight;
	}

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		if (Projectile.localAI[0] == 0f) (Projectile.localAI[0], Projectile.localAI[1]) = (Projectile.Center.X, Projectile.Center.Y);
		float t = 1f - (Projectile.timeLeft - 1) / (float)Flight;
		Vector2 from = new(Projectile.localAI[0], Projectile.localAI[1]);
		Projectile.Center = Vector2.Lerp(from, Mouth, t * t) - new Vector2(0f, MathF.Sin(MathHelper.Pi * t) * 70f);
		Projectile.rotation += 0.2f;
		if (Main.dedServ) return;
		if (Projectile.timeLeft % 4 == 0)
			new SparkParticle(Projectile.Center, Main.rand.NextVector2Circular(0.6f, 0.6f), Mana, 0.8f, 20, 0.95f).Emit();
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.35f, MaxInstances = 2 }, Mouth);
		CombatText.NewText(new Rectangle((int)Mouth.X - 8, (int)Mouth.Y - 24, 16, 8), Mana, "+" + (int)Projectile.ai[2]);
		for (int i = 0; i < 3; i++)
			new SparkParticle(Mouth, Main.rand.NextVector2CircularEdge(2f, 1.5f), Mana, 0.8f, 18, 0.9f).Emit();
	}
}
