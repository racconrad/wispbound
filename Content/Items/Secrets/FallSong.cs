using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Secrets;

public class FallSong : ModItem
{
	public override void SetDefaults() {
		Item.damage = 34;
		Item.DamageType = DamageClass.Melee;
		Item.width = Item.height = 64;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.knockBack = 4f;
		Item.autoReuse = true;
		Item.UseSound = SoundID.Item1;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 2);
	}

	// Water bursts out of whoever is struck.
	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		for (int i = 0; i < 3; i++) {
			Projectile drop = Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), target.Center,
				new Vector2((i - 1) * 4f, -6f), ProjectileID.WaterBolt, Item.damage / 2, 1f, player.whoAmI);
			drop.DamageType = DamageClass.Melee;
			drop.penetrate = 2;
		}
	}
}
