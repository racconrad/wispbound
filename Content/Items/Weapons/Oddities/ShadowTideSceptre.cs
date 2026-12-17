using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework.Graphics;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons.Oddities;

// Your shadow comes loose and fights for a while: up to three at once, each hunting and throwing dark bolts.
public class ShadowTideSceptre : OddityStaff
{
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

	// The owner's outline in 2x2 blocks: '#' body, 'e' where an eye goes.
	private static readonly string[] Figure = [
		"...####...", "..######..", "..#e##e#..", "..######..", "...####...", "....##....", ".########.", "##########", "##.####.##", "##.####.##",
		"##.####.##", "##.####.##", "...####...", "...####...", "...####...", "..##..##..", "..##..##..", "..##..##..", "..##..##..", ".###..###.",
	];

	public override void SetStaticDefaults() {
		ProjectileID.Sets.TrailCacheLength[Type] = 6;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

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
			PixelFx.Pop(Projectile.Center, Violet, 0.6f, 4);
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.DirectionTo(target.Center) * 10f, ModContent.ProjectileType<SeekerBolt>(), Projectile.damage, 2f, Projectile.owner, 3f, 1f);
		}
		if (Main.rand.NextBool(3)) PixelFx.Spark(Projectile.Center + Main.rand.NextVector2Circular(10f, 20f), Violet * 0.8f, 0.8f, new Vector2(0f, -0.4f));
		if (Projectile.velocity.Length() > 5f) PixelFx.Trail(Projectile, Violet);
	}

	public override void OnSpawn(IEntitySource source) => PixelFx.Pop(Projectile.Center, Violet, 1.6f, 12);

	public override void OnKill(int timeLeft) => PixelFx.Rise(Projectile.Center, Violet, 14, 20f);

	// A dark figure with a violet rim and two pale eyes, with fading copies where it has just been.
	public override bool PreDraw(ref Color lightColor) {
		float fade = MathHelper.Clamp(Projectile.timeLeft / 40f, 0f, 1f);
		for (int i = Projectile.oldPos.Length - 1; i >= 1; i -= 2)
			if (Projectile.oldPos[i] != Vector2.Zero) Silhouette(Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, Violet * (0.18f * fade), Violet * (0.18f * fade), Violet * (0.18f * fade));
		Silhouette(Projectile.Center - Main.screenPosition, Dark * fade, Violet * fade, Eye * fade);
		return false;
	}

	private void Silhouette(Vector2 at, Color body, Color rim, Color eye) {
		at = PixelFx.Snap(at + new Vector2(0f, System.MathF.Sin(Main.GameUpdateCount * 0.1f + Projectile.whoAmI) * 2f));
		for (int y = 0; y < Figure.Length; y++)
			for (int x = 0; x < Figure[y].Length; x++) {
				char cell = Figure[y][x];
				if (cell == '.') continue;
				int mx = Projectile.direction < 0 ? Figure[y].Length - 1 - x : x;
				bool edge = y == 0 || x == 0 || x == Figure[y].Length - 1 || Figure[y][x - 1] == '.' || Figure[y][x + 1] == '.' || Figure[y - 1][x] == '.' || y + 1 == Figure.Length || Figure[y + 1][x] == '.';
				PixelFx.Block(Main.spriteBatch, at + new Vector2((mx - 4.5f) * 2f, (y - 9.5f) * 2f), cell == 'e' ? eye : edge ? rim : body);
			}
	}
}
