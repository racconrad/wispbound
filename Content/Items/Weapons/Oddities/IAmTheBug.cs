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

// A joke: a bug turns up, panics, fires a ridiculous laser and falls over.
public class IAmTheBug : OddityStaff
{
	protected override int Look => ItemID.Buggy;

	public override void SetDefaults() {
		Cast(70, 30, 70, 8, SoundID.Item17);
		Item.shoot = ModContent.ProjectileType<BugShooter>();
		Item.shootSpeed = 0f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		foreach (Projectile p in Main.ActiveProjectiles)
			if (p.owner == player.whoAmI && p.type == type) p.Kill();
		Vector2 spot = player.Center + (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX) * MathHelper.Min(500f, player.Distance(Main.MouseWorld));
		Projectile.NewProjectile(source, spot, Vector2.Zero, type, damage, knockback, player.whoAmI);
		return false;
	}

	public override void AddRecipes() => Forge(ItemID.SoulofLight, ItemID.Buggy, 1).Register();
}

public class BugShooter : ModProjectile
{
	private const int Wake = 40, Charge = 80, Fire = 110, Flip = 150, Gone = 230;
	private const float Reach = 1100f;
	private static readonly Color Laser = new(255, 80, 80);
	private Vector2 Aim;
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Gone;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 6;
	}

	private float Age => Projectile.localAI[0];

	private Vector2 BeamEnd {
		get {
			Vector2 end = Projectile.Center;
			for (float d = 16f; d <= Reach; d += 16f) {
				Vector2 next = Projectile.Center + Aim * d;
				if (WorldGen.SolidTile((int)(next.X / 16f), (int)(next.Y / 16f))) break;
				end = next;
			}
			return end;
		}
	}

	public override void AI() {
		Projectile.localAI[0]++;
		if (Age == 1) WeaponFx.Pop(Projectile.Center, Laser, 1f, 8);
		if (Age is > Wake and < Charge) WeaponFx.Gather(Projectile.Center, Laser, 90f);
		if (Age == Wake + 1) {
			NPC target = null;
			foreach (NPC npc in Main.ActiveNPCs)
				if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < Reach && (target == null || npc.Distance(Projectile.Center) < target.Distance(Projectile.Center))) target = npc;
			Aim = Projectile.DirectionTo(target?.Center ?? Main.MouseWorld).SafeNormalize(Vector2.UnitX);
			Projectile.direction = Aim.X >= 0f ? 1 : -1;
		}
		if (Age == Charge) SoundEngine.PlaySound(SoundID.Item33, Projectile.Center);
		if (Age is > Charge and < Fire) {
			WeaponFx.Rise(BeamEnd, Laser, 3, 10);
			WeaponFx.Pop(Vector2.Lerp(Projectile.Center, BeamEnd, Main.rand.NextFloat()), Laser, 0.4f, 1);
		}
		if (Age == Fire) WeaponFx.Pop(Projectile.Center, Laser, 1.6f, 12);
		if (Age >= Flip && Age % 12 == 0) WeaponFx.Rise(Projectile.Center + new Vector2(0f, -16f), new Color(255, 230, 90), 2, 10);
		// The aim wobbles all through the shot.
		if (Age > Charge && Age < Fire) Aim = Aim.RotatedBy(System.MathF.Sin(Age * 0.8f) * 0.02f);
		Projectile.friendly = Age is > Charge and < Fire;
		if (Age == Fire) Projectile.velocity = -Aim * 9f;
		if (Age > Fire) Projectile.velocity *= 0.92f;
		if (Age > Fire && Age < Flip) Projectile.rotation += 0.5f;
		else if (Age >= Flip) Projectile.rotation = MathHelper.Pi;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		if (!Projectile.friendly) return false;
		float point = 0f;
		return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, BeamEnd, 24f, ref point);
	}

	public override bool PreDraw(ref Color lightColor) {
		SpriteBatch sb = Main.spriteBatch;
		Vector2 at = Projectile.Center - Main.screenPosition;
		if (Age > Charge && Age < Fire) {
			float swell = 1f - System.MathF.Abs(Age - (Charge + Fire) / 2f) / 15f;
			VfxArt.Line(sb, at, BeamEnd - Main.screenPosition, new Color(255, 60, 60), 10f + 22f * swell, 1f);
			VfxArt.Line(sb, at, BeamEnd - Main.screenPosition, Color.White, 4f + 8f * swell, 1f);
			VfxTextures.Bloom(sb, BeamEnd - Main.screenPosition, new Color(255, 120, 120), 30f, 1f);
		}
		Main.instance.LoadNPC(NPCID.Buggy);
		Texture2D tex = TextureAssets.Npc[NPCID.Buggy].Value;
		Rectangle frame = new(0, 0, tex.Width, tex.Height / System.Math.Max(1, Main.npcFrameCount[NPCID.Buggy]));
		// It shakes while waking up and swells while it charges.
		Vector2 shake = Age < Charge ? Main.rand.NextVector2Circular(2f, 2f) * (Age < Wake ? 1.5f : 1f) : Vector2.Zero;
		float scale = 2f + (Age is > Wake and < Charge ? (Age - Wake) / (Charge - Wake) * 1.2f : 0f);
		sb.Draw(tex, at + shake, frame, Color.White, Projectile.rotation, frame.Size() / 2f, scale,
			Projectile.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
		if (Age < Wake) Utils.DrawBorderString(sb, "!", at + new Vector2(0f, -36f), new Color(255, 230, 90), 1.6f, 0.5f, 0.5f);
		else if (Age >= Flip) Utils.DrawBorderString(sb, "z", at + new Vector2(18f, -26f - (Age % 40f) * 0.4f), Color.White, 1f, 0.5f, 0.5f);
		return false;
	}
}
