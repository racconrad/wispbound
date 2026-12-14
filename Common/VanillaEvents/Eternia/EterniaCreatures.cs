using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.VanillaEvents.Eternia;

// What the crystal's magic does to bodies: stasis and the sweep on its enemies, the shields on itself.
public class EterniaCreatures : GlobalNPC
{
	// How much tougher and harder hitting the army is.
	internal const float Toughness = 1.2f;

	private float shove;

	public override bool InstancePerEntity => true;

	public override void SetDefaults(NPC npc) {
		if (!NPCID.Sets.BelongsToInvasionOldOnesArmy[npc.type] || npc.type is NPCID.DD2EterniaCrystal or NPCID.DD2LanePortal) return;
		npc.lifeMax = (int)(npc.lifeMax * Toughness);
		npc.damage = (int)(npc.damage * Toughness);
	}

	internal void Shove(float speed) => shove = speed;

	private static bool Crystal(NPC npc) => npc.type == NPCID.DD2EterniaCrystal;
	private static bool Guarded(NPC npc) => Crystal(npc) && EterniaPower.Aegis > 0;

	public override void PostAI(NPC npc) {
		if (Crystal(npc)) DrawDomes(npc);
		if (Crystal(npc) && !Main.dedServ && EterniaWaves.FinalWave && Main.GameUpdateCount % 3 == 0)
			new SparkParticle(npc.Top + new Vector2(Main.rand.NextFloat(-10f, 10f), 0f), new Vector2(0f, -Main.rand.NextFloat(6f, 12f)),
				new Color(130, 200, 255), 1.1f, 40, 0.99f).Emit();
		if (!EterniaSpells.Enemy(npc)) return;
		if (shove != 0f) {
			npc.position += Collision.TileCollision(npc.position, new Vector2(shove, 0f), npc.width, npc.height, true, true);
			shove = MathF.Abs(shove) < 0.6f ? 0f : shove * 0.85f;
			if (Main.netMode == NetmodeID.Server && Main.GameUpdateCount % 5 == 0) npc.netUpdate = true;
		}
		if (EterniaPower.Stasis <= 0) return;
		// Part of each step is taken back, so it works over any AI.
		npc.position -= npc.velocity * (EterniaLevel.StasisSlow * (EterniaSpells.Boss(npc) ? 0.5f : 1f));
		if (!Main.dedServ && (Main.GameUpdateCount + (ulong)npc.whoAmI) % 8 == 0)
			new SparkParticle(npc.Center + Main.rand.NextVector2Circular(npc.width * 0.7f, npc.height * 0.6f), new Vector2(0f, -0.3f),
				new Color(130, 220, 255), 0.8f, 26, 0.98f).Emit();
	}

	private static void DrawDomes(NPC crystal) {
		if (Main.dedServ) return;
		if (EterniaPower.Aegis > 0) Dome(crystal.Center, 1f, new Color(150, 190, 255));
		if (EterniaPower.Shield > 0) Dome(crystal.Center, 0.75f, new Color(120, 255, 220));
	}

	private static void Dome(Vector2 center, float size, Color color) {
		for (int i = 0; i < 2; i++) {
			float turn = MathHelper.Pi + (Main.GameUpdateCount * 0.03f + i * 0.5f) % 1f * MathHelper.Pi;
			new SparkParticle(center + EterniaSpellFx.Dome(turn.ToRotationVector2()) * size, Vector2.Zero, color, 1f, 22, 1f).Emit();
		}
	}

	public override void DrawEffects(NPC npc, ref Color drawColor) {
		if (EterniaPower.Stasis > 0 && EterniaSpells.Enemy(npc)) drawColor = Color.Lerp(drawColor, new Color(110, 200, 255), 0.6f);
	}

	// The extra life left, as a bar over the crystal.
	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (Crystal(npc) && EterniaWaves.FinalWave) Beam(spriteBatch, npc.Top - screenPos);
		if (!Crystal(npc) || EterniaPower.Shield <= 0 || EterniaPower.ShieldMax <= 0) return;
		Vector2 at = npc.Top - screenPos - new Vector2(32f, 18f);
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		spriteBatch.Draw(pixel, new Rectangle((int)at.X, (int)at.Y, 64, 8), new Color(10, 30, 30) * 0.9f);
		int width = (int)(60 * MathHelper.Clamp(EterniaPower.Shield / (float)EterniaPower.ShieldMax, 0f, 1f));
		spriteBatch.Draw(pixel, new Rectangle((int)at.X + 2, (int)at.Y + 2, width, 4), new Color(120, 255, 220));
	}

	// On the last wave the crystal draws mana from the sky.
	private static void Beam(SpriteBatch sb, Vector2 foot) {
		float pulse = 0.8f + 0.2f * MathF.Sin(Main.GameUpdateCount * 0.2f);
		Vector2 sky = foot - new Vector2(0f, 1400f);
		VfxArt.Line(sb, foot, sky, new Color(90, 150, 255), 46f * pulse, 0.3f);
		VfxArt.Line(sb, foot, sky, new Color(130, 200, 255), 18f * pulse, 0.7f);
		VfxArt.Line(sb, foot, sky, Color.White, 5f, 0.8f);
	}

	// The temporary shield is spent before the crystal's own life.
	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (!Crystal(npc) || EterniaPower.Shield <= 0) return;
		modifiers.ModifyHitInfo += (ref NPC.HitInfo info) => {
			int taken = Math.Min(EterniaPower.Shield, info.Damage - 1);
			EterniaPower.Shield -= taken;
			info.Damage -= taken;
		};
	}

	public override bool CanBeHitByNPC(NPC npc, NPC attacker) => !Guarded(npc);

	public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile) => Guarded(npc) ? false : null;
}
