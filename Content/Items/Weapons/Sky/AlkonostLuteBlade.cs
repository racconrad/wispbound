using Wispbound.Content.Items.Sky;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Sky;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.Items.Weapons.Sky;

public class AlkonostLuteBlade : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = Item.height = 48;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 56;
		Item.knockBack = 5f;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item26;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<LullWave>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 2);
	}

	public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) =>
		SongAffliction.ModifyBossDamage(target, ref modifiers);

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
		SongAffliction.Apply(target, SongAffliction.ModeLull, player.Center, 150);

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient<ChoralPlume>(10)
		.AddIngredient(ItemID.Feather, 12)
		.AddIngredient(ItemID.SunplateBlock, 10)
		.AddTile(TileID.Anvils)
		.Register();
}
