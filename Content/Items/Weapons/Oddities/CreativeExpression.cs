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

// Hold and draw on the world; let go and what you drew happens: a loop bursts, a line is a spear, a zigzag is a storm, a scribble is a blot.
public class CreativeExpression : OddityStaff
{
	protected override int Look => ItemID.WaterBolt;

	public override void SetDefaults() {
		Cast(74, 24, 30, 10, SoundID.Item8);
		Item.channel = true;
		Item.noUseGraphic = true;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.shoot = ModContent.ProjectileType<ExpressionHeld>();
		Item.shootSpeed = 0f;
	}

	public override void AddRecipes() => Forge(ItemID.SoulofSight, ItemID.BlackInk, 6).AddIngredient(ItemID.Silk, 15).Register();
}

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
			if (Projectile.owner == Main.myPlayer && Main.rand.NextBool(2)) WeaponFx.Rise(Main.MouseWorld, new Color(150, 120, 255), 1, 4);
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

	// The stroke shows as ink while it is drawn, for the one drawing it.
	public override bool PreDraw(ref Color lightColor) {
		for (int i = 0; i < points.Count; i++) {
			Vector2 at = new Vector2(points[i].X, points[i].Y) - Main.screenPosition;
			if (i > 0) VfxArt.Line(Main.spriteBatch, new Vector2(points[i - 1].X, points[i - 1].Y) - Main.screenPosition, at, new Color(110, 80, 220), 5f, 0.9f);
			VfxTextures.Bloom(Main.spriteBatch, at, new Color(150, 120, 255), 7f, 0.8f);
		}
		return false;
	}
}

// What the drawing becomes. ai0: 0 burst, 1 spear, 2 seeking bolt, 3 blot, 4 turret, 5 box, 6 whirl; ai1: the size, or for the turret 1 when it is the eye.
public class InkSpell : ModProjectile
{
	private static readonly Color Ink = new(120, 90, 230), Gold = new(255, 225, 120);
	private int Mode => (int)Projectile.ai[0];
	private Color Tint => Mode == 4 && Projectile.ai[1] > 0f ? Gold : Ink;
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 150;
		Projectile.ignoreWater = true;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	private void Stay(int size, int life, int cooldown = -1) {
		if (size > 0) Projectile.Resize(size, size);
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = life;
		Projectile.localNPCHitCooldown = cooldown;
	}

	public override void OnSpawn(Terraria.DataStructures.IEntitySource source) {
		switch (Mode) {
			case 0:
				Stay((int)Projectile.ai[1] * 2, 14);
				WeaponFx.Pop(Projectile.Center, Ink, Projectile.ai[1] / 40f, 16);
				break;
			case 1:
				Projectile.penetrate = 6;
				Projectile.timeLeft = 60;
				break;
			case 3:
				Stay(0, 12);
				WeaponFx.Pop(Projectile.Center, Ink, 0.8f, 6);
				break;
			case 4:
				Stay(28, Projectile.ai[1] > 0f ? 720 : 360);
				Projectile.friendly = false;
				break;
			case 5:
				Stay((int)Projectile.ai[1] * 2, 180, 20);
				WeaponFx.Pop(Projectile.Center, Ink, Projectile.ai[1] / 40f, 12);
				break;
			case 6:
				Stay(140, 150, 15);
				break;
		}
	}

