using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Debug;

/// <summary>Testing only: no recipe and no drop, so it comes from a cheat menu. One hit kills.</summary>
public class OneKill : ModItem
{
	public override string Texture => "Terraria/Images/Item_" + ItemID.DirtBlock;

	public override void SetDefaults() {
		Item.width = Item.height = 16;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 1;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTime = Item.useAnimation = 12;
		Item.autoReuse = true;
		Item.UseSound = SoundID.Item1;
		Item.rare = ItemRarityID.Expert;
	}

	// A wide punch, so flying and multipart bosses can be reached.
	public override void UseItemHitbox(Player player, ref Rectangle hitbox, ref bool noHitbox) => hitbox.Inflate(160, 160);

	public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) => modifiers.SetInstantKill();

	// The pillars' shields go down too, or their deaths could not be tested.
	public override bool? UseItem(Player player) {
		if (Main.netMode != NetmodeID.MultiplayerClient)
			NPC.ShieldStrengthTowerSolar = NPC.ShieldStrengthTowerVortex = NPC.ShieldStrengthTowerNebula = NPC.ShieldStrengthTowerStardust = 0;
		return true;
	}
}
