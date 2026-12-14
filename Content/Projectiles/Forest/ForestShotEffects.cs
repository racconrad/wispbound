using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Weapons.Forest;

namespace Wispbound.Content.Projectiles.Forest;

public class ForestShotEffects : GlobalProjectile
{
	public override bool InstancePerEntity => true;
	private bool guided;
	private bool fromDecoyBow;

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		fromDecoyBow = projectile.ModProjectile is not DecoyLantern &&
			source is EntitySource_ItemUse_WithAmmo { Item.ModItem: DecoyBow };
	}

	public override bool PreAI(Projectile projectile) {
		if (!projectile.friendly || projectile.hostile || projectile.damage <= 0 || projectile.owner < 0 || projectile.owner >= Main.maxPlayers ||
			projectile.minion || projectile.sentry) return true;

		if (projectile.owner == Main.myPlayer) CheckForestLights(projectile);
		if (guided || fromDecoyBow) ApplyHaunt(projectile);
		return true;
	}

	private void CheckForestLights(Projectile projectile) {
		Player owner = Main.player[projectile.owner];
		bool guideNearby = !guided && projectile.velocity != Vector2.Zero && owner.ownedProjectileCounts[ModContent.ProjectileType<LanternBearer>()] > 0;
		bool arrow = (fromDecoyBow || projectile.arrow) && owner.ownedProjectileCounts[ModContent.ProjectileType<DecoyLantern>()] > 0;
		if (!guideNearby && !arrow) return;
		foreach (Projectile other in Main.ActiveProjectiles) {
			if (other.owner != projectile.owner || other.whoAmI == projectile.whoAmI) continue;
			if (guideNearby && other.ModProjectile is LanternBearer bearer && CrossesLight(projectile, bearer.LanternCenter)) {
				ApplyGuide(projectile);
				projectile.netUpdate = true;
				guideNearby = false;
			}
			if (arrow && other.ModProjectile is DecoyLantern decoy) decoy.TryDetonate(projectile);
			if (!guideNearby && !arrow) break;
		}
	}

	private static bool CrossesLight(Projectile shot, Vector2 lantern) {
		Vector2 offset = lantern - shot.Center;
		Vector2 step = shot.velocity;
		float lengthSq = step.LengthSquared();
		Vector2 nearest = lengthSq > 0f ? step * MathHelper.Clamp(Vector2.Dot(offset, step) / lengthSq, 0f, 1f) : Vector2.Zero;
		return (offset - nearest).LengthSquared() <= LanternBearer.LightRadius * LanternBearer.LightRadius;
	}

	private void ApplyGuide(Projectile projectile) {
		guided = true;
		if (projectile.penetrate > 0) projectile.penetrate++;
		if (projectile.maxPenetrate > 0) projectile.maxPenetrate++;
	}

	private static void ApplyHaunt(Projectile projectile) {
		var resonance = projectile.GetGlobalProjectile<ResonanceGlobalProjectile>();
		resonance.Mark = Mark.Haunt;
		resonance.Ineligible = false;
	}

	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter) {
		bitWriter.WriteBit(guided);
		bitWriter.WriteBit(fromDecoyBow);
	}

	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader) {
		bool guideReceived = bitReader.ReadBit();
		fromDecoyBow = bitReader.ReadBit();
		if (guideReceived && !guided) ApplyGuide(projectile);
	}
}
