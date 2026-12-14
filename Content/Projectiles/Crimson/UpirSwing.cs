using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Weapons.Crimson;

namespace Wispbound.Content.Projectiles.Crimson;

// One cut of the twin sabres: ai2 which sabre.
public class UpirSwing : ArcSwing
{
	private static readonly Color Blood = new(240, 80, 96);
	private static readonly Color Crimson = new(176, 32, 56);
	private static readonly Color Bone = new(232, 220, 200);
	private static readonly Color Marrow = new(178, 156, 130);

	private bool IsBone => Projectile.ai[2] > 0f;
	public override Mark Mark => Mark.Haunt;
	protected override float Reach => 56f;
	protected override Color EdgeColor => IsBone ? Bone : Blood;
	protected override Color BodyColor => IsBone ? Marrow : Crimson;
	// The bone sabre comes back up through the path the crimson one cut down.
	protected override int Turn => IsBone ? -Facing : Facing;
	protected override Rectangle? Frame(Texture2D sheet) => sheet.Frame(1, 2, 0, IsBone ? 1 : 0);

	public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

	protected override void Swinging() {
		if ((int)Projectile.localAI[0] % 3 == 0)
			FlakeParticle.Spawn(Flake.Grain, Tip(Reach), Main.rand.NextVector2Circular(1f, 1f), EdgeColor, 24, 0.12f);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		base.ModifyHitNPC(target, ref modifiers);
		if (Main.player[Projectile.owner].GetModPlayer<UpirDebtPlayer>().BloodDebt > 0)
			modifiers.SourceDamage *= 1.15f;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		Main.player[Projectile.owner].GetModPlayer<UpirDebtPlayer>().StealLife(3);
		if (Main.dedServ) return;
		Vector2 at = Vector2.Clamp(Tip(Reach * 0.7f), target.TopLeft, target.BottomRight);
		FlakeParticle.Spray(Flake.Grain, at, IsBone ? Bone : Crimson, 8, 3.5f, 0.2f);
		FlakeParticle.Spray(Flake.Grain, at, Blood, 4, 2.5f, 0.2f);
	}
}
