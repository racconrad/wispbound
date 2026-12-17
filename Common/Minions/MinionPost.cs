using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Minions;

// A minion keeps to its owner, so to hold a spot it is shown the owner there while it thinks.
// shortcut: only the owner's client knows the spot; sync it if others see the minions jitter.
public class MinionPost : ModSystem
{
	public override void Load() => On_Projectile.AI += Think;

	private static void Think(On_Projectile.orig_AI orig, Projectile self) {
		if (!self.minion || self.owner != Main.myPlayer || Main.gameMenu
			|| Main.player[self.owner].GetModPlayer<CommandPlayer>().Post(self) is not Vector2 post) {
			orig(self);
			return;
		}
		Player owner = Main.player[self.owner];
		Vector2 truth = owner.position;
		owner.position = post - owner.Size / 2f;
		try { orig(self); }
		finally { owner.position = truth; }
	}
}
