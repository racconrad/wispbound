using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Buffs.Guardians;

public abstract class GuardianPetBuff : ModBuff
{
	protected abstract int Pet { get; }

	public override void SetStaticDefaults() {
		Main.buffNoTimeDisplay[Type] = true;
		Main.lightPet[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		bool unused = false;
		player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref unused, Pet);
	}
}

public class GladePetBuff : GuardianPetBuff
{
	protected override int Pet => ModContent.ProjectileType<GladePet>();
}

public class TidePetBuff : GuardianPetBuff
{
	protected override int Pet => ModContent.ProjectileType<TidePet>();
}

public class OasisPetBuff : GuardianPetBuff
{
	protected override int Pet => ModContent.ProjectileType<OasisPet>();
}

public class TrinityBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<TrinityWisp>()]
			+ player.ownedProjectileCounts[ModContent.ProjectileType<Projectiles.Transmuted.MoonTrinityWisp>()] > 0) player.buffTime[buffIndex] = 18000;
		else player.DelBuff(buffIndex--);
	}
}
