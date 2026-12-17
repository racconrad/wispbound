using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Prism;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons.Guardians.Special;

// A sentry lantern that lets fire after the nearest enemy.
public class SentryLanternStaff : PlaceholderItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 40;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 52;
		Item.mana = 20;
		Item.knockBack = 2f;
		Item.useTime = Item.useAnimation = 36;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = true;
		Item.sentry = true;
		Item.shoot = ModContent.ProjectileType<LanternSentry>();
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 8);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
		player.UpdateMaxTurrets();
		return false;
	}

	public override void AddRecipes() => Core.Forge<WillOWispCore>(this, ItemID.SoulofNight).Register();
}

public class LanternSentry : ModProjectile
{
	public override string Texture => "Terraria/Images/Item_" + ItemID.HeartLantern;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 24;
		Projectile.sentry = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.friendly = false;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Projectile.SentryLifeTime;
	}

	// The flame swells and dims, and flares as it lets fire.
	public override bool PreDraw(ref Color lightColor) {
		float pulse = 0.5f + 0.5f * System.MathF.Sin(Projectile.ai[0] * 0.1f);
		float flare = Projectile.ai[0] % 70 < 8 ? 1f : 0f;
		Main.instance.LoadItem(ItemID.HeartLantern);
		Texture2D tex = TextureAssets.Item[ItemID.HeartLantern].Value;
		Vector2 at = Projectile.Center - Main.screenPosition;
		PixelFx.Underglow(Main.spriteBatch, at, new Color(110, 220, 255), 14f + 6f * pulse, 0.3f + 0.3f * pulse + 0.4f * flare);
		Main.EntitySpriteDraw(tex, at, null, Color.Lerp(lightColor, Color.White, 0.5f + 0.3f * pulse + 0.2f * flare), 0f, tex.Size() / 2f, 1f, SpriteEffects.None);
		return false;
	}

	public override void AI() {
		if (Projectile.ai[0] % 12 == 0) PixelFx.Spark(Projectile.Center + new Vector2(Main.rand.NextFloat(-5f, 5f), 4f), new Color(110, 220, 255), 0.9f, new Vector2(0f, -0.6f));
		Projectile.ai[0]++;
		Projectile.position.Y += System.MathF.Sin(Projectile.ai[0] * 0.05f) * 0.3f;
		Lighting.AddLight(Projectile.Center, 0.3f, 0.7f, 0.9f);
		if (Projectile.ai[0] % 70 != 0 || Projectile.owner != Main.myPlayer) return;
		NPC target = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < 700f && (target == null || npc.Distance(Projectile.Center) < target.Distance(Projectile.Center))) target = npc;
		if (target == null) return;
		for (int i = -1; i <= 1; i += 2)
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY).RotatedBy(i * 0.5f) * 7f,
				ModContent.ProjectileType<SeekerBolt>(), Projectile.damage, 1f, Projectile.owner, 1f, 1.6f);
	}
}
