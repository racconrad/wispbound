using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Systems;

/// <summary>What blood moon enemies drop is rare to get and was weak to use.</summary>
public class BloodMoonWeapons : GlobalItem
{
	internal static float Gain(int type) => type switch {
		ItemID.BloodRainBow or ItemID.VampireFrogStaff => 1.6f,
		ItemID.DripplerFlail => 1.25f,
		ItemID.Bananarang => 1.2f,
		ItemID.SharpTears or ItemID.SanguineStaff => 1.15f,
		_ => 1f,
	};

	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => Gain(entity.type) > 1f;

	// On the item itself: minions take their damage from here, not from the player's modifiers.
	public override void SetDefaults(Item item) {
		if (WispboundWorldConfig.Now.BloodWeapons) item.damage = (int)System.Math.Round(item.damage * Gain(item.type));
	}
}
