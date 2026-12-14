using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Materials.Guardians;

namespace Wispbound.Content.Items.Weapons.Guardians.Blessed;

public class BlessedBreezeStaff : BreezeStaff, IBlessed
{
	public BlessedStyle Style => BlessedStyle.Petals;

	public override void SetDefaults() {
		base.SetDefaults();
		Blessing.Empower(Item);
	}

	public override void AddRecipes() => Blessing.Recipe<BreezeStaff>(this).Register();
}

public class BlessedTideStaff : TideStaff, IBlessed
{
	public BlessedStyle Style => BlessedStyle.Ripples;

	public override void SetDefaults() {
		base.SetDefaults();
		Blessing.Empower(Item);
	}

	public override void AddRecipes() => Blessing.Recipe<TideStaff>(this).Register();
}

public class BlessedOasisStaff : OasisStaff, IBlessed
{
	public BlessedStyle Style => BlessedStyle.Sunburst;

	public override void SetDefaults() {
		base.SetDefaults();
		Blessing.Empower(Item);
	}

	public override void AddRecipes() => Blessing.Recipe<OasisStaff>(this).Register();
}

public class BlessedBrambleBow : BrambleBow, IBlessed
{
	public BlessedStyle Style => BlessedStyle.Feathers;

	public override void SetDefaults() {
		base.SetDefaults();
		Blessing.Empower(Item);
	}

	public override void AddRecipes() => Blessing.Recipe<BrambleBow>(this).Register();
}

public class BlessedSurgeBlade : SurgeBlade, IBlessed
{
	public BlessedStyle Style => BlessedStyle.Cross;

	public override void SetDefaults() {
		base.SetDefaults();
		Blessing.Empower(Item);
	}

	public override void AddRecipes() => Blessing.Recipe<SurgeBlade>(this).Register();

	public override void MeleeEffects(Player player, Rectangle hitbox) {
		if (Main.rand.NextBool(3))
			new GlowParticle(Main.rand.NextVector2FromRectangle(hitbox), -Vector2.UnitY * 0.6f, new Color(255, 246, 226), 0.5f, 18).Emit();
	}
}

public class BlessedDevilLash : DevilLash, IBlessed
{
	public BlessedStyle Style => BlessedStyle.Helix;

	public override void SetDefaults() {
		base.SetDefaults();
		Blessing.Empower(Item);
	}

	public override void AddRecipes() => Blessing.Recipe<DevilLash>(this).Register();
}

public class BlessedTrinityStaff : TrinityStaff, IBlessed
{
	public BlessedStyle Style => BlessedStyle.Sigil;

	public override void SetDefaults() {
		base.SetDefaults();
		Blessing.Empower(Item);
	}

	public override void AddRecipes() => Blessing.Recipe<TrinityStaff>(this).AddIngredient<ThresholdCore>().Register();
}
