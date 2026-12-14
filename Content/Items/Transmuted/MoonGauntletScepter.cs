using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Weapons;
using Wispbound.Content.Projectiles.Abyss;

namespace Wispbound.Content.Items.Transmuted;

// The scepter after the Golem: each crushing grip calls the Champion's sword down.
public class MoonGauntletScepter : GauntletScepter
{
	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 70;
		Item.shoot = ModContent.ProjectileType<MoonGauntletMinion>();
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(gold: 8);
	}
}
