using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// A glyph flat on the floor that fades in during ai0 ticks, then arms for a moment: whoever stands on it is hurt and
// silenced for 2 s. Its hitbox is the glyph, so jumping clear of the floor avoids it.
public class SilenceSeal : BossTrick
{
	private const int Armed = 20;
	protected override int Warn => (int)Projectile.ai[0];
	protected override int Life => 160;

	public override void SetDefaults() {
		base.SetDefaults();
		(Projectile.width, Projectile.height) = (92, 26);
	}

	protected override void Move() {
		if (Age == Warn && !Main.dedServ) SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
		if (Age > Warn + Armed) Projectile.Kill();
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Silenced, 120);

	public override bool PreDraw(ref Color lightColor) {
		Draw(Projectile.Center, 0f, Age < Warn ? 0.2f + 0.5f * Age / Warn : 1f);
		return false;
	}
}
