using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Corruption;

namespace Wispbound.Content.Items.Weapons.Corruption;

public class LikhoCleaver : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Item.width = Item.height = 46;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 26;
		Item.knockBack = 4.5f;
		Item.useTime = Item.useAnimation = 23;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
		MisfortuneNPC mf = target.GetGlobalNPC<MisfortuneNPC>();
		if (mf.MisfortuneTicks > 0 && ++mf.CleaverHits >= 3) {
			mf.CleaverHits = 0;
			modifiers.SetCrit();
		}
	}

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
		target.GetGlobalNPC<MisfortuneNPC>().MisfortuneTicks = 300;

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.DemoniteBar, 10).AddTile(TileID.Anvils).Register();
}
