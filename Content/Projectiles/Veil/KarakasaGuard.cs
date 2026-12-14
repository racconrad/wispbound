using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Veil
{
	public class KarakasaGuard : ModProjectile, IMarkSource
	{
		internal const int OpenTicks = 30;
		private const int CooldownTicks = 30;
		private int Facing => Projectile.ai[1] < 0f ? -1 : 1;
		internal bool IsOpen => Projectile.ai[0] < OpenTicks;
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Projectile.width = 56;
			Projectile.height = 58;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = OpenTicks + CooldownTicks;
		}

		public override bool? CanDamage() => false;
		public override bool? CanCutTiles() => false;
		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!owner.active || owner.dead || Projectile.ai[0] >= OpenTicks + CooldownTicks) {
				Projectile.Kill();
				return;
			}

			Projectile.Center = owner.MountedCenter + new Vector2(26f * Facing, -6f * owner.gravDir);
			Projectile.spriteDirection = Facing;
			if (IsOpen && Main.netMode != NetmodeID.MultiplayerClient) {
				foreach (Projectile hostile in Main.ActiveProjectiles) {
					if (Blocks(owner, hostile))
						VeilProjectileAncestry.Erase(hostile);
				}
			}

			if (++Projectile.ai[0] == OpenTicks && Projectile.owner == Main.myPlayer)
				Projectile.netUpdate = true;
		}

		internal bool Blocks(Player owner, Projectile hostile) {
			if (!hostile.active || !hostile.hostile || hostile.friendly || hostile.damage <= 0)
				return false;

			Vector2 offset = hostile.Center - owner.MountedCenter;
			return offset.X * Facing >= 0f
				&& System.Math.Abs(offset.X - 26f * Facing) <= Projectile.width / 2f + hostile.width / 2f
				&& System.Math.Abs(offset.Y + 6f * owner.gravDir) <= Projectile.height / 2f + hostile.height / 2f;
		}

		public override bool PreDraw(ref Color lightColor) {
			if (!IsOpen)
				return false;

			Player owner = Main.player[Projectile.owner];
			Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
			SpriteEffects flip = Facing < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			if (owner.gravDir < 0f)
				flip |= SpriteEffects.FlipVertically;
			Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null,
				lightColor, 0f, texture.Size() * 0.5f, 1f, flip, 0);
			return false;
		}
	}
}
