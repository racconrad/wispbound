using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Caverns;
using Wispbound.Content.Projectiles.Caverns;

namespace Wispbound.Content.Items.Weapons.Caverns;

public class KnockerMaul : ModItem, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Item.width = 60;
		Item.height = 58;
		Item.damage = 18;
		Item.DamageType = DamageClass.Melee;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTime = Item.useAnimation = 25;
		Item.UseSound = SoundID.Item1;
		Item.knockBack = 6f;
		Item.autoReuse = true;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 55);
	}

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		if (player.whoAmI != Main.myPlayer)
			return;
		Vector2 center = target.Center;
		int damage = Math.Max(1, player.GetWeaponDamage(Item) * 2 / 5);
		int dropped = 0;
		foreach (NPC npc in Main.npc.Where(n => n.CanBeChasedBy() && n.DistanceSQ(center) <= 160f * 160f)
			.OrderBy(n => n.DistanceSQ(center))) {
			if (!CavernTerrain.FindCeiling(npc.Center, out Vector2 drop))
				continue;
			Projectile.NewProjectile(player.GetSource_ItemUse(Item), drop, Vector2.UnitY * 2f,
				ModContent.ProjectileType<MaulRock>(), damage, 1f, player.whoAmI);
			if (++dropped == 3)
				break;
		}
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.DemoniteBar, ItemID.CrimtaneBar })
			CreateRecipe().AddIngredient<SpiritEssence>(7)
				.AddIngredient(bar, 5).AddTile(TileID.Anvils).Register();
	}
}
