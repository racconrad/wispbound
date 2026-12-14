using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Snow;

/// <summary>
/// Frost stacks, freeze and chill slow. The stack count lives in a FrostRime projectile per (owner, enemy)
/// so it syncs in multiplayer without a custom packet.
/// </summary>
public class FrostStacks : GlobalNPC
{
	public const int Max = 5;
	private int held;
	private bool boss;

	public override bool InstancePerEntity => true;
	public bool Frozen => held > 0 && !boss;

	private static bool IsBoss(NPC npc) => npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type]
		|| npc.realLife >= 0 && Main.npc[npc.realLife].boss;

	public void Hold(NPC npc) {
		held = 2;
		boss = IsBoss(npc);
	}

	private static Projectile Find(NPC npc, int owner) {
		int type = ModContent.ProjectileType<FrostRime>();
		foreach (Projectile rime in Main.ActiveProjectiles) {
			if (rime.type == type && rime.owner == owner && rime.ai[0] == npc.whoAmI && rime.ai[1] == npc.netID)
				return rime;
		}
		return null;
	}

	/// <summary>Call from ModifyHitNPC (owner side): the hit that shatters a brittle enemy deals double.</summary>
	public static void ModifyHit(NPC npc, int owner, ref NPC.HitModifiers modifiers) {
		if (Find(npc, owner)?.ai[2] >= Max)
			modifiers.FinalDamage *= 2f;
	}

	/// <summary>Call from OnHitNPC (owner side): adds a stack, or shatters a brittle enemy.</summary>
	public static void Hit(NPC npc, int owner) {
		if (Main.myPlayer != owner)
			return;
		Projectile rime = Find(npc, owner);
		if (rime?.ai[2] >= Max) {
			rime.Kill();
			return;
		}
		if (!npc.active || npc.life <= 0)
			return;

		if (rime == null) {
			Projectile.NewProjectile(Main.player[owner].GetSource_Misc("FrostRime"), npc.Center, Vector2.Zero,
				ModContent.ProjectileType<FrostRime>(), 0, 0f, owner, npc.whoAmI, npc.netID, 1f);
			return;
		}
		rime.ai[2]++;
		rime.localAI[0] = 0f;
		rime.netUpdate = true;
	}

	public override bool PreAI(NPC npc) {
		if (!Frozen)
			return true;

		npc.velocity.X = 0f;
		if (npc.noGravity || npc.velocity.Y < 0f)
			npc.velocity.Y = 0f;
		return false;
	}

	public override void PostAI(NPC npc) {
		float slow = held > 0 && boss ? 0.5f : npc.HasBuff(BuffID.Chilled) && !IsBoss(npc) ? 0.3f : 0f;
		// Offsetting the coming movement slows the enemy without compounding on the velocity its AI keeps.
		npc.position.X -= npc.velocity.X * slow;
		if (npc.noGravity)
			npc.position.Y -= npc.velocity.Y * slow;
		if (held > 0)
			held--;
	}

	public override void DrawEffects(NPC npc, ref Color drawColor) {
		if (held > 0 || npc.HasBuff(BuffID.Chilled))
			drawColor = drawColor.MultiplyRGB(held > 0 ? new Color(120, 190, 255) : new Color(190, 220, 255));
	}
}
