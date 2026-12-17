using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Content.Projectiles.Mire;

public class FogDuplication : GlobalProjectile
{
	private bool duplicated;
	private bool isCopy;
	public override bool InstancePerEntity => true;

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (source is EntitySource_Parent { Entity: Projectile parent } && parent.GetGlobalProjectile<FogDuplication>().isCopy)
			isCopy = true;
	}

	public override void AI(Projectile shot) {
		if (Main.dedServ || shot.owner != Main.myPlayer || duplicated || isCopy || !shot.friendly || shot.hostile || shot.damage <= 0 ||
			shot.minion || shot.sentry || !shot.CountsAsClass(DamageClass.Magic) || shot.velocity.LengthSquared() < 1f)
			return;

		Player player = Main.player[shot.owner];
		int fogType = ModContent.ProjectileType<FogBank>();
		if (player.heldProj == shot.whoAmI || ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[shot.type] ||
			player.ownedProjectileCounts[fogType] == 0 || !CanCopy(shot))
			return;

		foreach (Projectile bank in Main.ActiveProjectiles) {
			if (bank.owner == shot.owner && bank.type == fogType && Crosses(shot, bank)) {
				Duplicate(shot);
				return;
			}
		}
	}

	private static bool CanCopy(Projectile shot) => shot.ModProjectile == null || shot.ModProjectile.ShouldUpdatePosition();

	private static bool Crosses(Projectile shot, Projectile bank) {
		float distance = 0f;
		return shot.Hitbox.Intersects(bank.Hitbox) || Collision.CheckAABBvLineCollision(bank.position, bank.Size,
			shot.Center, shot.Center + shot.velocity, System.Math.Max(shot.width, shot.height), ref distance);
	}

	private void Duplicate(Projectile shot) {
		duplicated = true;
		shot.netUpdate = true;
		Vector2 velocity = shot.velocity.RotatedBy(MathHelper.ToRadians(8f) * (shot.direction < 0 ? -1 : 1));
		int copyDamage = System.Math.Max(1, (int)(shot.damage * 0.5f));
		int index = Projectile.NewProjectile(shot.GetSource_FromThis(), shot.Center, velocity, shot.type, copyDamage,
			shot.knockBack, shot.owner, shot.ai[0], shot.ai[1], shot.ai[2]);
		if (index >= Main.maxProjectiles)
			return;

		for (int i = 0; i < 8; i++)
			Dust.NewDustPerfect(shot.Center, DustID.GreenTorch, Main.rand.NextVector2Circular(3f, 3f), 0, default, 1.2f).noGravity = true;
		Projectile copy = Main.projectile[index];
		copy.GetGlobalProjectile<FogDuplication>().isCopy = true;
		copy.timeLeft = shot.timeLeft;
		copy.penetrate = shot.penetrate;
		copy.DamageType = shot.DamageType;
		copy.netUpdate = true;
	}

	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter) {
		bitWriter.WriteBit(duplicated);
		bitWriter.WriteBit(isCopy);
		if (isCopy)
			binaryWriter.Write(projectile.timeLeft);
	}

	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader) {
		duplicated = bitReader.ReadBit();
		isCopy = bitReader.ReadBit();
		if (isCopy)
			projectile.timeLeft = binaryReader.ReadInt32();
	}
}
