using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Buffs.Fae;

public class MisfortuneDebuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.debuff[Type] = true;
		Main.pvpBuff[Type] = true;
		Main.buffNoSave[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		player.GetCritChance(DamageClass.Generic) -= 5f;
		player.GetModPlayer<MisfortunePlayer>().misfortune = true;
	}

	public override void Update(NPC npc, ref int buffIndex) =>
		npc.GetGlobalNPC<MisfortuneGlobalNPC>().misfortune = true;
}

public class MisfortunePlayer : ModPlayer
{
	public bool misfortune;

	public override void ResetEffects() => misfortune = false;

	public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
		if (misfortune)
			modifiers.FinalDamage *= 1.05f;
	}
}

public class MisfortuneGlobalNPC : GlobalNPC
{
	public override bool InstancePerEntity => true;
	public bool misfortune;

	public override void ResetEffects(NPC npc) => misfortune = false;

	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (misfortune)
			modifiers.FinalDamage *= 1.05f;
	}
}
