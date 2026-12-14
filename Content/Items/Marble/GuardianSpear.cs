using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Marble.Innocent;

namespace Wispbound.Content.Items.Marble;

// The Guardian's spear: thrown straight and far, it pierces everything on its way and flies back to the hand like hers.
// Each of its first three hits calls a phantom spear down onto the foe it struck (AthenaSpear).
public class GuardianSpear : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 54;
		Item.damage = 68;
		Item.DamageType = DamageClass.Melee;
		Item.knockBack = 5f;
		Item.useTime = Item.useAnimation = 18;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.noMelee = true;
		Item.noUseGraphic = true;
		Item.shoot = ModContent.ProjectileType<GuardianSpearThrown>();
		Item.shootSpeed = 24f;
		Item.UseSound = SoundID.Item1;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 5);
	}

	public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 2;
}

public class GuardianSpearThrown : ModProjectile
{
	private const int Out = 30, Calls = 3;
	public override string Texture => "Wispbound/Content/Items/Marble/GuardianSpear";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 24;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 12;
		Projectile.timeLeft = 300;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Projectile.owner != Main.myPlayer || Projectile.localAI[1] >= Calls) return;
		Projectile.localAI[1]++;
		int spear = Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center - new Vector2(Main.rand.NextFloat(-30f, 30f), 380f), Vector2.Zero,
			ModContent.ProjectileType<AthenaSpear>(), Projectile.damage / 2, 2f, Projectile.owner, target.Center.Y);
		Main.projectile[spear].DamageType = DamageClass.Melee;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (++Projectile.ai[0] > Out) {
			Vector2 back = owner.Center - Projectile.Center;
			if (back.LengthSquared() < 40f * 40f) { Projectile.Kill(); return; }
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, back.SafeNormalize(Vector2.Zero) * 26f, 0.2f);
		}
		// The art points to the top right; keep the point leading on the way out and the way back.
		Vector2 lead = Projectile.ai[0] > Out ? -Projectile.velocity : Projectile.velocity;
		Projectile.rotation = lead.ToRotation() + MathHelper.PiOver4;
		if (!Main.dedServ && Projectile.ai[0] % 3 == 0) new WispOrbParticle(Projectile.Center, Vector2.Zero, LastInnocent.GoldLight, 2.5f, 12).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
		Vector2 at = Projectile.Center - Main.screenPosition;
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		Main.spriteBatch.Draw(tex, at, null, Color.White, Projectile.rotation, tex.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
		return false;
	}
}
