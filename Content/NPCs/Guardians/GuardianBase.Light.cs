using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

// She condenses out of a point of light, shows a ring before every cast and dissolves into light.
public abstract partial class GuardianBase
{
	private const int CondenseTicks = 50, TelegraphTicks = 32;
	private int age, recoilLeft;
	private float charge;
	private Vector2 aim = Vector2.UnitX;
	private const int RecoilTicks = 12;

	protected float Appear => MathHelper.SmoothStep(0f, 1f, age / (float)CondenseTicks);

	private void Condense() {
		if (age >= CondenseTicks) return;
		if (age++ == 0) new RingParticle(NPC.Center, Element.Light, 90f, 6f, CondenseTicks).Emit();
		if (age % 2 == 0) {
			Vector2 from = NPC.Center + Main.rand.NextVector2CircularEdge(80f, 80f) * Main.rand.NextFloat(0.6f, 1f);
			new RoundGlowParticle(from, (NPC.Center - from) / 14f, Element.Light, 0.5f, 14, 1f).Emit();
		}
		if (age < CondenseTicks) return;
		new RingParticle(NPC.Center, Element.Mid, 6f, 60f, 20).Emit();
		for (int i = 0; i < 8; i++)
			new RoundGlowParticle(NPC.Center, (i * MathHelper.TwoPi / 8f).ToRotationVector2() * 4f, Element.Light, 0.9f, 16).Emit();
	}

	// A ring closes in on her and light is drawn into her just before the attack leaves.
	private void Foretell(int left) {
		if (recoilLeft > 0) recoilLeft--;
		charge = left <= TelegraphTicks && left >= 1 ? 1f - left / (float)TelegraphTicks : 0f;
		if (Main.dedServ || charge <= 0f) return;
		if (left == TelegraphTicks) GuardianFx.Windup(NPC.Center, Element, TelegraphTicks);
		GuardianFx.Gather(NPC.Center, Element, charge, 80f);
	}

	public override void HitEffect(NPC.HitInfo hit) {
		if (Main.dedServ || NPC.life > 0) return;
		new RingParticle(NPC.Center, Element.Light, 10f, 190f, 34).Emit();
		new RingParticle(NPC.Center, Element.Mid, 4f, 120f, 44).Emit();
		for (int i = 0; i < 24; i++)
			new RoundGlowParticle(NPC.Center, (i * MathHelper.TwoPi / 24f).ToRotationVector2() * Main.rand.NextFloat(4f, 9f), Element.Mid, 1.1f, 26).Emit();
		for (int i = 0; i < 30; i++)
			new RoundGlowParticle(NPC.Center + Main.rand.NextVector2Circular(34f, 34f),
				new Vector2(Main.rand.NextFloat(-1f, 1f), -Main.rand.NextFloat(0.6f, 2f)), i % 3 == 0 ? Element.Light : Element.Mid,
				0.6f, 70, 0.97f, -0.01f).Emit();
	}
}
