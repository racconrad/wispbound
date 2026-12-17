using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Arsenal;

// What a shot remembers: pellets hit harder up close, a fully drawn arrow goes through one more, a marked shot always crits,
// a hit starts the caster's rhythm, and an empowered bolt shines.
public class ArsenalShot : GlobalProjectile
{
	private bool pellet, crit, rhythm, glow;

	public override bool InstancePerEntity => true;

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (source is not EntitySource_ItemUse use) return;
		ArsenalPlayer arms = use.Player.GetModPlayer<ArsenalPlayer>();
		ArmKind kind = ArsenalRules.Live(use.Item);
		pellet = kind == ArmKind.Shotgun;
		crit = arms.Crit;
		glow = arms.Overflowed;
		// A free cast does not start the next one's rhythm, or a long fight would never cost mana.
		rhythm = kind == ArmKind.Caster && !arms.Free;
		if (!arms.FullDraw || projectile.penetrate < 1) return;
		projectile.penetrate++;
		projectile.usesLocalNPCImmunity = true;
		projectile.localNPCHitCooldown = 12;
	}

	public override void PostAI(Projectile projectile) {
		if (glow && !Main.dedServ && Main.GameUpdateCount % 3 == 0)
			new GlowParticle(projectile.Center, Vector2.Zero, new Color(190, 220, 255), 0.7f, 12).Emit();
	}

	public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
		if (crit) modifiers.SetCrit();
		if (!pellet || Main.player[projectile.owner].Distance(target.Center) > ArsenalRules.PointBlankReach) return;
		modifiers.SourceDamage *= 1f + ArsenalRules.PointBlank;
		new SparkParticle(projectile.Center, projectile.velocity.RotatedByRandom(0.8f) * 0.4f, new Color(255, 200, 120), 1f, 16, 0.9f).Emit();
	}

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (rhythm && projectile.owner == Main.myPlayer) Main.LocalPlayer.GetModPlayer<ArsenalPlayer>().Rhythm = ArsenalRules.RhythmWindow;
	}
}
