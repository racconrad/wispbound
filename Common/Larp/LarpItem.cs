using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Larp;

// Using a weapon of another class goes wrong in that class's own way.
public class LarpItem : GlobalItem
{
	// Only once a class is chosen: before that the character is merely useless, not a danger to themselves.
	private static bool Clumsy(Item item, Player player) {
		if (!LarpWorld.On || player.whoAmI != Main.myPlayer) return false;
		LarpPlayer larper = player.GetModPlayer<LarpPlayer>();
		return larper.Class != LarpClass.None && larper.Foreign(item);
	}

	private static bool Whip(Item item) => item.shoot > ProjectileID.None && ProjectileID.Sets.IsAWhip[item.shoot];

	// Swords and whips can come back around.
	public override void UseAnimation(Item item, Player player) {
		if (Clumsy(item, player) && (item.CountsAsClass(DamageClass.Melee) || Whip(item)) && Main.rand.NextBool(6))
			player.GetModPlayer<LarpPlayer>().HurtSelf();
	}

	public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (!Clumsy(item, player) || Whip(item) || item.CountsAsClass(DamageClass.Melee)) return true;
		LarpPlayer larper = player.GetModPlayer<LarpPlayer>();
		if (item.CountsAsClass(DamageClass.Summon)) return !Refuses(larper, "Refuses", 4);
		if (item.CountsAsClass(DamageClass.Magic)) {
			if (!Refuses(larper, "Fizzle", 5)) return true;
			LarpCues.Smoke(position);
			return false;
		}
		if (item.CountsAsClass(DamageClass.Ranged)) {
			if (Main.rand.NextBool(6)) {
				larper.Say(LarpPlayer.Line("Jam"), Color.Orange);
				SoundEngine.PlaySound(SoundID.Item14, player.Center);
				Puff(position, DustID.Torch);
				LarpCues.Smoke(position);
				larper.HurtSelf();
				return false;
			}
			if (Main.rand.NextBool(4)) {
				larper.Say(LarpPlayer.Line("Backwards"), Color.Orange);
				LarpCues.Question(player.Top);
				Projectile.NewProjectile(source, player.MountedCenter, -velocity, type, damage, knockback, player.whoAmI);
				return false;
			}
		}
		return true;
	}

	private static bool Refuses(LarpPlayer larper, string key, int odds) {
		if (!Main.rand.NextBool(odds)) return false;
		larper.Say(LarpPlayer.Line(key), Color.LightGray);
		return true;
	}

	private static void Puff(Vector2 at, int dust) {
		for (int i = 0; i < 24; i++)
			Dust.NewDustPerfect(at, dust, Main.rand.NextVector2Circular(5f, 5f), 80, default, 2f).noGravity = true;
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (LarpWorld.On && !Main.gameMenu && Main.LocalPlayer.GetModPlayer<LarpPlayer>().Foreign(item))
			tooltips.Add(new TooltipLine(Mod, "Larp", LarpPlayer.Text("Clueless")) { OverrideColor = Color.Gray });
	}
}
