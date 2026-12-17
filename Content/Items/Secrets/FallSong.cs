using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Secrets;

public class FallSong : ModItem
{
	public override void SetDefaults() {
		Item.damage = 34;
		Item.DamageType = DamageClass.Melee;
		Item.width = Item.height = 64;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.knockBack = 4f;
		Item.autoReuse = true;
		Item.UseSound = SoundID.Item1;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 2);
	}

	// The blade sheds spray as it swings.
	public override void MeleeEffects(Player player, Rectangle hitbox) {
		if (Main.rand.NextBool(2))
			Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Water, player.direction * 2f, 0f, 0, default, 1.3f).noGravity = true;
		if (Main.rand.NextBool(6))
			Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.BubbleBurst_Blue, 0f, -1f, 0, default, 1f).noGravity = true;
	}

	// Water bursts out of whoever is struck.
	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		Splash(target.Center, player.direction);
		for (int i = 0; i < 3; i++) {
			Projectile drop = Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), target.Center,
				new Vector2((i - 1) * 4f, -6f), ProjectileID.WaterBolt, Item.damage / 2, 1f, player.whoAmI);
			drop.DamageType = DamageClass.Melee;
			drop.penetrate = 2;
		}
	}

	private static void Splash(Vector2 at, int side) {
		if (Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Splash with { Volume = 0.6f, Pitch = 0.3f }, at);
		for (int i = 0; i < 16; i++)
			Dust.NewDustPerfect(at, i % 4 == 0 ? DustID.BubbleBurst_Blue : DustID.Water,
				new Vector2(Main.rand.NextFloat(-5f, 5f) + side * 2f, -Main.rand.NextFloat(2f, 8f)), 0, default, 1.4f).noGravity = i % 2 == 0;
	}
}
