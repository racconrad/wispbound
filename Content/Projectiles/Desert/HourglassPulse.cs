using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;
using Wispbound.Content.NPCs.Desert;

namespace Wispbound.Content.Projectiles.Desert;

public class HourglassPulse : ModProjectile, IMarkSource
{
	// ai[0] = 0 in flight, or target.whoAmI + 1 after hitting a rewindable NPC so the server rewinds it cleanly.
	private ref float TargetSlot => ref Projectile.ai[0];
	private ref float RewindTicks => ref Projectile.ai[1];

	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Projectile.width = 16;
		Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 90;
		Projectile.tileCollide = true;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool? CanDamage() => TargetSlot == 0f ? null : false;

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		if (HourglassHistoryNPC.IsBoss(target))
			modifiers.SourceDamage *= 1.15f;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (HourglassHistoryNPC.IsBoss(target) || target.realLife >= 0) {
			Projectile.Kill();
			return;
		}

		TargetSlot = target.whoAmI + 1;
		RewindTicks = 0f;
		Projectile.velocity = Vector2.Zero;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 8;
		if (Main.myPlayer == Projectile.owner)
			Projectile.netUpdate = true;
	}

	public override void AI() {
		if (TargetSlot > 0f) {
			HandleRewind();
			return;
		}

		Projectile.rotation += 0.22f * (Projectile.velocity.X >= 0f ? 1f : -1f);
		if (Main.dedServ)
			return;

		Lighting.AddLight(Projectile.Center, 0.36f, 0.34f, 0.16f);
	}

	public override bool PreDraw(ref Color lightColor) => TargetSlot == 0f;

	private void HandleRewind() {
		int npcIndex = (int)TargetSlot - 1;
		if (npcIndex >= 0 && npcIndex < Main.maxNPCs && Main.npc[npcIndex].active) {
			NPC target = Main.npc[npcIndex];
			if (Main.netMode != NetmodeID.MultiplayerClient && Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				if (target.GetGlobalNPC<HourglassHistoryNPC>().TryRewind(target, out Vector2 fromCenter) && !Main.dedServ) {
					SpawnRewindTrail(fromCenter, target.Center);
					Projectile.localAI[1] = 1f;
				}
			}
			else if (!Main.dedServ && Projectile.localAI[1] == 0f && RewindTicks >= 1f) {
				Projectile.localAI[1] = 1f;
				SpawnRewindTrail(Projectile.Center, target.Center);
			}
		}

		if (++RewindTicks >= 6f)
			Projectile.Kill();
	}

	private void SpawnRewindTrail(Vector2 from, Vector2 to) {
		SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.45f, Pitch = 0.2f }, to);
		for (int i = 0; i <= 12; i++) {
			Vector2 pos = Vector2.Lerp(from, to, i / 12f);
			VfxArt.SpawnDust(pos + Main.rand.NextVector2Circular(5f, 5f), Vector2.Zero, DustID.TintableDustLighted,
				VfxPalette.For(this), 1f);
		}
	}
}
