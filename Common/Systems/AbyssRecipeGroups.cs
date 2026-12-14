using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems
{
	public class AbyssRecipeGroups : ModSystem
	{
		public override void AddRecipeGroups() {
			RecipeGroup.RegisterGroup("Wispbound:GoldOrPlatinumBar", new RecipeGroup(
				() => Language.GetTextValue("LegacyMisc.37") + " " + Lang.GetItemNameValue(ItemID.GoldBar),
				ItemID.GoldBar, ItemID.PlatinumBar));
			RecipeGroup.RegisterGroup("Wispbound:EvilBar", new RecipeGroup(
				() => Language.GetTextValue("LegacyMisc.37") + " " + Lang.GetItemNameValue(ItemID.DemoniteBar),
				ItemID.DemoniteBar, ItemID.CrimtaneBar));
		}
	}
}
