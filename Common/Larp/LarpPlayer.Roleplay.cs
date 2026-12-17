using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Larp;

// Rarely, a character plays their class so hard that it works for a moment.
public partial class LarpPlayer
{
	private const int RoleplayTicks = 120;
	private const float RoleplayBonus = 0.15f;

	private int roleplay;

	public override void PostUpdateEquips() {
		if (roleplay <= 0) return;
		roleplay--;
		Player.GetDamage(DamageClass.Generic) += RoleplayBonus;
		if (roleplay % 6 == 0) LarpCues.Glow(Player.Center);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (!LarpWorld.On || Player.whoAmI != Main.myPlayer || Class == LarpClass.None) return;
		if (target.life <= 0 && hush == 0 && Main.rand.NextBool(8)) {
			hush = 90;
			Say(Line("Kill." + Class));
		}
		if (roleplay == 0 && !Foreign(Player.HeldItem) && Main.rand.NextBool(25)) {
			roleplay = RoleplayTicks;
			Say(Line("Critical"), Microsoft.Xna.Framework.Color.Gold);
			SoundEngine.PlaySound(SoundID.Item29, Player.Center);
		}
	}
}
