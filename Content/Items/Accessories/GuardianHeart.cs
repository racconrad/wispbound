using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Items.Accessories;

public class GuardianHeart : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.accessory = true;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 3);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.statDefense += 3;
		player.statManaMax2 += 20;
		player.buffImmune[BuffID.OnFire] = true;
		if (hideVisual || Main.dedServ || Main.GameUpdateCount % 4 != 0) return;
		GuardianElement[] elements = { GuardianElement.Forest, GuardianElement.Ocean, GuardianElement.Desert };
		for (int i = 0; i < 3; i++) {
			float angle = Main.GameUpdateCount * 0.05f + i * MathHelper.TwoPi / 3f;
			Vector2 at = player.MountedCenter + new Vector2(MathF.Cos(angle) * 34f, MathF.Sin(angle) * 14f);
			new GlowParticle(at, Vector2.Zero, elements[i].Mid, 0.5f, 18).Emit();
		}
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<ForestWill>(2).AddIngredient<OceanWill>(2)
		.AddIngredient<DesertWill>(2).AddIngredient(ItemID.LifeCrystal)
		.AddRecipeGroup("Wispbound:EvilBar", 10).AddTile(TileID.Anvils).Register();
}
