using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Gems;
using Wispbound.Common.Reworks;
using Wispbound.Content.Items.Materials.Gems;
using Wispbound.Content.Projectiles.Reworks;

namespace Wispbound.Content.Items.Accessories;

// Forged from all seven gems: grants offensive stats and triggers a prism nova every fifth hit.
public class SevenGemAmulet : ModItem
{
	public override void SetDefaults() {
		Item.width = 28;
		Item.height = 30;
		Item.accessory = true;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 6);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.GetDamage(DamageClass.Generic) += 0.10f;
		player.GetCritChance(DamageClass.Generic) += 6f;
		player.GetArmorPenetration(DamageClass.Generic) += 4f;
		player.GetModPlayer<SevenGemAmuletPlayer>().Equipped = true;
	}

	public override void AddRecipes() {
		Recipe r = CreateRecipe().AddIngredient<PrismaticCrystal>(6);
		for (int g = 0; g < GemTraits.Count; g++)
			r.AddIngredient(GemTraits.ItemOf(g));
		r.AddTile(TileID.Anvils).Register();
	}
}

public class SevenGemAmuletPlayer : ModPlayer
{
	public bool Equipped;

	public override void ResetEffects() => Equipped = false;

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (!Equipped) return;
		if (Player.GetModPlayer<ReworkPlayer>().Every(1 << 23, 5)) {
			ReworkEffect.Spawn(Player, Player.GetSource_OnHit(target), EffectKind.Nova, EffectTone.Peel,
				target.Center, Vector2.Zero, System.Math.Max(12, damageDone), hit.DamageType);
		}
	}
}
