using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Gems;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Materials.Gems;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons.Gems;

public class GemBow : ModItem, IMarkSource, IGemSocketed
{
	public int Packed { get; set; }
	public int Sockets => 3;
	public bool Hard => false;
	public Mark Mark => GemTraits.MarkOf(GemPack.Dominant(Packed));

	public override void SetDefaults() {
		Item.width = 28;
		Item.height = 46;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 30;
		Item.knockBack = 2.5f;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item5;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.useAmmo = AmmoID.Arrow;
		Item.shoot = ModContent.ProjectileType<GemBolt>();
		Item.shootSpeed = 12f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 3);
	}

	public override void ModifyWeaponDamage(Player player, ref StatModifier damage) => GemSocketHelper.ModifyDamage(this, ref damage);
	public override void ModifyWeaponCrit(Player player, ref float crit) => GemSocketHelper.ModifyCrit(this, ref crit);

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		GemSocketHelper.FireFan(this, source, position, velocity, damage, knockback, player.whoAmI, DamageClass.Ranged);
		return false;
	}

	public override bool CanRightClick() => true;
	public override bool ConsumeItem(Player player) => false;
	public override void RightClick(Player player) => player.GetModPlayer<GemPanelPlayer>().Staff = Item;
	public override void SaveData(TagCompound tag) => tag["gems"] = Packed;
	public override void LoadData(TagCompound tag) => Packed = tag.GetInt("gems");
	public override void NetSend(System.IO.BinaryWriter writer) => writer.Write(Packed);
	public override void NetReceive(System.IO.BinaryReader reader) => Packed = reader.ReadInt32();
	public override void ModifyTooltips(List<TooltipLine> tooltips) => GemSocketHelper.AddTooltips(Mod, this, tooltips);
	public override void PostDrawInInventory(SpriteBatch sb, Vector2 pos, Rectangle frame, Color dc, Color ic, Vector2 origin, float scale) => GemSocketHelper.DrawDots(this, sb, pos);

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar })
			CreateRecipe().AddIngredient<PrismaticCrystal>(6).AddIngredient(bar, 10).AddTile(TileID.Anvils).Register();
	}
}
