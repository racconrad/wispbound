using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Moon;
using Wispbound.Content.Items.Transmuted;
using Wispbound.Content.Items.Weapons;
using Wispbound.Content.Items.Weapons.Guardians;
using Wispbound.Content.Items.Weapons.Guardians.Blessed;
using Wispbound.Content.Items.Weapons.Mire;

namespace Wispbound.Common.Moon;

// Every item the moon can turn into another, what it asks of the world and its price in tributes.
internal sealed class Transmutations : ModSystem
{
	internal readonly record struct Rite(Func<bool> Open, int Result, int Price);

	internal static readonly Dictionary<int, Rite> Table = new();

	public override void PostSetupContent() {
		void Add<T>(int from, Func<bool> open, int price) where T : ModItem => Table[from] = new Rite(open, ModContent.ItemType<T>(), price);
		int Ours<T>() where T : ModItem => ModContent.ItemType<T>();

		// The priestess only walks a hardmode world, so this tier opens with her.
		Func<bool> start = () => Main.hardMode, mech = () => NPC.downedMechBossAny, plantera = () => NPC.downedPlantBoss,
			golem = () => NPC.downedGolemBoss, moon = () => NPC.downedMoonlord;

		Add<StarBoomerang>(ItemID.EnchantedBoomerang, start, 30);
		Add<TideTrident>(ItemID.Trident, start, 30);
		Add<EmberWand>(ItemID.WandofSparking, start, 30);
		Add<LunarFinchStaff>(ItemID.BabyBirdStaff, start, 30);
		Add<GaleAnklet>(ItemID.AnkletoftheWind, start, 30);

		Add<NovaFury>(ItemID.Starfury, mech, 60);
		Add<MoonGlimmer>(ItemID.Magiluminescence, mech, 60);
		Add<TideTome>(ItemID.WaterBolt, mech, 60);
		Add<FrostWarmer>(ItemID.HandWarmer, mech, 60);
		Add<MoonBand>(ItemID.BandofRegeneration, mech, 60);
		Add<FloodHook>(Ours<SluiceHook>(), mech, 60);
		Add<PrismYoyo>(Ours<FacetYoyo>(), mech, 60);
		Add<PrismCaster>(Ours<ShardCaster>(), mech, 60);
		Add<MoonSerpentTome>(Ours<SerpentCoilTome>(), mech, 60);

		Add<EclipseGrimoire>(ItemID.DemonScythe, plantera, 120);
		Add<BlackMoonFlail>(ItemID.BallOHurt, plantera, 120);
		Add<MoonVane>(ItemID.WeatherPain, plantera, 120);
		Add<BloomChakram>(ItemID.ThornChakram, plantera, 120);
		Add<BloodMoonBow>(ItemID.MoltenFury, plantera, 120);
		Add<BloodBoomstick>(ItemID.Boomstick, plantera, 120);

		Add<TideMuramasa>(ItemID.Muramasa, golem, 150);
		Add<MoonTrinityStaff>(Ours<TrinityStaff>(), golem, 150);
		Add<MoonTrinityStaff>(Ours<BlessedTrinityStaff>(), golem, 150);

		Add<MoonGauntletScepter>(Ours<GauntletScepter>(), golem, 150);

		Add<EclipseScythe>(Ours<MoonCrescentBlade>(), plantera, 120);
		Add<HighTideBow>(Ours<MoonBow>(), plantera, 120);
		Add<BrokenMoonTome>(Ours<MoonTome>(), plantera, 120);
		Add<GreatOwlStaff>(Ours<MoonOwlStaff>(), plantera, 120);

		Add<WorldMirror>(ItemID.MagicMirror, moon, 150);
		Add<WorldMirror>(ItemID.IceMirror, moon, 150);
	}

	public override void Unload() => Table.Clear();
}
