using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Lost;

namespace Wispbound.Content.Items.Lost;

// The restored sword is the vanilla one, so its light is added from outside.
public class EnchantedSwordLight : GlobalItem
{
	private int swings;

	public override bool InstancePerEntity => true;
	public override bool AppliesToEntity(Item item, bool lateInstantiation) => item.type == ItemID.EnchantedSword;

	public override void MeleeEffects(Item item, Player player, Rectangle hitbox) {
		Lighting.AddLight(hitbox.Center.ToVector2(), Light.Blue.ToVector3() * 0.7f);
		if (Main.rand.NextBool(2))
			new SparkParticle(Main.rand.NextVector2FromRectangle(hitbox), Vector2.Zero, Light.Blue, 1f, 20, 0.95f).Emit();
	}

	public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
		MoonPixels.Burst(target.Center, Light.Blue, 36f);

	// Every third swing a short wave of light leaves beside its beam.
	public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (++swings % 3 == 0)
			Light.Spawn<LightCrescentProj>(source, position, velocity.SafeNormalize(Vector2.UnitX) * 10f, damage, knockback,
				player.whoAmI, DamageClass.Melee);
		return true;
	}
}
