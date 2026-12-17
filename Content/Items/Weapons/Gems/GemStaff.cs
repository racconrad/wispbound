using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Gems;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Prism;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons.Gems;

// A staff with three sockets. Which gems sit in them decides how the bolt flies and what it does on hitting.
public class GemStaff : PlaceholderItem, IMarkSource
{
	public int Packed;

	protected override int Look => ItemID.AmberStaff;

	public Mark Mark => GemTraits.MarkOf(GemPack.Dominant(Packed));

	public override void SetDefaults() {
		Item.width = Item.height = 40;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 34;
		Item.mana = 8;
		Item.knockBack = 3f;
		Item.useTime = Item.useAnimation = 26;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item43;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<GemBolt>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 3);
	}

	// Diamonds add damage and crit; topaz add bolts to the fan.
	public override void ModifyWeaponDamage(Player player, ref StatModifier damage) => damage += 0.12f * GemPack.Count(Packed, 5);

	public override void ModifyWeaponCrit(Player player, ref float crit) => crit += 8f * GemPack.Count(Packed, 5);

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		int bolts = 1 + GemPack.Count(Packed, 1);
		for (int i = 0; i < bolts; i++)
			Projectile.NewProjectile(source, position, velocity.RotatedBy((i - (bolts - 1) / 2f) * 0.14f), type, damage, knockback, player.whoAmI, Packed);
		return false;
	}

	public override void SaveData(TagCompound tag) => tag["gems"] = Packed;

	public override void LoadData(TagCompound tag) => Packed = tag.GetInt("gems");

	public override void NetSend(System.IO.BinaryWriter writer) => writer.Write(Packed);

	public override void NetReceive(System.IO.BinaryReader reader) => Packed = reader.ReadInt32();

	public override bool CanRightClick() => true;

	public override bool ConsumeItem(Player player) => false;

	public override void RightClick(Player player) => player.GetModPlayer<GemPanelPlayer>().Staff = Item;

	public override void ModifyTooltips(List<TooltipLine> tooltips) {
		for (int i = 0; i < GemPack.Slots; i++) {
			int gem = GemPack.Get(Packed, i);
			tooltips.Add(new TooltipLine(Mod, "Socket" + i, gem < 0 ? Language.GetTextValue("Mods.Wispbound.Gems.Empty")
				: Lang.GetItemNameValue(GemTraits.ItemOf(gem)) + ": " + Language.GetTextValue("Mods.Wispbound.Gems.Effect." + gem)) {
				OverrideColor = GemTraits.ColorOf(gem) });
		}
	}

	// A dot for each socket, lit in its gem's colour.
	public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale) {
		for (int i = 0; i < GemPack.Slots; i++) {
			int gem = GemPack.Get(Packed, i);
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)position.X + 6 + i * 8, (int)position.Y + 4, 6, 6),
				gem < 0 ? new Color(40, 40, 50) : GemTraits.ColorOf(gem));
		}
	}

	// An old gem staff is the core of it: one of any of the six, with gold or platinum and the glint of fallen stars.
	public override void AddRecipes() {
		foreach (int staff in new[] { ItemID.AmethystStaff, ItemID.TopazStaff, ItemID.SapphireStaff, ItemID.EmeraldStaff, ItemID.RubyStaff, ItemID.DiamondStaff })
			foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar })
				CreateRecipe().AddIngredient(staff).AddIngredient(bar, 12).AddIngredient(ItemID.FallenStar, 5).AddTile(TileID.Anvils).Register();
	}
}
