using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Content.Items.Summoning;

namespace Wispbound.Common.Minions;

// What the whistle has told the minions to do. The key repeats the chosen command while the whistle is carried.
public class CommandPlayer : ModPlayer
{
	private const float FocusReach = 400f, Leash = 2500f;

	private static ModKeybind key;
	internal static string Bound => key.GetAssignedKeys() is { Count: > 0 } keys ? keys[0] : "?";

	internal Command Chosen { get; private set; }
	private Vector2? anchor;
	private bool spread;
	private int wait;

	public override void Load() => key = KeybindLoader.RegisterKeybind(Mod, "MinionOrder", "G");

	public override void Unload() => key = null;

	public override void OnEnterWorld() => (anchor, spread) = (null, false);

	public override void UpdateDead() => (anchor, spread) = (null, false);

	public override void PostUpdate() {
		if (wait > 0) wait--;
		if (anchor is Vector2 post && Vector2.Distance(post, Player.Center) > Leash) anchor = null;
	}

	public override void ProcessTriggers(TriggersSet triggersSet) {
		if (key.JustPressed && !Player.dead && Player.HasItem(ModContent.ItemType<SignalWhistle>())) Perform();
	}

	internal void Cycle() {
		Chosen = WhistleRules.Next(Chosen);
		Say(Chosen);
	}

	internal void Perform() {
		if (!WispboundWorldConfig.Now.MinionOrders) return;
		switch (Chosen) {
			case Command.Strike:
				if (wait > 0 || !MinionStrike.Do(Player)) return;
				wait = OrderRules.Wait;
				break;
			case Command.Hold:
				(anchor, spread) = (Main.MouseWorld, false);
				break;
			case Command.Spread:
				(anchor, spread) = (null, true);
				break;
			case Command.Focus:
				NPC target = MinionStrike.Nearest(null, Main.MouseWorld, FocusReach);
				if (target == null) return;
				Player.MinionAttackTargetNPC = target.whoAmI;
				break;
			default:
				(anchor, spread) = (null, false);
				Player.MinionAttackTargetNPC = -1;
				break;
		}
		SoundEngine.PlaySound(SoundID.Item44 with { Pitch = 0.4f }, Player.Center);
		Say(Chosen);
	}

	// Where this minion should think its owner stands, if anywhere but the truth.
	internal Vector2? Post(Projectile minion) {
		if (anchor != null) return anchor;
		if (!spread) return null;
		var (x, y) = WhistleRules.Spread(minion.minionPos);
		return Player.Center + new Vector2(x, y);
	}

	private void Say(Command command) =>
		CombatText.NewText(Player.Hitbox, new Color(190, 230, 255), Language.GetTextValue("Mods.Wispbound.Orders." + command));
}
