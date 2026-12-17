using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Weapons.Oddities;

// Throws six dice. Each one lands, shows its number and goes off by it: a one heals you, a six is a jackpot.
public class DiceStormSceptre : OddityStaff
{
	public override void SetDefaults() {
		Cast(58, 26, 40, 10, SoundID.Item8, ItemRarityID.LightPurple);
		Item.shoot = ModContent.ProjectileType<DiceProj>();
		Item.shootSpeed = 10f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		for (int i = 0; i < 6; i++)
			Projectile.NewProjectile(source, position, velocity.RotatedBy((i - 2.5f) * 0.16f) * Main.rand.NextFloat(0.85f, 1.15f), type, damage, knockback, player.whoAmI, Main.rand.Next(1, 7));
		return false;
	}

	public override void AddRecipes() => Forge(ItemID.SoulofLight, ItemID.Diamond, 6).Register();
}

// ai0: the roll, one to six.
public class DiceProj : ModProjectile
{
	private const int Rest = 45, Boom = 80;
	private static readonly Color Ivory = new(235, 232, 225), Edge = new(50, 45, 60);
	// Pip places on a 3 x 3 grid, from -1 to 1.
	private static readonly (int X, int Y)[][] Pips = [
		[(0, 0)], [(-1, -1), (1, 1)], [(-1, -1), (0, 0), (1, 1)], [(-1, -1), (1, -1), (-1, 1), (1, 1)],
		[(-1, -1), (1, -1), (0, 0), (-1, 1), (1, 1)], [(-1, -1), (-1, 0), (-1, 1), (1, -1), (1, 0), (1, 1)],
	];
	private static Color Tint(int roll) => roll == 6 ? new Color(255, 215, 90) : roll == 1 ? new Color(120, 255, 160) : new Color(255, 120, 90);
	private int Roll => (int)Projectile.ai[0];
	private float Age => Projectile.localAI[0];
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Boom + 20;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.localAI[0]++;
		if (Age < Boom) {
			Projectile.velocity.Y += 0.3f;
			Projectile.velocity.X *= Age < Rest ? 0.99f : 0.85f;
			Projectile.rotation += Age < Rest ? 0.3f : 0f;
			if (Age < Rest) PixelFx.Trail(Projectile, Ivory, 0.6f);
			Projectile.tileCollide = true;
			return;
		}
		// The blast is a ring of dust that swells to the size of its reach.
		PixelFx.Ring(Projectile.Center, Tint(Roll), Projectile.width / 2f * System.Math.Min(1f, (Age - Boom + 1f) / 5f), 10 + Roll * 3, 0.4f, 1.2f, Age);
		if (Age > Boom + 8) Projectile.Kill();
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.velocity = new Vector2(oldVelocity.X * 0.5f, -oldVelocity.Y * 0.3f);
		if (oldVelocity.Length() > 2f) PixelFx.Rise(Projectile.Bottom, Ivory, 3, 8);
		return false;
	}

	public override void PostAI() {
		if (Age != Boom) return;
		Projectile.velocity = Vector2.Zero;
		Projectile.tileCollide = false;
		Player owner = Main.player[Projectile.owner];
		int size = 40 + Roll * 26;
		float[] power = [0f, 1.1f, 1.35f, 1.6f, 1.85f, 3f];
		Projectile.Resize(size, size);
		Projectile.damage = (int)(Projectile.damage * power[Roll - 1]);
		Projectile.friendly = Roll > 1;
		if (Roll == 1 && Projectile.owner == Main.myPlayer) owner.Heal(20);
		SoundEngine.PlaySound(Roll == 6 ? SoundID.Item74 : SoundID.Item14, Projectile.Center);
		Color tint = Tint(Roll);
		PixelFx.Pop(Projectile.Center, tint, 0.8f + Roll * 0.35f, 8 + Roll * 3);
		if (Roll == 6) PixelFx.Pop(Projectile.Center, Color.White, 3.2f, 20);
		if (Roll == 1) PixelFx.Rise(Projectile.Center, tint, 16, 20f);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		if (Roll == 6) modifiers.SetCrit();
	}

	// A die of 2x2 blocks: a 12 x 12 face with rounded corners, pips of 2 x 2 blocks. It tumbles by changing faces, never by turning.
	public override bool PreDraw(ref Color lightColor) {
		if (Age >= Boom) return false;
		int face = Age < Rest ? ((int)(Age / 3f) + Projectile.whoAmI) % 6 : Roll - 1;
		Vector2 at = PixelFx.Snap(Projectile.Center - Main.screenPosition + (Age < Rest ? new Vector2(0f, System.MathF.Sin(Age * 0.6f) * 2f) : Vector2.Zero));
		SpriteBatch sb = Main.spriteBatch;
		PixelFx.Rect(sb, at, 12, 10, Edge);
		PixelFx.Rect(sb, at, 10, 12, Edge);
		PixelFx.Rect(sb, at, 10, 8, Ivory);
		PixelFx.Rect(sb, at, 8, 10, Ivory);
		foreach ((int x, int y) in Pips[face])
			PixelFx.Rect(sb, at + new Vector2(x, y) * 6f, 2, 2, face == 0 ? new Color(200, 40, 40) : Edge);
		return false;
	}
}
