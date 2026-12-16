using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Arsenal;

// What a shot remembers: pellets hit harder up close, and a perfectly timed one goes through one more.
public class ArsenalShot : GlobalProjectile
{
	private bool pellet;

	public override bool InstancePerEntity => true;

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (source is not EntitySource_ItemUse use) return;
		pellet = ArsenalRules.Live(use.Item) == ArmKind.Shotgun;
		if (!use.Player.GetModPlayer<ArsenalPlayer>().PerfectShot || projectile.penetrate < 1) return;
		projectile.penetrate++;
		projectile.usesLocalNPCImmunity = true;
		projectile.localNPCHitCooldown = 12;
	}

	public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
		if (!pellet || Main.player[projectile.owner].Distance(target.Center) > ArsenalRules.PointBlankReach) return;
		modifiers.SourceDamage *= 1f + ArsenalRules.PointBlank;
		new SparkParticle(projectile.Center, projectile.velocity.RotatedByRandom(0.8f) * 0.4f, new Color(255, 200, 120), 1f, 16, 0.9f).Emit();
	}
}
