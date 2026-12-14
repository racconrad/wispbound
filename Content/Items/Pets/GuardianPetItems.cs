using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Pets;

public abstract class GuardianPetItem : ModItem
{
	protected void Defaults(int pet, int buff) {
		Item.DefaultToVanitypet(pet, buff);
		Item.width = Item.height = 24;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(silver: 50);
	}

	public override bool? UseItem(Player player) {
		if (player.whoAmI == Main.myPlayer) player.AddBuff(Item.buffType, 3600);
		return true;
	}
}

public class GladeSeed : GuardianPetItem
{
	public override void SetDefaults() => Defaults(ModContent.ProjectileType<GladePet>(), ModContent.BuffType<GladePetBuff>());
}

public class TidePearl : GuardianPetItem
{
	public override void SetDefaults() => Defaults(ModContent.ProjectileType<TidePet>(), ModContent.BuffType<TidePetBuff>());
}

public class OasisCinder : GuardianPetItem
{
	public override void SetDefaults() => Defaults(ModContent.ProjectileType<OasisPet>(), ModContent.BuffType<OasisPetBuff>());
}
