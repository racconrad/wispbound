using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Wizard;

// Boasting, crying and swallowing unlabelled pills, as one does in that basement.
public class WizardPlayer : ModPlayer
{
	// Nothing here can kill: a pill at worst gets in the way for a few seconds.
	private static readonly (string Name, int Buff, int Ticks)[] Pills = {
		("SpeedUp", BuffID.Swiftness, 900), ("SpeedDown", BuffID.Slow, 480), ("BadTrip", BuffID.Confused, 300),
		("Feather", BuffID.Featherfall, 900), ("Excited", BuffID.Shine, 900), ("Puberty", BuffID.Stinky, 600),
	};

	private int boast = 60 * 15, pill = 60 * 60;

	internal static string Line(string key) => Main.rand.Next(Language.GetTextValue("Mods.Wispbound.Wizard." + key).Split('|'));

	public override void PostUpdate() {
		if (Player.whoAmI != Main.myPlayer || !WizardWorld.On || Player.dead) return;
		if (--boast <= 0) {
			boast = Main.rand.Next(60 * 30, 60 * 75);
			CombatText.NewText(Player.Hitbox, new Color(150, 120, 255), Line("Boast"));
		}
		if (--pill > 0) return;
		pill = Main.rand.Next(60 * 90, 60 * 180);
		(string name, int buff, int ticks) = Main.rand.Next(Pills);
		Player.AddBuff(buff, ticks);
		SoundEngine.PlaySound(SoundID.Item3, Player.Center);
		CombatText.NewText(Player.Hitbox, Color.Yellow, Language.GetTextValue("Mods.Wispbound.Wizard.Pill." + name));
	}

	public override void OnHurt(Player.HurtInfo info) {
		if (!WizardWorld.On || Main.dedServ) return;
		for (int i = 0; i < 14; i++)
			Dust.NewDustPerfect(Player.Top + new Vector2(Player.direction * 4f, 12f), DustID.Water,
				new Vector2(Player.direction * Main.rand.NextFloat(0.5f, 3f), -Main.rand.NextFloat(0f, 3f)), 0, default, 1.3f);
		if (Main.rand.NextBool(4)) CombatText.NewText(Player.Hitbox, Color.LightBlue, Line("Cry"));
	}
}