	private NPC Nearest(float reach) {
		NPC best = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < reach && (best == null || npc.Distance(Projectile.Center) < best.Distance(Projectile.Center))) best = npc;
		return best;
	}

	public override void AI() {
		switch (Mode) {
			case 2 when Projectile.timeLeft < 130:
				NPC target = Nearest(450f);
				if (target != null) Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * 12f, 0.1f);
				break;
			case 4:
				Projectile.rotation += 0.04f;
				if (Projectile.timeLeft % 8 == 0) WeaponFx.Gather(Projectile.Center, Tint, 50f, 1);
				NPC prey = Nearest(700f);
				if (prey != null && Projectile.owner == Main.myPlayer && Projectile.timeLeft % (Projectile.ai[1] > 0f ? 11 : 22) == 0)
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.DirectionTo(prey.Center) * 11f, Projectile.type, Projectile.damage, 2f, Projectile.owner, 2f);
				break;
			case 5:
				foreach (NPC npc in Main.ActiveNPCs)
					if (!npc.boss && npc.knockBackResist > 0f && npc.Hitbox.Intersects(Projectile.Hitbox)) npc.velocity *= 0.85f;
				if (Main.rand.NextBool(2))
					VfxArt.SpawnDust(Projectile.Center + (Main.rand.NextBool() ? new Vector2(Main.rand.NextFloat(-0.5f, 0.5f) * Projectile.width, Main.rand.NextBool() ? -0.5f : 0.5f * Projectile.height)
						: new Vector2(Main.rand.NextBool() ? -0.5f : 0.5f * Projectile.width, Main.rand.NextFloat(-0.5f, 0.5f) * Projectile.height)), Vector2.Zero, DustID.TintableDustLighted, Ink, 1.2f);
				break;
			case 6:
				Projectile.rotation += 0.2f;
				WeaponFx.Gather(Projectile.Center, Ink, 220f, 2);
				foreach (NPC npc in Main.ActiveNPCs)
					if (!npc.boss && !npc.friendly && npc.knockBackResist > 0f && npc.Distance(Projectile.Center) < 320f)
						npc.velocity += (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * 0.9f * npc.knockBackResist;
				break;
		}
		if (Mode is 1 or 2) WeaponFx.Trail(Projectile, Tint, Mode == 1 ? 1.6f : 1f);
		else if (Mode is 3 or 4) VfxArt.SpawnDust(Projectile.Center, Vector2.Zero, DustID.TintableDustLighted, Tint, Mode == 3 ? 1.6f : 1.1f);
		Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.4f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		WeaponFx.Pop(target.Center, Tint, 0.7f, 5);
		if (Mode != 5) return;
		target.AddBuff(BuffID.Slow, 90);
		target.AddBuff(BuffID.Confused, 60);
	}

	// The whirl ends with a burst.
	public override void OnKill(int timeLeft) {
		if (Mode == 6 && Projectile.owner == Main.myPlayer)
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, Projectile.type, Projectile.damage * 4, 6f, Projectile.owner, 0f, 110f);
	}

	public override bool PreDraw(ref Color lightColor) {
		var sb = Main.spriteBatch;
		Vector2 at = Projectile.Center - Main.screenPosition;
		switch (Mode) {
			case 4:
				for (int i = 0; i < 3; i++)
					VfxArt.Line(sb, at + (Projectile.rotation + i * MathHelper.TwoPi / 3f).ToRotationVector2() * 28f, at + (Projectile.rotation + (i + 1) * MathHelper.TwoPi / 3f).ToRotationVector2() * 28f, Tint, 5f, 0.9f);
				VfxTextures.Bloom(sb, at, Tint, 10f, 0.9f);
				break;
			case 5:
				Vector2 half = new Vector2(Projectile.width, Projectile.height) / 2f;
				Vector2[] corner = [-half, new(half.X, -half.Y), half, new(-half.X, half.Y)];
				for (int i = 0; i < 4; i++) VfxArt.Line(sb, at + corner[i], at + corner[(i + 1) % 4], Ink * 0.8f, 4f, 0.9f);
				break;
			case 6:
				for (int i = 0; i < 16; i++) {
					float turn = Projectile.rotation + i * 0.55f;
					VfxTextures.Bloom(sb, at + turn.ToRotationVector2() * (70f - i * 4f), Ink, 8f, 0.9f);
				}
				VfxTextures.Bloom(sb, at, new Color(40, 20, 90), 26f, 1f);
				break;
			case not 0:
				VfxTextures.Bloom(sb, at, Ink, Mode == 1 ? 18f : 12f, 0.9f);
				break;
		}
		return false;
	}
}
