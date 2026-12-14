using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Marble;

// Turned to stone: the enemy cannot move until it passes. Bosses only slow down.
public class Petrified : ModBuff
{
	public override string Texture => "Terraria/Images/Buff_" + BuffID.Stoned;
	public override void SetStaticDefaults() => Main.debuff[Type] = true;
}

public class StoneTouch : GlobalNPC
{
	public override void PostAI(NPC npc) {
		if (npc.HasBuff<Petrified>()) npc.velocity *= npc.boss ? 0.9f : 0f;
		else if (npc.HasBuff<GorgonTag>() && !npc.boss) npc.velocity *= 0.94f;
	}

	public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
		if (npc.HasBuff<GorgonTag>() && (projectile.minion || ProjectileID.Sets.MinionShot[projectile.type]))
			modifiers.FlatBonusDamage += GorgonTag.TagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
	}

	public override void DrawEffects(NPC npc, ref Color drawColor) {
		if (npc.HasBuff<Petrified>()) drawColor = Color.Lerp(drawColor, new Color(200, 200, 205), 0.75f);
		else if (npc.HasBuff<GorgonTag>()) drawColor = Color.Lerp(drawColor, new Color(210, 210, 215), 0.35f);
	}
}
