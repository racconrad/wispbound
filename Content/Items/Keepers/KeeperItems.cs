using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Structures;
using Wispbound.Content.Items.Moon;
using Wispbound.Content.Items.Prism;
using Wispbound.Content.NPCs.Dungeon.Keepers;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Keepers;

// Everything the dungeon's keepers drop or need is made of dungeon things only.
public class LibrarianPage : PlaceholderItem
{
	protected override int Look => ItemID.Book;
	public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

	public override void SetDefaults() {
		Item.width = Item.height = 24;
		Item.maxStack = Item.CommonMaxStack;
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(silver: 50);
	}
}

public class ForbiddenTome : BossSummon
{
	public override string Texture => "Terraria/Images/Item_" + ItemID.SpellTome;
	protected override int Boss => ModContent.NPCType<Librarian>();
	protected override bool Allowed(Player player) => player.ZoneDungeon && NPC.downedPlantBoss && StructureRooms.At(player.Center) == RoomKind.Library;

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Book, 10).AddIngredient(ItemID.Bone, 30)
		.AddIngredient(ItemID.Ectoplasm, 6).AddTile(TileID.Bookcases).Register();
}

public class ArchiveTome : PlaceholderItem
{
	protected override int Look => ItemID.BookofSkulls;

	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 66;
		Item.mana = 12;
		Item.knockBack = 2f;
		Item.useTime = Item.useAnimation = 28;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item8;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<SeekerBolt>();
		Item.shootSpeed = 11f;
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(gold: 10);
	}

	// Three pages fan out and turn toward whatever they pass.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.2f), type, damage, knockback, player.whoAmI, 0f, 1.3f);
		return false;
	}
}

public class ReadingLamp : PlaceholderItem
{
	protected override int Look => ItemID.WaterCandle;

	public override void SetDefaults() {
		Item.width = Item.height = 24;
		Item.accessory = true;
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(gold: 6);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.manaRegenBonus += 20;
		Lighting.AddLight(player.Center, 0.8f, 0.7f, 0.4f);
	}
}

public class CustodianLink : PlaceholderItem
{
	protected override int Look => ItemID.Chain;
	public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

	public override void SetDefaults() {
		Item.width = Item.height = 24;
		Item.maxStack = Item.CommonMaxStack;
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(silver: 70);
	}
}

public class CustodianSeal : BossSummon
{
	public override string Texture => "Terraria/Images/Item_" + ItemID.DungeonDesertKey;
	protected override int Boss => ModContent.NPCType<ChainedCustodian>();
	protected override bool Allowed(Player player) => player.ZoneDungeon && NPC.downedPlantBoss;

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Ectoplasm, 15).AddIngredient(ItemID.Bone, 50)
		.AddIngredient(ItemID.Chain, 20).AddTile(TileID.BoneWelder).Register();
}

public class CustodianShackle : PlaceholderItem
{
	protected override int Look => ItemID.ObsidianShield;

	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.accessory = true;
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(gold: 8);
	}

	// Broken chains hold the wearer up: tougher always, and unmovable when badly hurt.
	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.statDefense += 6;
		if (player.statLife < player.statLifeMax2 / 2) player.noKnockback = true;
	}
}

public class CustodianBag : PlaceholderItem
{
	protected override int Look => ItemID.PlanteraBossBag;

	public override void SetStaticDefaults() {
		ItemID.Sets.BossBag[Type] = true;
		Item.ResearchUnlockCount = 3;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 32;
		Item.maxStack = Item.CommonMaxStack;
		Item.consumable = true;
		Item.rare = ItemRarityID.Expert;
		Item.expert = true;
	}

	public override bool CanRightClick() => true;

	public override void ModifyItemLoot(ItemLoot itemLoot) {
		itemLoot.Add(ItemDropRule.OneFromOptions(1, CustodianLoot.Weapons()));
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<CustodianShackle>()));
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<CustodianLink>(), 1, 20, 28));
		itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<ChainedCustodian>()));
	}
}

public static class CustodianLoot
{
	public static int[] Weapons() => [ModContent.ItemType<ShackleBlade>(), ModContent.ItemType<LinkBow>(),
		ModContent.ItemType<TollTome>(), ModContent.ItemType<WardenStaff>()];
}
