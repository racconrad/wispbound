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
	protected override int Look => ItemID.BlizzardStaff;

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
	private static readonly (int X, int Y)[][] Pips = [
		[(0, 0)], [(-4, -4), (4, 4)], [(-4, -4), (0, 0), (4, 4)], [(-4, -4), (4, -4), (-4, 4), (4, 4)],
		[(-4, -4), (4, -4), (0, 0), (-4, 4), (4, 4)], [(-4, -4), (-4, 0), (-4, 4), (4, -4), (4, 0), (4, 4)],
	];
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
			if (Age < Rest) WeaponFx.Trail(Projectile, Ivory, 0.6f);
			Projectile.tileCollide = true;
			return;
		}
		if (Age > Boom + 8) Projectile.Kill();
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.velocity = new Vector2(oldVelocity.X * 0.5f, -oldVelocity.Y * 0.3f);
		if (oldVelocity.Length() > 2f) WeaponFx.Rise(Projectile.Bottom, Ivory, 3, 8);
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
		Color tint = Roll == 6 ? new Color(255, 215, 90) : Roll == 1 ? new Color(120, 255, 160) : new Color(255, 120, 90);
		WeaponFx.Pop(Projectile.Center, tint, 0.8f + Roll * 0.35f, 8 + Roll * 3);
		if (Roll == 6) WeaponFx.Pop(Projectile.Center, Color.White, 3.2f, 20);
		if (Roll == 1) WeaponFx.Rise(Projectile.Center, tint, 16, 20f);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		if (Roll == 6) modifiers.SetCrit();
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Age >= Boom) {
			VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, Roll == 6 ? new Color(255, 215, 90) : new Color(255, 120, 90), Projectile.width * 0.6f, 0.8f - (Age - Boom) * 0.09f);
			return false;
		}
		int face = Age < Rest ? ((int)(Age / 3f) + Projectile.whoAmI) % 6 : Roll - 1;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Vector2 at = Projectile.Center - Main.screenPosition;
		float turn = Age < Rest ? Projectile.rotation : 0f;
		Main.spriteBatch.Draw(pixel, at, null, Edge, turn, new Vector2(0.5f), new Vector2(20f), 0, 0f);
		Main.spriteBatch.Draw(pixel, at, null, Ivory, turn, new Vector2(0.5f), new Vector2(16f), 0, 0f);
		foreach ((int x, int y) in Pips[face])
			Main.spriteBatch.Draw(pixel, at + new Vector2(x, y).RotatedBy(turn), null, face == 0 ? new Color(200, 40, 40) : Edge, turn, new Vector2(0.5f), new Vector2(3f), 0, 0f);
		return false;
	}
}
