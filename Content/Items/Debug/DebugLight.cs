using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Debug;

// Testing tool: while carried, lights the whole screen.
public class DebugLight : ModItem
{
    private const int Step = 4;

    public override string Texture => "Terraria/Images/Item_" + ItemID.UltrabrightTorch;

    public override void SetDefaults() {
        Item.width = Item.height = 20;
        Item.rare = ItemRarityID.Expert;
    }

    public override void UpdateInventory(Player player) {
        if (Main.dedServ || player.whoAmI != Main.myPlayer) return;
        int left = (int)(Main.screenPosition.X / 16f), top = (int)(Main.screenPosition.Y / 16f);
        for (int x = left - Step; x <= left + Main.screenWidth / 16 + Step; x += Step)
            for (int y = top - Step; y <= top + Main.screenHeight / 16 + Step; y += Step)
                Lighting.AddLight(x, y, 1.4f, 1.4f, 1.4f);
    }

    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.DirtBlock).Register();
}
