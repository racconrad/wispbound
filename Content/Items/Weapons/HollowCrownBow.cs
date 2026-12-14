using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Abyss;

namespace Wispbound.Content.Items.Weapons;

// Every arrow leaves as a void bolt; the third to hit one enemy drives the Sovereign's sword through it.
public class HollowCrownBow : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Item.DefaultToBow(22, 10f, true);
		Item.width = 22;
		Item.height = 48;
		Item.damage = 32;
		Item.knockBack = 3f;
		Item.UseSound = SoundID.Item5;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 4);
	}

	public override Vector2? HoldoutOffset() => new Vector2(-2f, 0f);

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) => type = ModContent.ProjectileType<CrownBolt>();
}
