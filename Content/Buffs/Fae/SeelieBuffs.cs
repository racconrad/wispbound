using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Buffs.Fae;

public abstract class SeelieBuffBase : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}
}

public class FireflyFaeBuff : SeelieBuffBase
{
	public override void Update(Player player, ref int buffIndex) {
		player.pickSpeed -= 0.08f;
		player.tileSpeed += 0.08f;
		Lighting.AddLight(player.Center, 0.45f, 0.44f, 0.18f);
	}
}

public class FrostFaeBuff : SeelieBuffBase
{
	public override void Update(Player player, ref int buffIndex) {
		player.buffImmune[BuffID.Frostburn] = true;
		player.buffImmune[BuffID.Frostburn2] = true;
		if (player.slippy || player.slippy2 || IsStandingOnIce(player))
			player.moveSpeed += 0.05f;
	}

	private static bool IsStandingOnIce(Player player) {
		int tx = (int)(player.Center.X / 16f);
		int ty = (int)((player.Bottom.Y + 4f) / 16f);
		if (!WorldGen.InWorld(tx, ty))
			return false;
		Tile t = Main.tile[tx, ty];
		return t.HasTile && TileID.Sets.Ices[t.TileType];
	}
}

public class MirageFaeBuff : SeelieBuffBase
{
	public override void Update(Player player, ref int buffIndex) {
		player.moveSpeed += 0.06f;
		player.jumpSpeedBoost += 0.6f;
		player.buffImmune[BuffID.WindPushed] = true;
	}
}

public class KodamaBuff : SeelieBuffBase
{
	public override void Update(Player player, ref int buffIndex) => player.lifeRegen += 4;
}

public class FoamFaeBuff : SeelieBuffBase
{
	public override void Update(Player player, ref int buffIndex) {
		player.accFlipper = true;
		player.breathMax += 100;
	}
}

public class PrismFaeBuff : SeelieBuffBase
{
	public override void Update(Player player, ref int buffIndex) {
		player.manaRegenBonus += 8;
		player.GetCritChance(DamageClass.Generic) += 4f;
	}
}

public class SporeFaeBuff : SeelieBuffBase
{
	public override void Update(Player player, ref int buffIndex) {
		player.statDefense += 4;
		player.lifeRegen += 2;
	}
}

public class CloudFaeBuff : SeelieBuffBase
{
	public override void Update(Player player, ref int buffIndex) {
		player.slowFall = true;
		player.jumpSpeedBoost += 1.2f;
		player.noFallDmg = true;
	}
}

public class QuartzFaeBuff : SeelieBuffBase
{
	public override void Update(Player player, ref int buffIndex) {
		player.statDefense += 5;
		player.pickSpeed -= 0.1f;
	}
}
