using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Bosses;

namespace Wispbound.Content.Items.Moon;

internal static class Mechs
{
	public static bool All => NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
}

public class TornPage : BossSummon
{
	protected override int Boss => ModContent.NPCType<UnfinishedTale>();
	protected override bool Allowed(Player player) => NPC.downedBoss1;

	// One recipe per world evil.
	public override void AddRecipes() {
		foreach (int flesh in new[] { ItemID.RottenChunk, ItemID.Vertebrae })
			CreateRecipe().AddIngredient(ItemID.Gel, 20).AddIngredient(ItemID.Silk, 5).AddIngredient(ItemID.Book)
				.AddIngredient(flesh, 8).AddTile(TileID.DemonAltar).Register();
	}
}

public class CrackedMineLamp : BossSummon
{
	protected override int Boss => ModContent.NPCType<SunkenForeman>();
	protected override bool Allowed(Player player) => NPC.downedBoss3 && (player.ZoneRockLayerHeight || player.ZoneDirtLayerHeight);

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.StoneBlock, 50).AddIngredient(ItemID.Torch, 10)
		.AddRecipeGroup(RecipeGroupID.IronBar, 8).AddTile(TileID.Anvils).Register();
}

public class ClosedEyeAmulet : BossSummon
{
	protected override int Boss => ModContent.NPCType<OneEyedLikho>();
	protected override bool Allowed(Player player) => Main.hardMode && !Main.dayTime;

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Lens, 6).AddIngredient(ItemID.SoulofNight, 8)
		.AddTile(TileID.Anvils).Register();
}

public class NeedleEgg : BossSummon
{
	protected override int Boss => ModContent.NPCType<KoscheiDeathless>();
	protected override bool Allowed(Player player) => Mechs.All && !Main.dayTime;

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Bone, 30).AddIngredient(ItemID.HallowedBar, 6)
		.AddTile(TileID.MythrilAnvil).Register();
}

public class YagaMortar : BossSummon
{
	protected override int Boss => ModContent.NPCType<BabaYaga>();
	protected override bool Allowed(Player player) => Mechs.All && player.ZoneJungle;

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.JungleSpores, 12).AddIngredient(ItemID.ChlorophyteOre, 12)
		.AddTile(TileID.MythrilAnvil).Register();
}

public class GorynychHorn : BossSummon
{
	protected override int Boss => ModContent.NPCType<ZmeyGorynych>();
	protected override bool Allowed(Player player) => NPC.downedPlantBoss;

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.HellstoneBar, 15).AddIngredient(ItemID.Ectoplasm, 5)
		.AddTile(TileID.MythrilAnvil).Register();
}

public class DrownedConch : BossSummon
{
	protected override int Boss => ModContent.NPCType<Vodyanoy>();
	protected override bool Allowed(Player player) => Mechs.All && player.ZoneBeach;

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Coral, 10).AddIngredient(ItemID.SoulofLight, 5)
		.AddIngredient(ItemID.SoulofNight, 5).AddTile(TileID.MythrilAnvil).Register();
}
