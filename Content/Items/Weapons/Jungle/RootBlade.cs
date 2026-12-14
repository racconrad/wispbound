using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Jungle;
using Wispbound.Content.Projectiles.Jungle;

namespace Wispbound.Content.Items.Weapons.Jungle;

public class RootBlade : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Item.width = Item.height = 46;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 27;
		Item.knockBack = 4.5f;
		Item.useTime = Item.useAnimation = 26;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		bool grounded = target.velocity.Y == 0f || Collision.SolidCollision(target.BottomLeft, target.width, 8);
		if (!grounded)
			return;
		if (!target.boss)
			target.GetGlobalNPC<JungleStatusNPC>().RootHoldTicks = 120;
		if (Main.myPlayer != player.whoAmI)
			return;

		int snareDmg = target.boss ? System.Math.Max(6, damageDone / 3) : System.Math.Max(4, damageDone / 5);
		int snareType = ModContent.ProjectileType<RootSnare>();
		foreach (Projectile p in Main.ActiveProjectiles) {
			if (p.owner == player.whoAmI && p.type == snareType && (int)p.ai[0] == target.whoAmI) {
				p.timeLeft = 120;
				p.damage = snareDmg;
				p.netUpdate = true;
				return;
			}
		}
		Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Bottom, Vector2.Zero,
			snareType, snareDmg, 0f, player.whoAmI, target.whoAmI);
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.JungleSpores, 14).AddIngredient(ItemID.RichMahogany, 15).AddTile(TileID.Anvils).Register();
}
