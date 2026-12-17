using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Reworks;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons.Oddities;

public class ExpressionHeld : ModProjectile
{
	private const int Most = 140;
	private readonly List<(float X, float Y)> points = [];
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 2;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		Projectile.Center = owner.Center;
		if (owner.channel && !owner.dead) {
			Projectile.timeLeft = 2;
			owner.itemTime = owner.itemAnimation = 2;
			if (Projectile.owner == Main.myPlayer && points.Count < Most && (points.Count == 0 || Vector2.Distance(Main.MouseWorld, new Vector2(points[^1].X, points[^1].Y)) >= 6f))
				points.Add((Main.MouseWorld.X, Main.MouseWorld.Y));
			if (Projectile.owner == Main.myPlayer && Main.rand.NextBool(2)) PixelFx.Rise(Main.MouseWorld, new Color(150, 120, 255), 1, 4);
			return;
		}
		if (Projectile.owner == Main.myPlayer) Release(owner);
		Projectile.Kill();
	}

	private void Release(Player owner) {
		if (points.Count == 0) return;
		var source = Projectile.GetSource_FromThis();
		var (cx, cy, radius) = StrokeShape.Centre(points);
		Vector2 centre = new(cx, cy), from = new(points[0].X, points[0].Y), to = new(points[^1].X, points[^1].Y);
		Vector2 aim = (to - from).SafeNormalize(new Vector2(owner.direction, 0f));
		float size = MathHelper.Clamp(radius * 1.3f, 60f, 170f);
		int damage = Projectile.damage;
		void Ink(int mode, Vector2 at, Vector2 velocity, int dmg, float extra = 0f) =>
			Projectile.NewProjectile(source, at, velocity, ModContent.ProjectileType<InkSpell>(), dmg, 4f, owner.whoAmI, mode, extra);
		switch (StrokeShape.Classify(points)) {
			case Shape.Circle:
				// A loop nobody could tell from a compass is worth twice, and a townsperson inside one is mended.
				bool giotto = points.Count >= 24 && StrokeShape.Roundness(points) < 0.05f;
				Ink(0, centre, Vector2.Zero, damage * 14 / 10 * (giotto ? 2 : 1), MathHelper.Clamp(radius, 50f, 170f));
				if (giotto) Say(owner, "Giotto", new Color(255, 225, 120));
				foreach (NPC npc in Main.ActiveNPCs)
					if (npc.townNPC && npc.Distance(centre) < radius && npc.life < npc.lifeMax) {
						npc.life = System.Math.Min(npc.lifeMax, npc.life + 60);
						npc.HealEffect(60);
						npc.netUpdate = true;
					}
				break;
			case Shape.Line:
				Ink(1, owner.Center, aim * 18f, damage * 12 / 10);
				break;
			case Shape.Zigzag:
				for (int i = -2; i <= 2; i++) Ink(2, owner.Center, aim.RotatedBy(i * 0.3f) * 9f, damage * 7 / 10);
				break;
			case Shape.Triangle:
				// Drawn high above you it is the eye on the pyramid, and it works twice as hard.
				bool eye = cy < owner.Center.Y - 320f;
				Ink(4, centre, Vector2.Zero, damage * 4 / 10, eye ? 1f : 0f);
				if (eye) Say(owner, "Illuminati", new Color(255, 225, 120));
				break;
			case Shape.Square:
				Ink(5, centre, Vector2.Zero, damage * 5 / 10, size);
				break;
			case Shape.Spiral:
				Ink(6, centre, Vector2.Zero, damage * 35 / 100, size);
				break;
			case Shape.Star:
				for (int i = 0; i < 8; i++) {
					Vector2 from2 = centre + new Vector2(Main.rand.NextFloat(-160f, 160f), -650f - i * 40f);
					Projectile.NewProjectile(source, from2, (centre + Main.rand.NextVector2Circular(70f, 20f) - from2).SafeNormalize(Vector2.UnitY) * 13f,
						ModContent.ProjectileType<SeekerBolt>(), damage * 8 / 10, 3f, owner.whoAmI, 0f, 0f);
				}
				break;
			default:
				// Every third scribble is a masterpiece.
				if (owner.GetModPlayer<ReworkPlayer>().Every(1 << 23, 3)) {
					Ink(0, to, Vector2.Zero, damage * 5, 150f);
					Say(owner, "Picasso", new Color(255, 120, 200));
				}
				else Ink(3, to, Vector2.Zero, damage * 4 / 10);
				break;
		}
		SoundEngine.PlaySound(SoundID.Item29, owner.Center);
	}

	private static void Say(Player owner, string key, Color color) =>
		CombatText.NewText(owner.Hitbox, color, Language.GetTextValue("Mods.Wispbound.Oddities." + key), true);

	// The stroke shows as ink while it is drawn, for the one drawing it: a line of dark violet blocks with a bright wet tip.
	public override bool PreDraw(ref Color lightColor) {
		for (int i = 1; i < points.Count; i++)
			PixelFx.Line(Main.spriteBatch, new Vector2(points[i - 1].X, points[i - 1].Y) - Main.screenPosition, new Vector2(points[i].X, points[i].Y) - Main.screenPosition,
				new Color(50, 25, 110), new Color(95, 65, 190), 1);
		if (points.Count > 0) PixelFx.Block(Main.spriteBatch, new Vector2(points[^1].X, points[^1].Y) - Main.screenPosition, new Color(190, 170, 255), 2);
		return false;
	}
}
