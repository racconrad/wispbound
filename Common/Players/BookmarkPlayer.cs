using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Players;

// The Oracle's bookmarks: the world's evil decides which one it drops.
// Rotten: hits poison, and every fifth hit on a poisoned foe bursts in rotten ink that hurts those around it.
// Bleeding: hits draw a drop of blood back to the wearer, which heals on arrival.
public class BookmarkPlayer : ModPlayer
{
	private const int PoisonTicks = 240, HealCooldown = 30, HealAmount = 2, BurstEvery = 5, BurstDamage = 12;
	private static readonly Color Rot = new(130, 200, 70), Blood = new(220, 40, 60);

	public bool rotten, bleeding;
	private int healWait, hits;

	public override void ResetEffects() {
		rotten = false;
		bleeding = false;
		if (healWait > 0)
			healWait--;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Strike(target);

	public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) => Strike(target);

	private void Strike(NPC target) {
		if (target.friendly || target.immortal || target.lifeMax <= 5)
			return;
		if (rotten) {
			if (target.HasBuff(BuffID.Poisoned) && ++hits >= BurstEvery) {
				hits = 0;
				RotBurst(target);
			}
			target.AddBuff(BuffID.Poisoned, PoisonTicks);
		}
		if (bleeding && healWait == 0 && Player.statLife < Player.statLifeMax2) {
			healWait = HealCooldown;
			Player.Heal(HealAmount);
			if (!Main.dedServ)
				for (int i = 0; i < 4; i++)
					new GlowParticle(target.Center, (Player.Center - target.Center) * 0.05f + Main.rand.NextVector2Circular(1.5f, 1.5f), Blood, 0.5f, 20).Emit();
		}
	}

	private void RotBurst(NPC origin) {
		if (!Main.dedServ) {
			SoundEngine.PlaySound(SoundID.NPCDeath1 with { Pitch = -0.4f, Volume = 0.6f }, origin.Center);
			new RingParticle(origin.Center, Rot, 10f, 120f, 18).Emit();
			for (int i = 0; i < 10; i++)
				new SmokeParticle(origin.Center, Main.rand.NextVector2Circular(3f, 3f), new Color(40, 60, 20), 0.5f, 1.1f, 30, 0.9f, 0.04f).Emit();
		}
		if (Player.whoAmI != Main.myPlayer) return;
		foreach (NPC npc in Main.ActiveNPCs)
			if (!npc.friendly && !npc.dontTakeDamage && npc.lifeMax > 5 && npc.DistanceSQ(origin.Center) < 120f * 120f)
				Player.ApplyDamageToNPC(npc, BurstDamage, 0f, 0, false);
	}
}
