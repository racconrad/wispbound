using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Storm;

public class KamaitachiPlayer : ModPlayer
{
	private const int DashTicks = 12;
	private const int CooldownTicks = 75;
	private const float DashSpeed = 16f;

	private int ticks;
	private int cooldown;
	private int direction;
	private int damage;
	private float knockback;
	private IEntitySource source;

	public bool CanDash => cooldown <= 0 && ticks <= 0;

	public void StartDash(IEntitySource dashSource, int dashDamage, float dashKnockback) {
		source = dashSource;
		damage = dashDamage;
		knockback = dashKnockback;
		direction = Player.direction;
		ticks = DashTicks;
		cooldown = CooldownTicks;
	}

	public override void UpdateDead() {
		ticks = 0;
		cooldown = 0;
	}

	public override void PreUpdate() {
		if (cooldown > 0)
			cooldown--;
	}

	public override void PreUpdateMovement() {
		if (ticks <= 0 || Main.myPlayer != Player.whoAmI)
			return;

		ticks--;
		Player.velocity = new Vector2(direction * DashSpeed, 0f);
		Player.fallStart = (int)(Player.position.Y / 16f);
		if (ticks % 4 == 1)
			SpawnCut();
		if (ticks == 0)
			Player.velocity.X = direction * 6f;

		if (Main.dedServ)
			return;
		for (int i = 0; i < 3; i++)
			VfxArt.SpawnDust(Player.Center + Main.rand.NextVector2Circular(10f, 18f), new Vector2(-direction * 2f, 0f), DustID.TintableDustLighted, BossColors.Storm, 1f);
	}

	private void SpawnCut() =>
		Projectile.NewProjectile(source, Player.Center, Vector2.Zero, ModContent.ProjectileType<KamaitachiCut>(),
			damage, knockback, Player.whoAmI, direction);
}
