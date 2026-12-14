using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	// The Oracle's ink and pages are painted effects instead of vanilla projectiles.
	public partial class BossDart
	{
		private bool IsInk => (int)Projectile.ai[0] == BossStyles.Ink;
		private bool IsPage => (int)Projectile.ai[0] == BossStyles.Paper;
		private bool Painted => IsInk || IsPage;

		private void DrawPainted() {
			int tick = (int)Projectile.localAI[0] / 5;
			if (IsInk) VfxSheet.Oracle.DrawFlight(Main.spriteBatch, tick, Projectile.Center, Projectile.velocity.ToRotation());
			else VfxSheet.Oracle.Draw(Main.spriteBatch, (int)FxRow.Cast * 6 + tick % 6, Projectile.Center, Color.White);
		}
	}
}
