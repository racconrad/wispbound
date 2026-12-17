using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.Reworks;

namespace Wispbound.Content.Items.Weapons.Oddities;

// It types, one letter a shot, and it types what the game says: an NPC's line, or the name of an item, a creature or a buff.
// The last letter of each phrase is big and does what its kind of phrase does.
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
		Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.05f), type, last ? damage * 5 : damage, knockback, player.whoAmI, phrase[pos], last ? effect + 1 : 0);
		if (last) SoundEngine.PlaySound(SoundID.Item35, position);
		pos++;
		return false;
	}

	public override void AddRecipes() => Forge(ItemID.SoulofMight, ItemID.Cog, 15).Register();
}

// ai0: the letter; ai1: 0 for an ordinary one, otherwise the word it ends, counted from one.
public class LetterShot : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 70;
		Projectile.ignoreWater = true;
	}

	private static readonly Color[] Tints = [Color.White, new(255, 220, 90), new(255, 140, 60), new(130, 170, 255), new(120, 240, 150), new(255, 80, 80)];
	private Color Tint => Tints[(int)Projectile.ai[1]];

	// The strike of the key: a pop of ink where the letter leaves, bigger for the last one.
	public override void OnSpawn(IEntitySource source) => PixelFx.Pop(Projectile.Center, Tint, Projectile.ai[1] > 0f ? 1.1f : 0.4f, Projectile.ai[1] > 0f ? 10 : 3);

	public override void AI() {
		Projectile.rotation += 0.1f;
		PixelFx.Trail(Projectile, Tint, Projectile.ai[1] > 0f ? 1.6f : 0.8f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		int word = (int)Projectile.ai[1];
		PixelFx.Pop(target.Center, Tint, word > 0 ? 2.4f : 0.8f, word > 0 ? 16 : 4);
		if (word == 0) return;
		Player owner = Main.player[Projectile.owner];
		var source = Projectile.GetSource_FromThis();
		void Blast(EffectTone tone, int damage) => ReworkEffect.Spawn(owner, source, EffectKind.Nova, tone, target.Center, Vector2.Zero, damage, Projectile.DamageType);
		switch (Typewriter.Words[word - 1]) {
			case "BANG":
				Blast(EffectTone.Peel, Projectile.damage);
				break;
			case "FIRE":
				target.AddBuff(BuffID.OnFire3, 300);
				Blast(EffectTone.Blood, Projectile.damage / 2);
				break;
			case "ZZZ":
				target.AddBuff(BuffID.Slow, 300);
				target.AddBuff(BuffID.Confused, 180);
				break;
			case "UNDO":
				owner.Heal(15);
				Blast(EffectTone.Violet, Projectile.damage / 2);
				break;
			default:
				target.AddBuff(BuffID.Confused, 120);
				Blast(EffectTone.Blood, Projectile.damage * 2);
				break;
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		bool last = Projectile.ai[1] > 0f;
		Utils.DrawBorderString(Main.spriteBatch, ((char)(int)Projectile.ai[0]).ToString(), Projectile.Center - Main.screenPosition,
			last ? new Color(255, 200, 90) : Color.White, last ? 2.2f : 1.2f, 0.5f, 0.5f);
		return false;
	}
}
