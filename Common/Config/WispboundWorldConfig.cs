using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Wispbound.Common.Config;

// The host's choice: these change how the world plays for everyone.
public class WispboundWorldConfig : ModConfig
{
	public override ConfigScope Mode => ConfigScope.ServerSide;

	// Cached by the loader; safe to read from any hook.
	internal static WispboundWorldConfig Now => ModContent.GetInstance<WispboundWorldConfig>();

	[Header("Weapons")]
	[DefaultValue(true)]
	public bool Swords;

	[DefaultValue(true)]
	public bool Spears;

	[DefaultValue(true)]
	public bool Maces;

	[DefaultValue(true)]
	public bool Ranged;

	[DefaultValue(true)]
	public bool Magic;

	[DefaultValue(true)]
	public bool Whips;

	[DefaultValue(true)]
	public bool Resonance;

	// New tricks for the weapons hardly anyone uses.
	[DefaultValue(true)]
	public bool WeaponReworks;

	[Header("Bosses")]
	[DefaultValue(true)]
	public bool BossAttacks;

	[DefaultValue(true)]
	public bool BossToughness;

	[DefaultValue(true)]
	public bool WallDeath;

	[DefaultValue(true)]
	public bool PlanteraDeath;

	// No harm to players while a boss is still making its entrance.
	[DefaultValue(true)]
	public bool BossGrace;

	[Header("World")]
	// Expert and Master worlds only.
	[DefaultValue(true)]
	public bool HostileWorld;

	[DefaultValue(true)]
	public bool PillarSiege;

	[DefaultValue(true)]
	public bool LunarSkip;

	[DefaultValue(true)]
	public bool UnderworldBridges;

	[DefaultValue(true)]
	public bool BiomeEvents;

	[DefaultValue(true)]
	public bool LunarNights;

	[DefaultValue(true)]
	public bool TownBehaviour;

	// Hardmode only.
	[DefaultValue(true)]
	public bool TownStrength;

	[DefaultValue(true)]
	public bool RareSlimes;

	[ReloadRequired]
	[DefaultValue(true)]
	public bool BloodWeapons;

	[ReloadRequired]
	[DefaultValue(true)]
	public bool RecipeGates;

	[ReloadRequired]
	[DefaultValue(true)]
	public bool AccessoryRecipes;

	[Header("Extras")]
	[ReloadRequired]
	[DefaultValue(true)]
	public bool ArcSwords;

	[DefaultValue(true)]
	public bool YoyoGuard;

	[DefaultValue(true)]
	public bool ForgottenAccessories;

	[DefaultValue(true)]
	public bool LeftoverRecipes;

	[DefaultValue(true)]
	public bool MinionOrders;

	[DefaultValue(true)]
	public bool FishingMinibosses;

	[DefaultValue(true)]
	public bool WishingWell;

	[DefaultValue(true)]
	public bool MoonSecret;

	// Only worlds made from now on: the old well and the room behind the falls.
	[DefaultValue(true)]
	public bool WorldSecrets;
}
