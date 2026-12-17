using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Pets;

namespace Wispbound.Content.Buffs.Pets;

public abstract class RaccoonBuffBase : ModBuff
{
	protected abstract int Pet { get; }

	public override void SetStaticDefaults() {
		Main.buffNoTimeDisplay[Type] = true;
		Main.vanityPet[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		bool unused = false;
		player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref unused, Pet);
	}
}

public class RaccoonPetBuff : RaccoonBuffBase
{
	protected override int Pet => ModContent.ProjectileType<RaccoonPet>();
}

public class PrismaticRaccoonBuff : RaccoonBuffBase
{
	protected override int Pet => ModContent.ProjectileType<PrismaticRaccoonPet>();
}
