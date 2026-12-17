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

public class GemBlade : ModItem, IMarkSource, IGemSocketed
{
	public int Packed { get; set; }
	public int Sockets => 3;
	public bool Hard => false;
	public Mark Mark => GemTraits.MarkOf(GemPack.Dominant(Packed));

	public override void SetDefaults() {
		Item.width = Item.height = 46;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 38;
		Item.knockBack = 5.5f;
		Item.useTime = Item.useAnimation = 24;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<GemBolt>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 3);
	}

	public override void ModifyWeaponDamage(Player player, ref StatModifier damage) => GemSocketHelper.ModifyDamage(this, ref damage);
	public override void ModifyWeaponCrit(Player player, ref float crit) => GemSocketHelper.ModifyCrit(this, ref crit);

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		GemSocketHelper.FireFan(this, source, position, velocity, (int)(damage * 0.75f), knockback * 0.5f, player.whoAmI, DamageClass.Melee);
		return false;
	}

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		var source = player.GetSource_ItemUse(Item);
		for (int gem = 0; gem < GemTraits.Count; gem++) {
			int level = GemPack.Count(Packed, gem);
			if (level > 0) GemTraits.Hit(player, source, target, gem, level, damageDone, DamageClass.Melee);
		}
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
