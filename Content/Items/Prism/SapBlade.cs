using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Prism;

// Every hit leaves a bud; the third bursts, and the burst also finds the nearest other enemy.
public class SapBlade : PlaceholderItem
{
	protected override int Look => ItemID.BladeofGrass;

	public override void SetDefaults() {
		Item.width = Item.height = 40;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 82;
		Item.knockBack = 5f;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.rare = ItemRarityID.Lime;
		Item.value = Item.sellPrice(gold: 10);
	}

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		PrismNPC buds = target.GetGlobalNPC<PrismNPC>();
		if (++buds.Buds < 3 || player.whoAmI != Main.myPlayer) return;
		buds.Buds = 0;
		Burst(player, target.Center, damageDone);
		NPC other = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.whoAmI != target.whoAmI && npc.CanBeChasedBy() && npc.Distance(target.Center) < 400f && (other == null || npc.Distance(target.Center) < other.Distance(target.Center))) other = npc;
		if (other != null) Burst(player, other.Center, damageDone);
	}

	private void Burst(Player player, Microsoft.Xna.Framework.Vector2 at, int damage) {
		Projectile.NewProjectile(player.GetSource_ItemUse(Item), at, Microsoft.Xna.Framework.Vector2.Zero, ModContent.ProjectileType<AreaBlast>(), damage, 2f, player.whoAmI);
		Common.Vfx.VfxArt.DustBurst(at, new Microsoft.Xna.Framework.Color(120, 255, 90), 16, 40f, 5f, 1.2f);
	}
}
