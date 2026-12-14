using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Weapons.Mire;

namespace Wispbound.Content.Projectiles.Mire;

public class SluiceHookHead : ModProjectile, IMarkSource
{
	private const int ChargeTicks = 90;
	private ref float Flight => ref Projectile.ai[0];
	private ref float Charge => ref Projectile.ai[1];
	private bool IsOwner => Main.myPlayer == Projectile.owner;
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 22;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.friendly = true;
		Projectile.timeLeft = 120;
	}

	public override bool ShouldUpdatePosition() => Flight == 1f;
	public override bool? CanDamage() => Flight == 1f ? null : false;

	public override void AI() {
		Player player = Main.player[Projectile.owner];
		if (!player.active || player.dead) {
			Projectile.Kill();
			return;
		}

		if (Flight == 1f) {
			if (Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				Projectile.timeLeft = 24;
				if (!Main.dedServ)
					SoundEngine.PlaySound(WeaponAudio.SporeSwing, Projectile.Center);
			}
			Projectile.tileCollide = true;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
			return;
		}

		Projectile.tileCollide = false;
		if (IsOwner && (player.noItems || player.CCed || player.HeldItem.ModItem is not SluiceHook)) {
			Projectile.Kill();
			return;
		}
		Projectile.timeLeft = 2;
		Projectile.Center = player.MountedCenter;
		player.heldProj = Projectile.whoAmI;
		player.ChangeDir(Projectile.velocity.X < 0f ? -1 : 1);
		player.SetDummyItemTime(2);
		if (Charge < ChargeTicks)
			Charge++;

		if (IsOwner) {
			Vector2 aim = (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);
			if (Vector2.DistanceSquared(aim * 13f, Projectile.velocity) > 0.25f) {
				Projectile.velocity = aim * 13f;
				Projectile.netUpdate = true;
			}
			if (!player.channel) {
				Release(player, aim);
				return;
			}
		}

		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
		if (!Main.dedServ) {
			Lighting.AddLight(Projectile.Center, 0.05f, 0.25f * Charge / ChargeTicks, 0.2f);
			if (Charge == ChargeTicks - 1f)
				SoundEngine.PlaySound(WeaponAudio.SporeCast with { Pitch = 0.2f }, Projectile.Center);
			if (Charge >= 12f && (Main.GameUpdateCount % 8 == 0 || Charge == ChargeTicks - 1f)) {
				Dust spray = Dust.NewDustPerfect(Projectile.Center + Projectile.velocity * 0.4f, DustID.Water, new Vector2(0f, -1.6f));
				spray.noGravity = true;
			}
		}
	}

	private void Release(Player player, Vector2 aim) {
		Flight = 1f;
		Projectile.tileCollide = true;
		Projectile.timeLeft = 24;
		Projectile.velocity = aim * 13f;
		Projectile.netUpdate = true;
		float strength = Charge / ChargeTicks;
		int direction = aim.X < 0f ? -1 : 1;
		Vector2 start = player.Bottom + new Vector2(0, -7);
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), start, new Vector2(direction * (4f + strength * 4f), 0f),
			ModContent.ProjectileType<SluiceWave>(), System.Math.Max(1, (int)(Projectile.damage * (0.40f + strength * 0.85f))), 2f, Projectile.owner, strength);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		// The hit packet carries this pull as knockback, so it also works on the server.
		modifiers.HitDirectionOverride = target.Center.X < Main.player[Projectile.owner].Center.X ? 1 : -1;
		modifiers.Knockback *= 1.85f;
	}
}
