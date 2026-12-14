using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Crystals
{
	// One class, 20 instances. Biome shards are crafted, boss and event shards drop (see ShardDrops).
	[Autoload(false)]
	public class ShardItem : ModItem
	{
		public readonly ShardId Id;

		public ShardItem(ShardId id) => Id = id;

		public int Tier => ShardInfo.TierOf(Id);
		public Mark Element => ShardInfo.ElementOf(Id);
		public override string Name => ShardInfo.ItemName(Id);
		public override string Texture => "Wispbound/Content/Items/Crystals/Shards/" + Name;
		protected override bool CloneNewInstances => true;

		public override void SetDefaults() {
			Item.DefaultToAccessory(20, 20);
			Item.rare = Tier == 2 ? ItemRarityID.Orange : ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 30 * Tier * Tier);
		}

		public override bool CanEquipAccessory(Player player, int slot, bool modded) => modded && slot == CrystalSlots.TypeFor(GearRole.Shard);

		public override void UpdateAccessory(Player player, bool hideVisual) {
			ResonancePlayer rp = player.GetModPlayer<ResonancePlayer>();
			if (Tier >= rp.shardTier) (rp.shardElement, rp.shardTier, rp.shardItem) = (Element, Tier, Type);
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) =>
			tooltips.Insert(1, new TooltipLine(Mod, "ResonanceShard", Language.GetTextValue("Mods.Wispbound.Crystals.ShardTag",
				Language.GetTextValue("Mods.Wispbound.Crystals.Element." + Element), Language.GetTextValue("Mods.Wispbound.Crystals.Tier." + Tier))) {
				OverrideColor = Resonance.ColorFor(Element)
			});

		public override void AddRecipes() {
			if (Tier != 1) return;
			Recipe r = CreateRecipe().AddIngredient<SpiritEssence>(3).AddTile(TileID.Anvils);
			switch (Id) {
				case ShardId.Forest: r.AddIngredient(ItemID.Wood, 20); break;
				case ShardId.Corruption: r.AddIngredient(ItemID.EbonstoneBlock, 15); break;
				case ShardId.Crimson: r.AddIngredient(ItemID.CrimstoneBlock, 15); break;
				case ShardId.Desert: r.AddIngredient(ItemID.SandBlock, 15); break;
				case ShardId.Snow: r.AddIngredient(ItemID.SnowBlock, 15); break;
				case ShardId.Jungle: r.AddIngredient(ItemID.JungleSpores, 6); break;
				case ShardId.Ocean: r.AddIngredient(ItemID.Coral, 4); break;
				case ShardId.Hallow: r.AddIngredient(ItemID.PixieDust, 8); break;
				case ShardId.Underworld: r.AddIngredient(ItemID.Hellstone, 10); break;
				default: r.AddIngredient(ItemID.GlowingMushroom, 15); break;
			}
			r.Register();
		}
	}

	public class ShardLoader : ILoadable
	{
		public void Load(Mod mod) {
			for (int i = 0; i < ShardInfo.Count; i++)
				mod.AddContent(new ShardItem((ShardId)i));
		}

		public void Unload() { }
	}

	// Bosses always drop their shard; Blood Moon and Solar Eclipse shards fall from ordinary enemies of those events.
	public class ShardDrops : GlobalNPC
	{
		private static readonly Dictionary<int, ShardId> Bosses = new() {
			[NPCID.EyeofCthulhu] = ShardId.Eye, [NPCID.QueenBee] = ShardId.Hive, [NPCID.SkeletronHead] = ShardId.Bone,
			[NPCID.WallofFlesh] = ShardId.Flesh, [NPCID.Plantera] = ShardId.Bloom, [NPCID.Golem] = ShardId.Temple,
			[NPCID.DukeFishron] = ShardId.Tide, [NPCID.MoonLordCore] = ShardId.Lunar,
		};

		public override void OnKill(NPC npc) {
			if (Main.netMode == NetmodeID.MultiplayerClient) return;
			if (Bosses.TryGetValue(npc.type, out ShardId id)) Drop(npc, id);
			else if (!npc.boss && !npc.friendly && !npc.SpawnedFromStatue && npc.value > 0 && Main.rand.NextBool(40)) {
				if (Main.bloodMoon) Drop(npc, ShardId.BloodMoon);
				else if (Main.eclipse) Drop(npc, ShardId.Eclipse);
			}
		}

		private void Drop(NPC npc, ShardId id) =>
			Item.NewItem(npc.GetSource_Loot(), npc.getRect(), Mod.Find<ModItem>(ShardInfo.ItemName(id)).Type);
	}
}
