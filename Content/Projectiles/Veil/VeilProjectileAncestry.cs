using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Content.Projectiles.Veil
{
	public class VeilProjectileAncestry : GlobalProjectile
	{
		private bool fromOrdinaryEnemy;
		private bool erased;
		public override bool InstancePerEntity => true;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			fromOrdinaryEnemy = VeilBossAncestry.IsOrdinaryEnemySource(source);
		}

		internal static bool IsOrdinaryEnemyShot(Projectile projectile) =>
			projectile.TryGetGlobalProjectile<VeilProjectileAncestry>(out var state)
			&& state.fromOrdinaryEnemy && !state.erased;

		internal static bool CanErase(Projectile projectile) =>
			projectile.active && projectile.hostile && !projectile.friendly && projectile.damage > 0
			&& IsOrdinaryEnemyShot(projectile);

		internal static void Erase(Projectile projectile) {
			if (Main.netMode == NetmodeID.MultiplayerClient || !CanErase(projectile))
				return;

			projectile.GetGlobalProjectile<VeilProjectileAncestry>().erased = true;
			// Tell clients to suppress death effects before the kill packet arrives.
			if (Main.netMode == NetmodeID.Server)
				NetMessage.SendData(MessageID.SyncProjectile, number: projectile.whoAmI);

			projectile.Kill();
			if (Main.netMode == NetmodeID.Server)
				NetMessage.SendData(MessageID.KillProjectile, number: projectile.identity, number2: projectile.owner);
		}

		public override bool PreKill(Projectile projectile, int timeLeft) => !erased;
		public override bool? CanDamage(Projectile projectile) => erased ? false : null;

		public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter) {
			bitWriter.WriteBit(fromOrdinaryEnemy);
			bitWriter.WriteBit(erased);
		}

		public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader) {
			bool ordinary = bitReader.ReadBit();
			bool removed = bitReader.ReadBit();
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				fromOrdinaryEnemy = ordinary;
				erased = removed;
			}
		}
	}
}
