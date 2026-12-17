using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Prism;

// Every hit leaves a bud; the third bursts, and the burst also finds the nearest other enemy.
public class SapBlade : PlaceholderItem
{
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
		if (player.whoAmI == Main.myPlayer) Common.Vfx.PixelFx.Rise(target.Center, new Microsoft.Xna.Framework.Color(255, 150, 190), 3, 10f);
		if (player.whoAmI != Main.myPlayer) return;
		if (++buds.Buds < 3) {
			buds.Sync(target);
			return;
		}
		buds.Buds = 0;
		buds.Sync(target);
		Burst(player, target.Center, damageDone);
		NPC other = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.whoAmI != target.whoAmI && npc.CanBeChasedBy() && npc.Distance(target.Center) < 400f && (other == null || npc.Distance(target.Center) < other.Distance(target.Center))) other = npc;
		if (other != null) Burst(player, other.Center, damageDone);
	}

	private void Burst(Player player, Microsoft.Xna.Framework.Vector2 at, int damage) {
		Projectile.NewProjectile(player.GetSource_ItemUse(Item), at, Microsoft.Xna.Framework.Vector2.Zero, ModContent.ProjectileType<AreaBlast>(), damage, 2f, player.whoAmI);
		Common.Vfx.VfxArt.DustBurst(at, new Microsoft.Xna.Framework.Color(255, 150, 190), 14, 40f, 5f, 1.2f);
		Common.Vfx.VfxArt.DustBurst(at, new Microsoft.Xna.Framework.Color(120, 255, 90), 8, 40f, 4f, 1f);
		Common.Vfx.PixelFx.Ring(at, new Microsoft.Xna.Framework.Color(255, 190, 215), 30f, 12, 1.5f);
	}
}
