using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Marble.Innocent;

namespace Wispbound.Content.Items.Marble;

// Marble Lament: the vessel is tipped toward the cursor and fills with light, then pours out a burst of marble shards.
public class MarbleLament : ModItem
{
	public override void SetDefaults() {
		Item.width = 48;
		Item.height = 78;
		Item.damage = 54;
		Item.DamageType = DamageClass.Magic;
		Item.mana = 12;
		Item.useTime = Item.useAnimation = 28;
		Item.autoReuse = true;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.noUseGraphic = true;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<LamentShard>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 5);
	}

	// The shards leave from the held vessel at the end of its charge (LamentHeld), not when the use starts.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<LamentHeld>()] == 0)
			Projectile.NewProjectile(source, player.Center, Vector2.Zero, ModContent.ProjectileType<LamentHeld>(), damage, knockback, player.whoAmI);
		return false;
	}
}

// The vessel in the caster's hand. Each use it tips toward the cursor while light gathers at its mouth, shudders, then
// pours five shards in a burst of particles and rocks back.
public class LamentHeld : ModProjectile
{
	private const float Release = 0.4f;
	public override string Texture => "Wispbound/Content/Items/Marble/MarbleLament";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.friendly = false;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 2;
	}

	public override bool? CanDamage() => false;

	private Vector2 Mouth => Projectile.Center + (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2() * 34f;

	public override void AI() {
		Player player = Main.player[Projectile.owner];
		if (!player.active || player.dead || player.itemAnimation <= 0 || player.HeldItem.type != ModContent.ItemType<MarbleLament>()) {
			Projectile.Kill();
			return;
		}
		Projectile.timeLeft = 2;
		player.heldProj = Projectile.whoAmI;
		if (player.whoAmI == Main.myPlayer) {
			float wanted = (Main.MouseWorld - player.MountedCenter).ToRotation();
			if (Projectile.localAI[1] != wanted) { Projectile.localAI[1] = wanted; Projectile.netUpdate = true; }
		}
		float aim = Projectile.localAI[1];
		player.ChangeDir(System.Math.Cos(aim) >= 0 ? 1 : -1);
		// 1 at the start of the use, 0 at its end; the charge fills until Release, then it rocks back.
		float cycle = player.itemAnimation / (float)player.itemAnimationMax;
		float charge = MathHelper.Clamp((1f - cycle) / (1f - Release), 0f, 1f);
		float tipped = aim + MathHelper.PiOver2;
		float tilt = cycle > Release ? MathHelper.Lerp(0f, 1f, charge * charge) : MathHelper.Lerp(1f, 0.4f, (Release - cycle) / Release);
		float shudder = cycle > Release && charge > 0.8f ? System.MathF.Sin(Main.GameUpdateCount * 2.1f) * 0.06f : 0f;
		Projectile.rotation = Utils.AngleLerp(0f, tipped, tilt) + shudder;
		float arm = aim - MathHelper.PiOver2;
		player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, arm);
		Projectile.Center = player.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, arm);
		Lighting.AddLight(Mouth, 0.7f * charge, 0.6f * charge, 0.3f * charge);
		if (!Main.dedServ && cycle > Release && Main.rand.NextBool(2)) {
			Vector2 from = Mouth + Main.rand.NextVector2CircularEdge(1f, 1f) * (50f - 30f * charge);
			new ShardParticle(from, (Mouth - from) * 0.15f, Main.rand.NextBool(3) ? LastInnocent.GoldLight : new Color(235, 232, 245), 0.5f, 10, 0.9f, 0f).Emit();
		}
		if (player.itemAnimation != (int)(player.itemAnimationMax * Release)) return;
		Pour(player, aim);
	}

	private void Pour(Player player, float aim) {
		Vector2 dir = aim.ToRotationVector2();
		if (!Main.dedServ) {
			Terraria.Audio.SoundEngine.PlaySound(SoundID.Item101, Mouth);
			Terraria.Audio.SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.5f, Volume = 0.5f }, Mouth);
			new RingParticle(Mouth, LastInnocent.GoldLight, 8f, 70f, 14).Emit();
			for (int i = 0; i < 14; i++)
				new SparkParticle(Mouth, dir.RotatedByRandom(0.6f) * Main.rand.NextFloat(3f, 9f), i % 3 == 0 ? Color.White : LastInnocent.GoldLight, 0.7f, 18).Emit();
			for (int i = 0; i < 6; i++)
				new WispOrbParticle(Mouth, dir.RotatedByRandom(0.9f) * Main.rand.NextFloat(1f, 4f), LastInnocent.GoldLight, 3f, 22).Emit();
			for (int i = 0; i < 4; i++)
				new SmokeParticle(Mouth, dir * Main.rand.NextFloat(1f, 2.5f) + Main.rand.NextVector2Circular(0.6f, 0.6f), new Color(225, 220, 205) * 0.6f, 0.4f, 1f, 26).Emit();
		}
		if (player.whoAmI != Main.myPlayer) return;
		for (int i = 0; i < 5; i++)
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Mouth, dir.RotatedBy((i - 2) * 0.12f) * player.HeldItem.shootSpeed,
				ModContent.ProjectileType<LamentShard>(), Projectile.damage, Projectile.knockBack, player.whoAmI);
	}

	// Held by its base, so it tips from the hand.
	public override bool PreDraw(ref Color lightColor) {
		Texture2D tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
		Vector2 at = Projectile.Center - Main.screenPosition;
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		Main.spriteBatch.Draw(tex, at, null, Color.Lerp(lightColor, Color.White, 0.4f), Projectile.rotation, new Vector2(tex.Width * 0.5f, tex.Height - 10f), 1f,
			SpriteEffects.None, 0f);
		return false;
	}
}

public class LamentShard : ModProjectile
{
	public override string Texture => LastInnocent.Art + "InnocentShard";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 2;
		Projectile.timeLeft = 90;
	}

	public override void AI() {
		if (Projectile.localAI[0]++ == 0f) Projectile.frame = Main.rand.Next(6);
		Projectile.rotation += 0.25f;
		if (!Main.dedServ && Projectile.localAI[0] % 3 == 0) new WispOrbParticle(Projectile.Center, -Projectile.velocity * 0.05f, LastInnocent.GoldLight, 2f, 12).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
		int h = tex.Height / 6;
		Rectangle source = new(0, Projectile.frame * h, tex.Width, h);
		Vector2 at = Projectile.Center - Main.screenPosition;
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		Main.spriteBatch.Draw(tex, at, source, Color.White, Projectile.rotation, source.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
		return false;
	}
}
