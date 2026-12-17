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
	private Vector2 beamEnd;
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

	// ai0: the aim angle, chosen by the owner and synced, then wobbled the same way on every client.
	private Vector2 Aim => Projectile.ai[0].ToRotationVector2();

	private Vector2 FindBeamEnd() {
		Vector2 end = Projectile.Center;
		for (float d = 16f; d <= Reach; d += 16f) {
			Vector2 next = Projectile.Center + Aim * d;
			if (WorldGen.SolidTile((int)(next.X / 16f), (int)(next.Y / 16f))) break;
			end = next;
		}
		return end;
	}

	public override void AI() {
		Projectile.localAI[0]++;
		if (Age == 1) PixelFx.Pop(Projectile.Center, Laser, 1f, 8);
		if (Age is > Wake and < Charge) PixelFx.Gather(Projectile.Center, Laser, 90f);
		if (Projectile.owner == Main.myPlayer && Age == Wake + 1) {
			NPC target = null;
			foreach (NPC npc in Main.ActiveNPCs)
				if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < Reach && (target == null || npc.Distance(Projectile.Center) < target.Distance(Projectile.Center))) target = npc;
			Projectile.ai[0] = Projectile.DirectionTo(target?.Center ?? Main.MouseWorld).SafeNormalize(Vector2.UnitX).ToRotation();
			Projectile.netUpdate = true;
		}
		if (Age is > Wake and < Charge) Projectile.direction = Aim.X >= 0f ? 1 : -1;
		// The aim wobbles all through the shot.
		if (Age > Charge && Age < Fire) {
			Projectile.ai[0] += System.MathF.Sin(Age * 0.8f) * 0.02f;
			beamEnd = FindBeamEnd();
		}
		if (Age == Charge) SoundEngine.PlaySound(SoundID.Item33, Projectile.Center);
		if (Age is > Charge and < Fire) {
			PixelFx.Rise(beamEnd, Laser, 3, 10);
			PixelFx.Pop(Vector2.Lerp(Projectile.Center, beamEnd, Main.rand.NextFloat()), Laser, 0.4f, 1);
		}
		if (Age == Fire) PixelFx.Pop(Projectile.Center, Laser, 1.6f, 12);
		if (Age >= Flip && Age % 12 == 0) PixelFx.Rise(Projectile.Center + new Vector2(0f, -16f), new Color(255, 230, 90), 2, 10);
		Projectile.friendly = Age is > Charge and < Fire;
		if (Age == Fire) Projectile.velocity = -Aim * 9f;
		if (Age > Fire) Projectile.velocity *= 0.92f;
		if (Age > Fire && Age < Flip) Projectile.rotation += 0.5f;
		else if (Age >= Flip) Projectile.rotation = MathHelper.Pi;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		if (!Projectile.friendly) return false;
		float point = 0f;
		return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, beamEnd, 24f, ref point);
	}

	private static readonly string[] Bang = ["##", "##", "##", "..", "##"], Zed = ["###", "..#", ".#.", "#..", "###"];

	// A beam of stacked blocks, the bug at its real size and a pixel glyph for its mood.
	public override bool PreDraw(ref Color lightColor) {
		SpriteBatch sb = Main.spriteBatch;
		Vector2 at = Projectile.Center - Main.screenPosition;
		if (Age > Charge && Age < Fire) {
			float swell = 1f - System.MathF.Abs(Age - (Charge + Fire) / 2f) / 15f;
			Vector2 end = beamEnd - Main.screenPosition, side = Aim.RotatedBy(MathHelper.PiOver2) * 4f;
			int rows = 1 + (int)(swell * 1.99f);
			for (int k = -rows; k <= rows; k++)
				PixelFx.Line(sb, at + side * k, end + side * k, k == 0 ? Color.White : System.Math.Abs(k) == rows ? new Color(255, 60, 60) : new Color(255, 150, 130),
					k == 0 ? new Color(255, 220, 220) : System.Math.Abs(k) == rows ? new Color(200, 30, 40) : new Color(255, 190, 170), 2);
			PixelFx.Underglow(sb, end, new Color(255, 120, 120), 16f, 0.6f);
		}
		Main.instance.LoadNPC(NPCID.Buggy);
		Texture2D tex = TextureAssets.Npc[NPCID.Buggy].Value;
		Rectangle frame = new(0, 0, tex.Width, tex.Height / System.Math.Max(1, Main.npcFrameCount[NPCID.Buggy]));
		// It shakes while waking up and harder while it charges.
		float shaking = Age < Wake ? 1.5f : Age < Charge ? 1f + (Age - Wake) / (Charge - Wake) * 2f : 0f;
		Vector2 shake = Main.rand.NextVector2Circular(1f, 1f) * shaking;
		sb.Draw(tex, PixelFx.Snap(at + shake), frame, Color.White, Projectile.rotation, frame.Size() / 2f, 1f,
			Projectile.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
		if (Age < Wake) PixelFx.Glyph(sb, at + new Vector2(0f, -22f), Bang, new Color(255, 230, 90));
		else if (Age >= Flip) PixelFx.Glyph(sb, at + new Vector2(12f, -16f - (Age % 40f) * 0.3f), Zed, Color.White);
		return false;
	}
}
