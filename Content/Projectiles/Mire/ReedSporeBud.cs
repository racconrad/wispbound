using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Mire;

public class ReedSporeBud : ModProjectile, IMarkSource
{
	private const int GrowTicks = 180;
	private const int RipeTicks = 30;
	private ref float State => ref Projectile.ai[2];
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 34;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.timeLeft = GrowTicks + 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public bool IsAttachedTo(NPC target) => State < 1f && Projectile.ai[0] == target.whoAmI && Projectile.ai[1] == target.netID;

	public void TryPop(Projectile striker, NPC target) {
		if (State != 0f || Projectile.timeLeft > RipeTicks + 2)
			return;

		const int size = 24;
		Point center = PositionOn(target).ToPoint();
		Rectangle buds = new(center.X - size / 2, center.Y - size / 2, size, size);
		if (striker == null || striker.Colliding(striker.Hitbox, buds))
			Pop(2f);
	}

	private static Vector2 PositionOn(NPC target) => target.Center - new Vector2(0f, target.height * 0.27f);

	private void Pop(float state) {
		State = state;
		Projectile.timeLeft = 3;
		Projectile.netUpdate = true;
	}

	public override bool? CanDamage() => State == 0f ? false : null;
	public override bool? CanHitNPC(NPC target) => target.whoAmI == Projectile.ai[0] && target.netID == Projectile.ai[1] ? null : false;
	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;
	public override bool? CanCutTiles() => false;

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= State == 2f ? 1.35f : 0.24f;

	public override void AI() {
		int index = (int)Projectile.ai[0];
		if (index < 0 || index >= Main.maxNPCs) {
			Projectile.Kill();
			return;
		}
		NPC target = Main.npc[index];
		if (!target.active || target.netID != Projectile.ai[1]) {
			Projectile.Kill();
			return;
		}

		Projectile.Center = PositionOn(target);
		if (State == 0f && Projectile.timeLeft <= 2 && Main.myPlayer == Projectile.owner)
			Pop(1f);
		Projectile.Opacity = State == 0f ? MathHelper.Lerp(0.3f, 1f, 1f - Projectile.timeLeft / (GrowTicks + 2f)) : 1f;
		if (!Main.dedServ && State == 0f && Projectile.timeLeft <= RipeTicks + 2)
			Lighting.AddLight(Projectile.Center, 0.35f, 0.44f, 0.12f);
	}

	public override Color? GetAlpha(Color lightColor) => Projectile.timeLeft <= RipeTicks + 2 ? Color.Lerp(Color.Chartreuse, Color.White, (Projectile.timeLeft % 10) / 9f) : lightColor * Projectile.Opacity;

	public override void OnKill(int timeLeft) {
		if (Main.dedServ || State == 0f)
			return;

		SoundEngine.PlaySound(SoundID.Item17, Projectile.Center);
	}
}
