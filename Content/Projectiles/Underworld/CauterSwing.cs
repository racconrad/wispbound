using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Weapons.Underworld;

namespace Wispbound.Content.Projectiles.Underworld;

// One cut of the cauterizing combo: ai2 is the step, the third being the overhead slam.
public class CauterSwing : ArcSwing
{
	private const int Slam = 2;
	private static readonly Color Molten = new(252, 102, 25);
	private static readonly Color Hot = new(255, 215, 70);
	private bool erupted;

	private int Step => (int)Projectile.ai[2];
	private CauterizingBlade Blade => Main.player[Projectile.owner].HeldItem.ModItem as CauterizingBlade;
	public override string Texture => "Wispbound/Content/Items/Weapons/Underworld/CauterizingBlade";
	public override Mark Mark => Mark.Static;
	protected override float Reach => Step == Slam ? 70f : 62f;
	protected override Color EdgeColor => Hot;
	protected override Color BodyColor => Molten;
	protected override int Turn => Step == 1 ? -Facing : Facing;
	protected override (float From, float To) Arc => Step == Slam ? (-2.6f, 1.3f) : (-1.5f, 1.5f);
	protected override Vector2 Grip => new(8f, 44f);
	// The slam hangs at the top and then drops.
	protected override float Ease(float progress) => Step == Slam ? progress * progress : base.Ease(progress);

	protected override void Swinging() {
		Projectile.scale = Step == Slam ? 1.15f : 1f;
		FlakeParticle.Spawn(Flake.Grain, Tip(Main.rand.NextFloat(20f, Reach)), new Vector2(0f, -0.6f),
			Main.rand.NextBool() ? Molten : Hot, 24, -0.02f);
		Lighting.AddLight(Tip(Reach * 0.7f), 0.7f, 0.3f, 0.05f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		Blade?.AddHeat();
		if (!Main.dedServ) {
			Vector2 at = Vector2.Clamp(Tip(Reach * 0.7f), target.TopLeft, target.BottomRight);
			FlakeParticle.Spray(Flake.Grain, at, Molten, 9, 3.5f, 0.15f);
		}
		if (Step != Slam || erupted) return;
		erupted = true;
		if (!Main.dedServ) {
			new RingParticle(target.Center, Molten, 6f, 46f, 18).Emit();
			FlakeParticle.Spray(Flake.Grain, target.Center, Hot, 14, 5f, 0.2f);
		}
		if (Main.myPlayer != Projectile.owner) return;
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(Projectile.GetSource_OnHit(target), target.Center,
				new Vector2(i * 3.2f + Facing, -7.5f - (i == 0 ? 1.5f : 0f)), ModContent.ProjectileType<MeteorShard>(),
				(int)(Projectile.damage * 0.4f), 2f, Projectile.owner, target.whoAmI);
	}

	protected override void DrawBlade(Texture2D sheet, Vector2 at, Color color) {
		base.DrawBlade(sheet, at, color);
		int heat = Blade?.Heat ?? 0;
		// Each landed cut leaves the blade glowing brighter.
		if (heat > 0) base.DrawBlade(sheet, at, new Color(255, 150, 50, 0) * (heat * 0.2f));
	}
}
