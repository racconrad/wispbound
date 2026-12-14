using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Hallow;

/// <summary>Radiant feather left by Hallow weapons. Walk through it to pick up and relaunch at enemies.</summary>
public class FallenFeather : ModProjectile, IMarkSource
{
	public const int StyleMelee = 0;
	public const int StyleRanged = 1;
	public const int StyleMagic = 2;
	public const int StyleSummon = 3;
	private const int MaxActive = 8;
	internal static readonly Color Gold = new(255, 208, 96);

	public Mark Mark => Mark.Shard;
	private ref float Style => ref Projectile.ai[0];
	private ref float Age => ref Projectile.ai[1];

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.friendly = true;
		Projectile.tileCollide = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 480;
	}

	public override bool? CanDamage() => false;
	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.velocity *= 0.25f;
		return false;
	}

	public static void Drop(Projectile source, Vector2 pos, int style, int damage, float knockback) {
		if (Main.myPlayer != source.owner)
			return;
		SpawnCapped(source.GetSource_FromThis(), pos, source.owner, style, damage, knockback);
	}

	public static void DropFromPlayer(Player player, Vector2 pos, int style, int damage, float knockback) {
		if (Main.myPlayer != player.whoAmI)
			return;
		SpawnCapped(player.GetSource_FromThis(), pos, player.whoAmI, style, damage, knockback);
	}

	private static void SpawnCapped(Terraria.DataStructures.IEntitySource src, Vector2 pos, int owner,
		int style, int damage, float knockback) {
		int type = ModContent.ProjectileType<FallenFeather>();
		int count = 0;
		Projectile oldest = null;
		foreach (Projectile p in Main.ActiveProjectiles) {
			if (p.owner == owner && p.type == type) {
				count++;
				if (oldest == null || p.timeLeft < oldest.timeLeft)
					oldest = p;
			}
		}
		if (count >= MaxActive && oldest != null)
			oldest.Kill();

		Vector2 drift = new(Main.rand.NextFloat(-2.6f, 2.6f), Main.rand.NextFloat(-3.2f, -1.2f));
		Projectile.NewProjectile(src, pos, drift, type, damage, knockback, owner, style, 0f);
	}

	public override void AI() {
		Age++;
		Projectile.velocity.X *= 0.94f;
		Projectile.velocity.Y = MathHelper.Clamp(Projectile.velocity.Y + 0.04f, -3f, 0.8f);
		Projectile.rotation = (float)Math.Sin(Age * 0.1f) * 0.45f;
		Lighting.AddLight(Projectile.Center, 0.55f, 0.38f, 0.25f);

		if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(8))
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(0.15f, 0.15f),
				DustID.TintableDustLighted, Gold, 1f);

		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead || Age < 16f)
			return;

		float dist = Vector2.Distance(owner.Center, Projectile.Center);
		if (dist < 112f)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (owner.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 7f, 0.2f);
		if (dist > 44f)
			return;

		if (Main.myPlayer == Projectile.owner)
			Relaunch(owner);
		Projectile.Kill();
	}

	private void Relaunch(Player owner) {
		int style = (int)Style;
		Vector2 aim = FindLaunchDirection(owner);
		int dmg = (int)Math.Round(Projectile.damage * 1.35f);
		if (style == StyleMagic) {
			owner.statMana = Math.Min(owner.statManaMax2, owner.statMana + 6);
			owner.ManaEffect(6);
		}
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.Center, aim * 15f,
			ModContent.ProjectileType<RelaunchedFeather>(), dmg, Projectile.knockBack + 1f, owner.whoAmI, style);
		SoundEngine.PlaySound(SoundID.Item25 with { Pitch = 0.4f, Volume = 0.7f }, owner.Center);
	}

	private Vector2 FindLaunchDirection(Player owner) {
		NPC best = null;
		float bestDist = 640f;
		foreach (NPC npc in Main.ActiveNPCs) {
			float d = npc.Distance(owner.Center);
			if (d < bestDist && npc.CanBeChasedBy(Projectile)) {
				bestDist = d;
				best = npc;
			}
		}
		if (best != null)
			return (best.Center - owner.Center).SafeNormalize(Vector2.UnitX);
		return (Main.MouseWorld - owner.Center).SafeNormalize(new Vector2(owner.direction, 0f));
	}
}
