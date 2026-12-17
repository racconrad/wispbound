using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Prism;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons.Guardians.Special;

// What the four special guardians' cores become in Hard Mode: one weapon each, one core and one kind of soul apiece.
internal static class Core
{
	public static Recipe Forge<TCore>(ModItem result, int soul, int bars = 12) where TCore : ModItem =>
		result.CreateRecipe().AddIngredient<TCore>().AddIngredient(soul, 15).AddIngredient(ItemID.HallowedBar, bars).AddTile(TileID.MythrilAnvil);
}

// Stays where it lands and calls three strikes of lightning down on that spot.
public class StormJavelin : PlaceholderItem
{
	protected override int Look => ItemID.ThunderSpear;

	public override void SetDefaults() {
		Item.width = Item.height = 40;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 78;
		Item.knockBack = 4f;
		Item.useTime = Item.useAnimation = 36;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.noMelee = true;
		Item.noUseGraphic = true;
		Item.UseSound = SoundID.Item1;
		Item.shoot = ModContent.ProjectileType<JavelinProj>();
		Item.shootSpeed = 16f;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 8);
	}

	public override void AddRecipes() => Core.Forge<StormCore>(this, ItemID.SoulofFlight).Register();
}

public class JavelinProj : ModProjectile
{
	private static readonly int[] Strikes = [40, 55, 70];
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ThunderSpear;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 200;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	// ai0: ticks since it stuck; ai1: the enemy it stuck in, plus one.
	public override void AI() {
		if (Projectile.ai[0] == 0f && Projectile.ai[1] == 0f) {
			Projectile.velocity.Y += 0.25f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			return;
		}
		Projectile.velocity = Vector2.Zero;
		if (Projectile.ai[1] > 0f && Main.npc[(int)Projectile.ai[1] - 1] is { active: true } host) Projectile.Center = host.Center;
		Projectile.ai[0]++;
		if (System.Array.IndexOf(Strikes, (int)Projectile.ai[0]) < 0 || Projectile.owner != Main.myPlayer) return;
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<AreaBlast>(), Projectile.damage, 2f, Projectile.owner);
		Terraria.Audio.SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
		for (int i = 0; i < 14; i++)
			Common.Vfx.VfxArt.SpawnDust(Projectile.Center - new Vector2(Main.rand.NextFloat(-6f, 6f), i * 40f), Vector2.Zero, DustID.Electric, Color.White, 1.2f, false);
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.ai[0] = 1f;
		Projectile.tileCollide = false;
		return false;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Projectile.ai[0] > 0f || Projectile.ai[1] > 0f) return;
		Projectile.ai[1] = target.whoAmI + 1;
		Projectile.tileCollide = false;
	}
}

// A sentry lantern that lets fire after the nearest enemy.
public class SentryLanternStaff : PlaceholderItem
{
	protected override int Look => ItemID.HeartLantern;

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

	public override void AI() {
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

// Hold to gather shards around you, one for every quarter second; let go and they fly at the cursor.
public class CrystalGrimoire : PlaceholderItem
{
	protected override int Look => ItemID.CrystalStorm;

	public override void SetDefaults() {
		Item.width = Item.height = 30;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 44;
		Item.mana = 6;
		Item.knockBack = 2f;
		Item.useTime = Item.useAnimation = 20;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.channel = true;
		Item.noMelee = true;
		Item.noUseGraphic = true;
		Item.shoot = ModContent.ProjectileType<GrimoireFocus>();
		Item.shootSpeed = 0f;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 8);
	}

	public override void AddRecipes() => Core.Forge<CrystalCore>(this, ItemID.SoulofSight).Register();
}

public class GrimoireFocus : ModProjectile
{
	private const int Per = 15, Most = 8;
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 2;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		Projectile.Center = owner.Center;
		int shards = System.Math.Min((int)(Projectile.ai[0]++ / Per), Most);
		for (int i = 0; i < shards; i++)
			Common.Vfx.VfxArt.SpawnDust(owner.Center + (Projectile.ai[0] * 0.06f + i * MathHelper.TwoPi / Most).ToRotationVector2() * 52f, Vector2.Zero, DustID.TintableDustLighted, new Color(255, 150, 230), 1.1f);
		if (owner.channel && !owner.dead) {
			Projectile.timeLeft = 2;
			owner.itemTime = owner.itemAnimation = 2;
			return;
		}
		if (Projectile.owner == Main.myPlayer)
			for (int i = 0; i < shards; i++)
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.Center, (Main.MouseWorld - owner.Center).SafeNormalize(Vector2.UnitX).RotatedBy((i - (shards - 1) / 2f) * 0.1f) * 14f,
					ModContent.ProjectileType<SeekerBolt>(), Projectile.damage, 2f, Projectile.owner, 2f, 0f);
		Projectile.Kill();
	}
}

// A key-blade: its swing throws a slash that passes through walls.
public class RiftKey : PlaceholderItem
{
	protected override int Look => ItemID.NightsEdge;

	public override void SetDefaults() {
		Item.width = Item.height = 44;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 96;
		Item.knockBack = 5f;
		Item.useTime = Item.useAnimation = 26;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<RiftSlash>();
		Item.shootSpeed = 12f;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 10);
	}

	public override void AddRecipes() => Core.Forge<ThresholdCore>(this, ItemID.SoulofLight, 14).Register();
}

public class RiftSlash : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.LightsBane;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 40;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = 40;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		Common.Vfx.VfxArt.SpawnDust(Projectile.Center, Vector2.Zero, DustID.TintableDustLighted, new Color(200, 160, 255), 1.2f);
	}
}

public class StormWings : PlaceholderItem
{
	protected override int Look => ItemID.AngelWings;

	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.accessory = true;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 8);
		// Placeholder: borrows the game's angel wings until the real pair is drawn.
		Item.wingSlot = ArmorIDs.Wing.AngelWings;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<StormCore>().AddIngredient(ItemID.SoulofFlight, 20).AddIngredient(ItemID.HallowedBar, 10)
		.AddTile(TileID.MythrilAnvil).Register();
}

public class CrystalShield : PlaceholderItem
{
	protected override int Look => ItemID.CobaltShield;

	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.accessory = true;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 8);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.statDefense += 6;
		player.endurance += 0.05f;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<CrystalCore>().AddIngredient(ItemID.SoulofMight, 12).AddIngredient(ItemID.HallowedBar, 10)
		.AddTile(TileID.MythrilAnvil).Register();
}

// The last seal: it takes the cores of all four special guardians.
public class ThresholdSeal : PlaceholderItem
{
	protected override int Look => ItemID.MoonStone;

	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.accessory = true;
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(gold: 15);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.GetDamage(DamageClass.Generic) += 0.1f;
		player.GetCritChance(DamageClass.Generic) += 5f;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<ThresholdCore>().AddIngredient<StormCore>().AddIngredient<WillOWispCore>()
		.AddIngredient<CrystalCore>().AddIngredient(ItemID.HallowedBar, 10).AddTile(TileID.MythrilAnvil).Register();
}
