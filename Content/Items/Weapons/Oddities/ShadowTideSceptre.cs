using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons.Oddities;

// Your shadow comes loose and fights for a while: up to three at once, each hunting and throwing dark bolts.
public class ShadowTideSceptre : OddityStaff
{
	protected override int Look => ItemID.ShadowbeamStaff;

	public override void SetDefaults() {
		Cast(66, 20, 30, 10, SoundID.Item8);
		Item.shoot = ModContent.ProjectileType<ShadowSelf>();
		Item.shootSpeed = 0f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		Projectile oldest = null;
		int count = 0;
		foreach (Projectile p in Main.ActiveProjectiles) {
			if (p.owner != player.whoAmI || p.type != type) continue;
			count++;
			if (oldest == null || p.timeLeft < oldest.timeLeft) oldest = p;
		}
		if (count >= 3) oldest.Kill();
		Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage, knockback, player.whoAmI, count % 3);
		return false;
	}

	public override void AddRecipes() => Forge(ItemID.SoulofNight, ItemID.Obsidian, 10).AddIngredient(ItemID.Cobweb, 25).Register();
}

// ai0: which of the owner's shadows this is, so they spread out.
public class ShadowSelf : ModProjectile
{
	private static readonly Color Dark = new(30, 12, 60), Eye = new(230, 220, 255), Violet = new(140, 90, 220);
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = 24;
		Projectile.height = 44;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 420;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 20;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		NPC target = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && npc.Distance(owner.Center) < 800f && (target == null || npc.Distance(Projectile.Center) < target.Distance(Projectile.Center))) target = npc;
		Vector2 home = owner.Center + new Vector2((Projectile.ai[0] - 1f) * 70f, -30f);
		Vector2 goal = target != null ? target.Center + new Vector2((Projectile.ai[0] - 1f) * 120f, -90f) : home;
		Projectile.velocity = (Projectile.velocity * 14f + (goal - Projectile.Center).SafeNormalize(Vector2.Zero) * MathHelper.Min(11f, Projectile.Distance(goal) * 0.15f)) / 15f;
		Projectile.direction = target != null ? (target.Center.X > Projectile.Center.X ? 1 : -1) : owner.direction;
		if (target != null && Projectile.timeLeft % 24 == 0 && Projectile.owner == Main.myPlayer) {
			WeaponFx.Pop(Projectile.Center, Violet, 0.6f, 4);
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.DirectionTo(target.Center) * 10f, ModContent.ProjectileType<SeekerBolt>(), Projectile.damage, 2f, Projectile.owner, 3f, 1f);
		}
		if (Main.rand.NextBool(2) && !Main.dedServ)
			new SmokeParticle(Projectile.Center + Main.rand.NextVector2Circular(12f, 20f), new Vector2(0f, -0.4f), Dark * 0.9f, 0.6f, 1.5f, 30).Emit();
		if (Projectile.velocity.Length() > 5f) WeaponFx.Trail(Projectile, Violet);
	}

	public override void OnSpawn(IEntitySource source) => WeaponFx.Pop(Projectile.Center, Violet, 1.6f, 12);

	public override void OnKill(int timeLeft) => WeaponFx.Rise(Projectile.Center, Violet, 14, 20f);

	// A figure of dark glow with two eyes, until it has real art.
	public override bool PreDraw(ref Color lightColor) {
		Vector2 at = Projectile.Center - Main.screenPosition;
		float fade = MathHelper.Clamp(Projectile.timeLeft / 40f, 0f, 1f);
		VfxTextures.Bloom(Main.spriteBatch, at + new Vector2(0f, -16f), Dark * fade, 12f, 1f);
		VfxTextures.Bloom(Main.spriteBatch, at, Dark * fade, 18f, 1f);
		VfxTextures.Bloom(Main.spriteBatch, at + new Vector2(0f, 14f), Dark * fade, 14f, 1f);
		for (int side = -1; side <= 1; side += 2)
			VfxTextures.Bloom(Main.spriteBatch, at + new Vector2(side * 4f + Projectile.direction * 2f, -18f), Eye * fade, 3f, 1f);
		return false;
	}
}
