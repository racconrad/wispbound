using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Items.Materials.Guardians;

// Animated and weightless like the vanilla souls; the glow and motes around them are code.
public abstract class GuardianWill : ModItem
{
	protected abstract GuardianElement Element { get; }

	public override void SetStaticDefaults() {
		Item.ResearchUnlockCount = 25;
		Main.RegisterItemAnimation(Type, new DrawAnimationVertical(5, 4));
		ItemID.Sets.AnimatesAsSoul[Type] = true;
		ItemID.Sets.ItemNoGravity[Type] = true;
		ItemID.Sets.ItemIconPulse[Type] = true;
	}

	public override void SetDefaults() {
		Item.width = 30;
		Item.height = 30;
		Item.maxStack = Item.CommonMaxStack;
		Item.value = Item.sellPrice(silver: 20);
		Item.rare = ItemRarityID.Orange;
	}

	public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 100);

	public override void PostUpdate() {
		Lighting.AddLight(Item.Center, Element.Mid.ToVector3() * 0.7f);
		if (Main.rand.NextBool(10))
			new GlowParticle(Item.Center + Main.rand.NextVector2Circular(12f, 12f), -Vector2.UnitY * 0.5f, Element.Light, 0.35f, 26).Emit();
	}
}

public class ForestWill : GuardianWill
{
	protected override GuardianElement Element => GuardianElement.Forest;
}

public class OceanWill : GuardianWill
{
	protected override GuardianElement Element => GuardianElement.Ocean;
}

// Dropped only by the threshold keeper.
public class BlessedLight : GuardianWill
{
	protected override GuardianElement Element => GuardianElement.Holy;
}

public class ThresholdCore : GuardianWill
{
	protected override GuardianElement Element => GuardianElement.Holy;
}

// Class names keep the old "Will" so items already in saves become cores.
public class DesertWill : GuardianWill
{
	protected override GuardianElement Element => GuardianElement.Desert;
}
