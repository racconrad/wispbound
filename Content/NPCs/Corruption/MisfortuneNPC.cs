using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Corruption;

namespace Wispbound.Content.NPCs.Corruption;

public class MisfortuneNPC : GlobalNPC
{
	public override bool InstancePerEntity => true;
	public int MisfortuneTicks;
	public int RicochetCooldown;
	public int CleaverHits;

	public override void ResetEffects(NPC npc) {
		if (MisfortuneTicks > 0)
			MisfortuneTicks--;
		if (RicochetCooldown > 0)
			RicochetCooldown--;
	}

	public override void PostAI(NPC npc) {
		if (MisfortuneTicks > 0 && !Main.dedServ && Main.rand.NextBool(6)) {
			Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.CursedTorch, 0f, -0.5f);
			d.noGravity = true;
		}
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
		// Misfortune: enemy heavy strikes / crits fizzle (-30% damage, zero variance spike).
		if (MisfortuneTicks <= 0)
			return;
		modifiers.FinalDamage *= 0.70f;
		if (!Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item16 with { Pitch = -0.3f, Volume = 0.45f }, target.Center);
			for (int i = 0; i < 6; i++)
				Dust.NewDustPerfect(target.Center, DustID.Shadowflame, Main.rand.NextVector2Circular(2.5f, 2.5f));
		}
	}

	public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) =>
		TryRicochet(npc, player.whoAmI, damageDone, false);

	public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
		if (projectile.type == ModContent.ProjectileType<MisfortuneRicochet>())
			return;
		TryRicochet(npc, projectile.owner, damageDone, true);
	}

	private void TryRicochet(NPC source, int owner, int damageDone, bool fromProj) {
		if (MisfortuneTicks <= 0 || RicochetCooldown > 0 || damageDone <= 0 || Main.myPlayer != owner)
			return;
		NPC next = FindRicochetTarget(source, 224f);
		if (next == null)
			return;
		RicochetCooldown = 18;
		Vector2 vel = (next.Center - source.Center).SafeNormalize(Vector2.UnitX) * 12f;
		Projectile.NewProjectile(source.GetSource_OnHurt(Main.player[owner]), source.Center, vel,
			ModContent.ProjectileType<MisfortuneRicochet>(), System.Math.Max(5, (int)(damageDone * 0.45f)),
			1.5f, owner, ai0: source.whoAmI);
		// Notify any LikhoFamiliar owned by this player to snap-fire a hex bolt.
		int famType = ModContent.ProjectileType<LikhoFamiliar>();
		for (int i = 0; i < Main.maxProjectiles; i++) {
			Projectile p = Main.projectile[i];
			if (p.active && p.owner == owner && p.type == famType)
				p.ai[1] = 1f;
		}
	}

	private static NPC FindRicochetTarget(NPC exclude, float range) {
		NPC best = null;
		float bestSq = range * range;
		for (int i = 0; i < Main.maxNPCs; i++) {
			NPC n = Main.npc[i];
			if (!n.active || n.friendly || n.dontTakeDamage || n.whoAmI == exclude.whoAmI || n.lifeMax <= 5)
				continue;
			float d = n.DistanceSQ(exclude.Center);
			if (d < bestSq) {
				bestSq = d;
				best = n;
			}
		}
		return best;
	}
}
