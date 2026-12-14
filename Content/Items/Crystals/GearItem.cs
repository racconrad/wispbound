using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Crystals
{
	// One class, 42 instances (14 gears x 3 ranks). A higher rank replaces the lower one; all ranks share one sprite.
	[Autoload(false)]
	public class GearItem : ModItem
	{
		public readonly GearId Id;
		public readonly int Rank;

		public GearItem(GearId id, int rank) {
			Id = id;
			Rank = rank;
		}

		public GearRole Role => GearInfo.RoleOf(Id);
		public override string Name => Id.ToString() + Rank;
		public override string Texture => "Wispbound/Content/Items/Crystals/" + Id;
		protected override bool CloneNewInstances => true;

		public override void SetDefaults() {
			Item.DefaultToAccessory(20, 20);
			Item.rare = GearRecipes.Rarity(Rank);
			Item.value = Item.sellPrice(silver: 40 * Rank * Rank);
		}

		public override bool CanEquipAccessory(Player player, int slot, bool modded) => modded && slot == CrystalSlots.TypeFor(Role);

		public override void UpdateAccessory(Player player, bool hideVisual) {
			ResonancePlayer rp = player.GetModPlayer<ResonancePlayer>();
			rp.gearRank[(int)Id] = System.Math.Max(rp.gearRank[(int)Id], Rank);
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			tooltips.Insert(1, new TooltipLine(Mod, "ResonanceGear", Language.GetTextValue("Mods.Wispbound.Crystals.Tag",
				Language.GetTextValue("Mods.Wispbound.Crystals.Role." + Role), GearInfo.Roman(Rank), Rank, GearInfo.Ranks)) {
				OverrideColor = GearInfo.ColorOf(Id)
			});
			// Synergy status only while the item sits in a gear slot (the panel hovers it with the accessory context).
			if (Item.tooltipContext != ItemSlot.Context.EquipAccessory) return;
			ResonancePlayer rp = Main.LocalPlayer.GetModPlayer<ResonancePlayer>();
			if (Role != GearRole.Lens) tooltips.Add(Synergy("Attunement", GearSynergy.Attuned(rp)));
			tooltips.Add(Synergy("Harmony", GearSynergy.Harmonic(rp)));
		}

		private TooltipLine Synergy(string key, bool active) =>
			new(Mod, "Resonance" + key, Language.GetTextValue("Mods.Wispbound.Crystals.Synergy." + key)) { OverrideColor = active ? Color.Gold : Color.Gray };

		public override void AddRecipes() => GearRecipes.Register(this);
	}

	public class GearLoader : ILoadable
	{
		public void Load(Mod mod) {
			for (int i = 0; i < GearInfo.Count; i++)
				for (int rank = 1; rank <= GearInfo.Ranks; rank++)
					mod.AddContent(new GearItem((GearId)i, rank));
		}

		public void Unload() { }
	}
}
