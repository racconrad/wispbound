using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Accessories;

// The light arms your soul: its colour turns at random and each colour carries its own harm.
public class ThresholdHalo : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.accessory = true;
		Item.expert = true;
		Item.rare = ItemRarityID.Expert;
		Item.value = Item.sellPrice(gold: 3);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		ThresholdHaloPlayer halo = player.GetModPlayer<ThresholdHaloPlayer>();
		halo.Worn = true;
		halo.Hidden = hideVisual;
	}
}

public class ThresholdHaloPlayer : ModPlayer
{
	private const int Chance = 5, Duration = 240;

	public bool Worn, Hidden;

	public override void ResetEffects() => Worn = Hidden = false;

	public override void PostUpdate() {
		int ring = ModContent.ProjectileType<ThresholdHaloRing>();
		if (Worn && !Player.dead && Player.whoAmI == Main.myPlayer && Player.ownedProjectileCounts[ring] == 0)
			Projectile.NewProjectile(Player.GetSource_Misc("ThresholdHalo"), Player.Center, default, ring, 0, 0f, Player.whoAmI);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (!Worn || !Main.rand.NextBool(Chance)) return;
		foreach (Projectile ring in Main.ActiveProjectiles) {
			if (ring.owner != Player.whoAmI || ring.ModProjectile is not ThresholdHaloRing halo) continue;
			int[] harms = halo.Light.Harms;
			target.AddBuff(harms[Main.rand.Next(harms.Length)], Duration);
			return;
		}
	}
}
