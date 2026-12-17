using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;
using Wispbound.Content.Items.Prism;
using Wispbound.Content.Items.Weapons;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Keepers;

// Struck enemies drag: the blade's hit shackles them and slows them for two and a half seconds.
public class ShackleBlade : PlaceholderItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 44;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 90;
		Item.knockBack = 5f;
		Item.useTime = Item.useAnimation = 24;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(gold: 12);
	}

	private static readonly Color Steel = new(200, 210, 235);

	// A chain flashes from the wielder to the enemy it shackles.
	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		target.AddBuff(BuffID.Slow, 150);
		PixelFx.DustLine(player.Center, target.Center, Steel, 8f);
		PixelFx.Pop(target.Center, Steel, 0.7f, 5);
	}
}

// Arrows go through up to three enemies.
public class LinkBow : PlaceholderItem
{
	public override void SetDefaults() {
		Item.DefaultToBow(22, 13f, true);
		Item.width = 24;
		Item.height = 44;
		Item.SetWeaponValues(70, 3f);
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(gold: 12);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) =>
		type = ModContent.ProjectileType<LinkBolt>();
}

public class LinkBolt : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowFriendly;

	public override void SetDefaults() {
		Projectile.CloneDefaults(ProjectileID.WoodenArrowFriendly);
		AIType = ProjectileID.WoodenArrowFriendly;
		Projectile.penetrate = 3;
	}

	// ai: the arrow's own; localAI0 remembers the last enemy it went through, plus one.
	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Projectile.localAI[0] > 0f && Main.npc[(int)Projectile.localAI[0] - 1] is { active: true } last)
			PixelFx.DustLine(last.Center, target.Center, new Color(150, 200, 255), 6f, 1.1f);
		Projectile.localAI[0] = target.whoAmI + 1;
		PixelFx.Pop(target.Center, new Color(150, 200, 255), 0.6f, 4);
	}
}

// A bell tolls out from the player in a widening ring.
public class TollTome : PlaceholderItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 30;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 82;
		Item.mana = 16;
		Item.knockBack = 6f;
		Item.useTime = Item.useAnimation = 34;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.UseSound = SoundID.Item35;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<TollRing>();
		Item.shootSpeed = 0f;
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(gold: 12);
	}
}

public class TollRing : ModProjectile
{
	private const int Ticks = 30;
	private const float Band = 28f;
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 40;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Ticks;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Vector2 centre = Main.player[Projectile.owner].Center;
		int size = 40 + (int)(300f * (Ticks - Projectile.timeLeft) / Ticks);
		Projectile.Resize(size, size);
		Projectile.Center = centre;
		// The bell wave is the edge of the ring: dust round it, a gold toll now and then.
		float radius = size / 2f;
		PixelFx.Ring(centre, new Color(220, 225, 255), radius, (int)(radius / 8f) + 6, 0.6f, 1f, Main.rand.NextFloat(MathHelper.TwoPi));
		if (Projectile.timeLeft % 6 == 0) PixelFx.Ring(centre, new Color(255, 225, 130), radius - 6f, 8, 0f, 1.2f, Main.rand.NextFloat(MathHelper.TwoPi));
	}

	// Only the wave hurts: the band along the edge, so the ring sweeps past what it has already struck.
	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Vector2 centre = Projectile.Center;
		float radius = Projectile.width / 2f;
		float near = centre.Distance(Vector2.Clamp(centre, targetHitbox.TopLeft(), targetHitbox.BottomRight()));
		float far = 0f;
		foreach (Vector2 corner in new[] { targetHitbox.TopLeft(), targetHitbox.TopRight(), targetHitbox.BottomLeft(), targetHitbox.BottomRight() })
			far = MathHelper.Max(far, centre.Distance(corner));
		return near <= radius && far >= radius - Band;
	}
}

public class WardenStaff : MinionStaff
{
	public override Mark Mark => Mark.Haunt;
	protected override int BuffType => ModContent.BuffType<WardenBuff>();
	protected override int MinionType => ModContent.ProjectileType<WardenMinion>();

	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 60;
		Item.knockBack = 3f;
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(gold: 12);
	}
}

public class WardenBuff : ModBuff
{
	public override string Texture => "Terraria/Images/Buff_" + BuffID.Regeneration;

	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<WardenMinion>()] > 0) player.buffTime[buffIndex] = 18000;
		else {
			player.DelBuff(buffIndex);
			buffIndex--;
		}
	}
}

// A shackled spirit that chases the nearest enemy and slows what it touches.
public class WardenMinion : ModProjectile
{
	private const float Range = 650f;
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BookOfSkullsSkull;

	public override void SetStaticDefaults() {
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
		ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		ProjectileID.Sets.TrailCacheLength[Type] = 6;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 26;
		Projectile.tileCollide = false;
		Projectile.friendly = true;
		Projectile.minion = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 1f;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 24;
	}

	public override bool? CanCutTiles() => false;

	public override bool MinionContactDamage() => true;

	// The spirit trails a chain of blocks back to its keeper.
	public override bool PreDraw(ref Color lightColor) {
		Player owner = Main.player[Projectile.owner];
		Vector2 at = Projectile.Center - Main.screenPosition;
		PixelFx.Line(Main.spriteBatch, owner.Center - Main.screenPosition, at, new Color(90, 100, 130) * 0.8f, new Color(170, 180, 215) * 0.8f, 1, 10f);
		Texture2D tex = PixelFx.Proj(ProjectileID.BookOfSkullsSkull);
		Rectangle frame = PixelFx.ProjFrame(ProjectileID.BookOfSkullsSkull, tex, (int)(Main.GameUpdateCount / 6));
		PixelFx.Ghosts(Projectile, tex, frame, new Color(140, 170, 255), 0.5f);
		Main.EntitySpriteDraw(tex, at, frame, new Color(210, 225, 255), Projectile.rotation, frame.Size() / 2f, 1f,
			Projectile.velocity.X < 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
		return false;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!Minions.Keep(Projectile, ModContent.BuffType<WardenBuff>())) return;
		NPC target = Minions.Target(Projectile, Projectile.Center, Range, Range * 1.5f, n => n.Distance(owner.Center) < Range * 1.5f);
		Vector2 goal = target?.Center ?? owner.Center + new Vector2(owner.direction * (50f + 24f * Projectile.minionPos), -48f);
		Vector2 toGoal = goal - Projectile.Center;
		if (toGoal.Length() > 1600f && Projectile.owner == Main.myPlayer) {
			Projectile.Center = owner.Center;
			Projectile.velocity = Vector2.Zero;
			Projectile.netUpdate = true;
		}
		float speed = target != null ? 13f : System.Math.Min(9f, toGoal.Length() * 0.12f);
		Projectile.velocity = (Projectile.velocity * 15f + toGoal.SafeNormalize(Vector2.Zero) * speed) / 16f;
		Projectile.rotation = Projectile.velocity.X * 0.05f;
		Lighting.AddLight(Projectile.Center, 0.3f, 0.35f, 0.6f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Slow, 90);
}
