using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Secrets;

/// <summary>The wishing tree answering: splash, a breath of leaves and light, and the words over the crown. Seen only.</summary>
// ai[0]: index in Keys, ai[1]: Quiet, Prize or Joke. The server spawns it; every client plays it.
public class WellBreath : ModProjectile
{
	internal const int Quiet = 0, Prize = 1, Joke = 2;

	internal static readonly List<string> Keys = [.. System.Enum.GetNames<Wish>(), "RestDay", "RestNight"];

	private const float Range = 2400f;

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 90;
		Projectile.hide = true;
	}

	public override bool? CanDamage() => false;

	public override void AI() {
		int age = (int)++Projectile.localAI[0];
		if (Main.dedServ || Main.LocalPlayer.Distance(Projectile.Center) > Range) return;
		bool breath = Projectile.ai[1] != Quiet;
		WellSite.Find(Projectile.Center.ToTileCoordinates(), out Rectangle area);
		Vector2 crown = area.Width > 0 ? WellTree.CrownAt(area) : Projectile.Center;
		if (age == 1) Splash(area);
		if (breath && age <= 24) Leaves(crown);
		if (breath && age <= 40) Gold();
	}

	private void Splash(Rectangle area) {
		SoundEngine.PlaySound(SoundID.Splash, Projectile.Center);
		if (Projectile.ai[1] != Quiet) SoundEngine.PlaySound(Projectile.ai[1] == Joke ? SoundID.Item16 : SoundID.Item29, Projectile.Center);
		new RingParticle(Projectile.Center, new Color(170, 225, 255), 6f, 40f, 26).Emit();
		for (int i = 0; i < 14; i++)
			Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-10f, 10f), 0f), DustID.Water,
				new Vector2(Main.rand.NextFloat(-2f, 2f), -Main.rand.NextFloat(2f, 6f)), 0, default, 1.3f);
		string text = Language.GetTextValue("Mods.Wispbound.Well." + Keys[(int)Projectile.ai[0]]);
		Color color = Projectile.ai[1] == Prize ? new Color(255, 225, 130) : new Color(150, 210, 255);
		Rectangle over = area.Width > 0 ? new Rectangle(area.X * 16, area.Y * 16, area.Width * 16, 32) : Projectile.Hitbox;
		ChatNotice.Popup(text, color, over);
	}

	// The crown shakes loose a burst of leaves that then drift down.
	private static void Leaves(Vector2 crown) {
		for (int i = 0; i < 3; i++) {
			Vector2 from = crown + Main.rand.NextVector2Circular(110f, 60f);
			Dust.NewDustPerfect(from, DustID.Grass, new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), -Main.rand.NextFloat(0.5f, 3f)), 0, default, 1.2f).noGravity = false;
		}
	}

	private void Gold() {
		if (Main.GameUpdateCount % 2 != 0) return;
		Vector2 from = Projectile.Center + new Vector2(Main.rand.NextFloat(-14f, 14f), 8f);
		new SparkParticle(from, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -Main.rand.NextFloat(3f, 6f)), new Color(255, 215, 110), 1f, 50, 0.98f, -0.04f).Emit();
	}
}
