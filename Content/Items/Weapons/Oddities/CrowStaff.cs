using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons.Oddities;

// Throws a crow that lands on the first enemy it meets. While it sits there, every bolt you cast leaves from the crow.
public class CrowStaff : OddityStaff
{
	public override void SetDefaults() {
		Cast(78, 14, 28, 10, SoundID.Item8);
		Item.shoot = ModContent.ProjectileType<CrowPerch>();
		Item.shootSpeed = 12f;
	}

	private static Projectile Crow(Player player) {
		foreach (Projectile p in Main.ActiveProjectiles)
			if (p.owner == player.whoAmI && p.type == ModContent.ProjectileType<CrowPerch>()) return p;
		return null;
	}

	// While the crow flies out or back nothing would leave the staff, so the cast is not spent.
	public override bool CanUseItem(Player player) => Crow(player) is not { } crow || crow.ai[0] == 1f;

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		Projectile crow = Crow(player);
		if (crow == null) Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
		else if (crow.ai[0] == 1f)
			Projectile.NewProjectile(source, crow.Center, (Main.MouseWorld - crow.Center).SafeNormalize(Vector2.UnitX) * 14f, ModContent.ProjectileType<SeekerBolt>(), damage * 3 / 2, knockback, player.whoAmI, 3f, 0.8f);
		return false;
	}

	public override void AddRecipes() => Forge(ItemID.SoulofFlight, ItemID.Feather, 8).Register();
}

// ai0: 0 flying out, 1 perched, 2 flying back; ai1: the enemy it sits on, plus one.
public class CrowPerch : ModProjectile
{
	private const int Sits = 480;
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Raven;

	public override void SetStaticDefaults() => Main.projFrames[Type] = System.Math.Max(1, Main.projFrames[ProjectileID.Raven]);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 22;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 5;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		Projectile.timeLeft = 5;
		if (owner.dead) {
			Projectile.Kill();
			return;
		}
		if (++Projectile.frameCounter >= 5) (Projectile.frameCounter, Projectile.frame) = (0, (Projectile.frame + 1) % Main.projFrames[Type]);
		Projectile.localAI[0]++;
		switch ((int)Projectile.ai[0]) {
			case 0:
				Fly(Projectile.velocity);
				PixelFx.Trail(Projectile, new Color(110, 90, 150));
				foreach (NPC npc in Main.ActiveNPCs)
					if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < 30f + npc.width / 2f) {
						(Projectile.ai[0], Projectile.ai[1], Projectile.localAI[0]) = (1f, npc.whoAmI + 1, 0f);
						PixelFx.Pop(Projectile.Center, new Color(150, 120, 210), 1.2f, 10);
						Projectile.netUpdate = true;
						return;
					}
				if (Projectile.localAI[0] > 70f) Return();
				break;
			case 1:
				NPC host = Main.npc[(int)Projectile.ai[1] - 1];
				if (!host.active || !host.CanBeChasedBy() || Projectile.localAI[0] > Sits) {
					Return();
					return;
				}
				Projectile.Center = host.Top + new Vector2(0f, -10f);
				Projectile.velocity = Vector2.Zero;
				Projectile.spriteDirection = Projectile.direction = host.Center.X > owner.Center.X ? -1 : 1;
				Projectile.rotation = 0f;
				if (Main.rand.NextBool(20)) PixelFx.Rise(Projectile.Center, new Color(150, 120, 210), 1, 8);
				break;
			default:
				Fly((owner.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 14f);
				PixelFx.Trail(Projectile, new Color(110, 90, 150));
				if (Projectile.Distance(owner.Center) < 36f) Projectile.Kill();
				break;
		}
	}

	private void Fly(Vector2 velocity) {
		Projectile.velocity = Vector2.Lerp(Projectile.velocity, velocity, 0.2f);
		Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X >= 0f ? 1 : -1;
		Projectile.rotation = Projectile.velocity.X * 0.03f;
	}

	private void Return() {
		(Projectile.ai[0], Projectile.localAI[0]) = (2f, 0f);
		Projectile.netUpdate = true;
	}
}
