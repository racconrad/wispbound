using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Weapons.Oddities;

// It types, one letter a shot, what the game says: an NPC's line, or the name of an item, a creature or a buff.
// The letters wait over the typist's head until the phrase is done, then all fly and seek; the vowel at the start
// or end of the phrase sets how they fly. The last letter is big and does what its kind of phrase does.
public class Typewriter : OddityStaff
{
	// The effect of a phrase, by what it is: an item bangs, a creature burns, a buff heals, an NPC's chatter puts to sleep, a typo errors.
	internal static readonly string[] Words = ["BANG", "FIRE", "ZZZ", "UNDO", "ERROR"];
	private const int MostLength = 44;
	private string phrase = "";
	private int pos, effect;

	public override void SetDefaults() {
		Cast(40, 3, 9, 10, SoundID.MenuTick);
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<LetterShot>();
		Item.shootSpeed = 13f;
	}

	private void Next() {
		(phrase, effect, pos) = ("ERROR", 4, 0);
		if (Main.rand.NextBool(8)) return;
		for (int tries = 0; tries < 40; tries++) {
			int kind = Main.rand.Next(4);
			string text = kind switch {
				0 => Lang.GetItemNameValue(Main.rand.Next(1, ItemID.Count)),
				1 => Lang.GetNPCNameValue(Main.rand.Next(1, NPCID.Count)),
				2 => Lang.GetBuffName(Main.rand.Next(1, BuffID.Count)),
				_ => Chatter(),
			};
			text = text.Trim();
			if (text.Length < 3 || text.Length > MostLength || text.Contains('{') || text.Contains('\n')) continue;
			(phrase, effect) = (text.ToUpper(), kind switch { 0 => 0, 1 => 1, 2 => 3, _ => 2 });
			return;
		}
	}

	// The first sentence of one of the old townsfolk lines, or nothing when the number is not a line.
	private static string Chatter() {
		string key = "LegacyDialog." + Main.rand.Next(1, 500);
		if (!Language.Exists(key)) return "";
		string text = Language.GetTextValue(key);
		int end = text.IndexOfAny(['.', '!', '?']);
		return end < 0 ? text : text[..(end + 1)];
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (pos >= phrase.Length) Next();
		while (phrase[pos] == ' ' && pos < phrase.Length - 1) pos++;
		bool last = pos == phrase.Length - 1;
		// Seeking letters miss less, so each hits softer than the old straight shots.
		int hit = last ? damage * 3 : (int)(damage * 0.6f);
		float word = last ? effect + 1 + LetterShot.PatternOf(phrase) * 10 : 0;
		Projectile.NewProjectile(source, position, Vector2.Zero, type, hit, knockback, player.whoAmI, phrase[pos], word, pos + 64 * phrase.Length);
		if (last) SoundEngine.PlaySound(SoundID.Item35, position);
		pos++;
		return false;
	}

	public override void AddRecipes() => Forge(ItemID.SoulofMight, ItemID.Cog, 15).Register();
}
