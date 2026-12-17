using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Prism;
using Wispbound.Content.Items.Weapons;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Keepers;

// Struck enemies drag: the blade's hit shackles them and slows them for two and a half seconds.
public class ShackleBlade : PlaceholderItem
{
	protected override int Look => ItemID.BrokenHeroSword;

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

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Slow, 150);
}

// Arrows go through up to three enemies.
public class LinkBow : PlaceholderItem
{
	protected override int Look => ItemID.Tsunami;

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
}

// A bell tolls out from the player in a widening ring.
public class TollTome : PlaceholderItem
{
	protected override int Look => ItemID.BookStaff;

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
		Common.Vfx.VfxArt.DustBurst(centre + Main.rand.NextVector2CircularEdge(size / 2f, size / 2f), new Color(220, 225, 255), 1, 2f, 1f, 1f);
	}
}

public class WardenStaff : MinionStaff
{
	public override string Texture => "Terraria/Images/Item_" + ItemID.SpiderStaff;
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
	public override string Texture => "Terraria/Images/Item_" + ItemID.Skull;

	public override void SetStaticDefaults() {
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
		ProjectileID.Sets.CultistIsResistantTo[Type] = true;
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
