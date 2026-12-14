using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Mushroom;
using Wispbound.Content.Projectiles.Mushroom;

namespace Wispbound.Content.Items.Weapons.Mushroom;

public class ChronoCleaver : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;
	private int swingCount;

	public override void SetDefaults() {
		Item.width = Item.height = 46;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 25;
		Item.knockBack = 5f;
		Item.useTime = Item.useAnimation = 20;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(silver: 80);
	}

	public override bool? UseItem(Player player) {
		if (player.whoAmI == Main.myPlayer && ++swingCount >= 3) {
			swingCount = 0;
			Vector2 ahead = player.Center + new Vector2(player.direction * 96f, 0f);
			FairyRingZone.Spawn(player.GetSource_ItemUse(Item), player.whoAmI, ahead, 88f,
				FairyRingZone.StyleMelee, player.GetWeaponDamage(Item) / 2);
		}
		return true;
	}

	public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
		if (FairyRingSlow.IsSlowed(target))
			modifiers.SourceDamage *= 1.25f;
	}

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		if (hit.Crit)
			FairyRingZone.Spawn(player.GetSource_ItemUse(Item), player.whoAmI, target.Center, 88f,
				FairyRingZone.StyleMelee, player.GetWeaponDamage(Item) / 2);
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.GlowingMushroom, 30)
		.AddIngredient(ItemID.Bone, 8)
		.AddTile(TileID.Anvils)
		.Register();
}
