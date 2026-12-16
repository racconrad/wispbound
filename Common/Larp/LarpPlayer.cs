using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Larp;

// The one class a character knows in each larping world. Choosing is final there and never leaves it.
public partial class LarpPlayer : ModPlayer
{
	private const int Reach = 120, Confirm = 300;

	private readonly Dictionary<string, int> chosen = new();
	private LarpClass pending;
	private int pendingTicks, hush;
	private bool heldRight;

	private static string World => Main.ActiveWorldFileData.UniqueId.ToString();

	internal LarpClass Class => chosen.TryGetValue(World, out int pick) ? (LarpClass)pick : LarpClass.None;

	internal static (int Type, int Stack)[] Kit(LarpClass pick) => pick switch {
		LarpClass.Warrior => new[] { ((int)ItemID.IronBroadsword, 1), (ItemID.IronHelmet, 1), (ItemID.LesserHealingPotion, 10) },
		LarpClass.Ranger => new[] { ((int)ItemID.WoodenBow, 1), (ItemID.WoodenArrow, 300), (ItemID.ArcheryPotion, 2) },
		LarpClass.Mage => new[] { ((int)ItemID.WandofSparking, 1), (ItemID.ManaCrystal, 2), (ItemID.LesserManaPotion, 20) },
		_ => new[] { ((int)ItemID.BabyBirdStaff, 1), (ItemID.BlandWhip, 1), (ItemID.SummoningPotion, 2) },
	};

	internal static string Text(string key, params object[] args) => Language.GetTextValue("Mods.Wispbound.Larp." + key, args);

	// Lines of one kind are kept in a single entry, separated by bars.
	internal static string Line(string key) => Main.rand.Next(Text(key).Split('|'));

	internal void Say(string text, Color? color = null) =>
		CombatText.NewText(Player.Hitbox, color ?? LarpWorld.Tint(Class), text);

	public override void SaveData(TagCompound tag) {
		if (chosen.Count > 0)
			tag["larp"] = chosen.Select(entry => new TagCompound { ["w"] = entry.Key, ["c"] = entry.Value }).ToList();
	}

	public override void LoadData(TagCompound tag) {
		chosen.Clear();
		foreach (TagCompound entry in tag.GetList<TagCompound>("larp")) chosen[entry.GetString("w")] = entry.GetInt("c");
	}

	private void Choose() {
		if (pendingTicks > 0) pendingTicks--;
		// Tracked here: by now the game has already spent its own "just pressed" flag.
		bool press = Player.controlUseTile && !heldRight;
		heldRight = Player.controlUseTile;
		if (Class != LarpClass.None || !press || Player.mouseInterface || Player.dead) return;
		for (LarpClass pick = LarpClass.Warrior; pick <= LarpClass.Summoner; pick++) {
			var area = LarpWorld.Pillar(pick);
			if (!area.Contains(Main.MouseWorld.ToPoint()) || Vector2.Distance(Player.Center, area.Center.ToVector2()) > Reach) continue;
			if (pending != pick || pendingTicks == 0) {
				(pending, pendingTicks) = (pick, Confirm);
				Say(Text("Confirm", Text("Name." + pick)), LarpWorld.Tint(pick));
				return;
			}
			Take(pick);
		}
	}

	private void Take(LarpClass pick) {
		chosen[World] = (int)pick;
		foreach ((int type, int stack) in Kit(pick)) Player.QuickSpawnItem(Player.GetSource_GiftOrReward(), type, stack);
		SoundEngine.PlaySound(SoundID.Item4, Player.Center);
		Confetti(Player.Top);
		Main.NewText(Text("Chosen", Text("Name." + pick)), LarpWorld.Tint(pick));
	}
}
