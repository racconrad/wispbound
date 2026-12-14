using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Dungeon;

/// <summary>Short-lived skeletal ally (10 s) reassembled from slain foes by Dungeon weapons.</summary>
public class ReassembledBoneAlly : ModProjectile, IMarkSource
{
	private static readonly Color BoneTint = new(255, 244, 216);
	public const int StyleMelee = 0;
	public const int StyleRanged = 1;
	public const int StyleMagic = 2;
	public const int StyleSummon = 3;
	private const int MaxAllies = 3;

	public Mark Mark => Mark.Void;
	private int Style => (int)Projectile.ai[0];
	private ref float Age => ref Projectile.localAI[0];
	private ref float FireTimer => ref Projectile.localAI[1];

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 22;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 360;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 32;
	}

	public static void Spawn(Player owner, Vector2 pos, int style, int damage) {
		if (Main.myPlayer != owner.whoAmI)
			return;
		int type = ModContent.ProjectileType<ReassembledBoneAlly>();
		int count = 0;
		Projectile oldest = null;
		foreach (Projectile p in Main.ActiveProjectiles) {
			if (p.owner == owner.whoAmI && p.type == type) {
				count++;
				if (oldest == null || p.timeLeft < oldest.timeLeft)
					oldest = p;
			}
		}
		if (count >= MaxAllies && oldest != null)
			oldest.Kill();

		SoundEngine.PlaySound(SoundID.NPCHit2 with { Pitch = 0.25f, Volume = 0.65f }, pos);
		Projectile.NewProjectile(owner.GetSource_FromThis(), pos, new Vector2(0f, -2f), type,
			(int)(damage * 0.4f), 3f, owner.whoAmI, style);
	}

	public override bool? CanDamage() => Age > 24f && Style != StyleRanged;

	public override void AI() {
		ConfigureClass();
		Age++;
		Lighting.AddLight(Projectile.Center, 0.3f, 0.2f, 0.5f);

		if (Age <= 24f) {
			Projectile.velocity *= 0.88f;
			if (Main.netMode != NetmodeID.Server && Age % 3 == 0) {
				Vector2 offset = Main.rand.NextVector2CircularEdge(28f, 28f);
				VfxArt.SpawnDust(Projectile.Center + offset, -offset * 0.12f, DustID.TintableDustLighted, BoneTint, 1f);
			}
			return;
		}

		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) {
			Projectile.Kill();
			return;
		}
		NPC target = FindTarget(owner);
		if (target == null) {
			Vector2 home = owner.Center + new Vector2(-owner.direction * 52f, -34f);
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (home - Projectile.Center).SafeNormalize(Vector2.Zero) * 7f, 0.1f);
			return;
		}

		if (Style == StyleRanged) {
			Vector2 perch = target.Center + new Vector2(target.Center.X < Projectile.Center.X ? 140f : -140f, -50f);
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (perch - Projectile.Center).SafeNormalize(Vector2.Zero) * 8.5f, 0.1f);
			if (++FireTimer >= 42f && Main.myPlayer == Projectile.owner) {
				FireTimer = 0f;
				Vector2 vel = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 11f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel,
					ModContent.ProjectileType<AllyBoneShard>(), Projectile.damage, 2f, Projectile.owner);
			}
			return;
		}

		float speed = Style == StyleMelee ? 12.5f : 10.5f;
		Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed;
		Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.14f);
		Projectile.rotation = Projectile.velocity.X * 0.04f;
	}

	public override void OnKill(int timeLeft) {
		if (Style == StyleMagic && Main.myPlayer == Projectile.owner) {
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc.CanBeChasedBy(Projectile) && npc.Distance(Projectile.Center) < 100f)
					Main.player[Projectile.owner].ApplyDamageToNPC(npc, Projectile.damage, 3f, 0, false, DamageClass.Magic, true);
			}
		}
	}

	private void ConfigureClass() {
		Projectile.DamageType = Style switch {
			StyleMelee => DamageClass.Melee,
			StyleRanged => DamageClass.Ranged,
			StyleMagic => DamageClass.Magic,
			_ => DamageClass.Summon,
		};
	}

	private NPC FindTarget(Player owner) {
		NPC best = null;
		float bestDist = 560f;
		foreach (NPC npc in Main.ActiveNPCs) {
			float d = npc.Distance(Projectile.Center);
			if (d < bestDist && npc.CanBeChasedBy(Projectile) && npc.Distance(owner.Center) < 760f) {
				bestDist = d;
				best = npc;
			}
		}
		return best;
	}
}
