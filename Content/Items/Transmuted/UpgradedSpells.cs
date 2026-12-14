using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Weapons;
using Wispbound.Content.Projectiles.Transmuted;

namespace Wispbound.Content.Items.Transmuted;

public class PrismCaster : ShardCaster
{
	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 46;
		Item.mana = 10;
		Item.shoot = ModContent.ProjectileType<PrismBurst>();
		Item.shootSpeed = 12f;
		Item.autoReuse = true;
		Item.rare = ItemRarityID.Pink;
	}

	public override void AddRecipes() { }
}

public class MoonSerpentTome : SerpentCoilTome
{
	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 55;
		Item.mana = 14;
		Item.shoot = ModContent.ProjectileType<MoonSerpentProj>();
		Item.shootSpeed = 8f;
		Item.rare = ItemRarityID.Pink;
	}

	public override void AddRecipes() { }
}
