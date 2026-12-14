using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky.Weather;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Sparks gather on a point, then lightning strikes whoever stands there. ai[0] counts the warning down.</summary>
public class StormBolt : ModProjectile
{
	public const int WarningTicks = 60;
	private const int StrikeTicks = 12;
	private const int Height = 600;
	private const int Segments = 12;

	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 80;
		// A trap: it spares no one, players and creatures alike.
		Projectile.hostile = Projectile.friendly = Projectile.trap = true;
		Projectile.penetrate = -1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = WarningTicks + StrikeTicks;
		Projectile.aiStyle = -1;
	}

	public override bool ShouldUpdatePosition() => false;

	public override bool? CanDamage() => Projectile.ai[0] <= 0f ? null : false;

	// Creatures have far more life than a player for the same bolt.
	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 3f;

	public override void AI() {
		if (Projectile.ai[0] > 0f) {
			Projectile.ai[0]--;
			if (Projectile.ai[0] <= 0f)
				Strike();
			else if (!Main.dedServ) {
				Vector2 off = Main.rand.NextVector2CircularEdge(60f, 60f) * (0.3f + Projectile.ai[0] / WarningTicks);
				VfxArt.SpawnDust(Projectile.Center + off, -off / 14f, DustID.Electric, default, 0.8f, ambient: false);
			}
			return;
		}
		Lighting.AddLight(Projectile.Center, 0.6f, 0.8f, 1f);
	}

	private void Strike() {
		if (Main.dedServ)
			return;
		SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f }, Projectile.Center);
		if (VfxArt.Visible(Projectile.Center, 600f)) SkyWeather.Lightning(1f);
		for (int i = 0; i < 24; i++)
			VfxArt.SpawnDust(Projectile.Center, Main.rand.NextVector2Circular(7f, 7f), DustID.Electric, default, 1.2f, ambient: false);
	}

	private Vector2 Point(int i) {
		// Jagged but stable for the whole strike: the offset depends only on the bolt and the segment.
		float jag = i == Segments ? 0f : (float)Math.Sin((i * 7.3f + Projectile.identity) * 2.1f) * 22f;
		return Projectile.Center + new Vector2(jag, -Height * (1f - i / (float)Segments));
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Projectile.ai[0] > 0f)
			return false;
		float fade = Projectile.timeLeft / (float)StrikeTicks;
		for (int i = 0; i < Segments; i++) {
			Vector2 from = Point(i), step = Point(i + 1) - from;
			for (int layer = 0; layer < 2; layer++) {
				Color color = layer == 0 ? new Color(90, 150, 255, 0) * fade : new Color(235, 250, 255) * fade;
				Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, from - Main.screenPosition, new Rectangle(0, 0, 1, 1), color,
					step.ToRotation(), new Vector2(0f, 0.5f), new Vector2(step.Length(), layer == 0 ? 8f : 3f), 0);
			}
		}
		return false;
	}
}
