using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Boss;

namespace Wispbound.Content.NPCs.Boss;

// One gore per piece of the Lanternist: hat, lantern, hand, jaw, shard and the torn coat.
[Autoload(false)]
public class ElderGore(string name) : ModGore
{
	public override string Name => name;
	public override string Texture => "Wispbound/Content/NPCs/Boss/Gores/" + name;
}

public class ElderGoreLoader : ILoadable
{
	public static readonly string[] Names = { "Hat", "Lantern", "Hand", "Jaw", "Shard", "Coat0", "Coat1", "Coat2", "Coat3", "Coat4" };

	public void Load(Mod mod) {
		foreach (string name in Names) mod.AddContent(new ElderGore(name));
	}

	public void Unload() { }
}

// It does not drop dead: the coat empties, the eyes gutter out, the lantern slips; the last tick is the gore.
public partial class ElderWisp
{
	private const int Dying = 6, DeathTicks = 150;

	private bool IsDying => Attack == Dying;
	private float EyeFade => IsDying ? MathF.Max(0f, 1f - Timer / (DeathTicks * 0.65f)) * (Main.rand.NextBool(4) ? 0.3f : 1f) : 1f;
	private float FallOffset => IsDying ? Timer * Timer * 0.012f : 0f;

	public override bool CheckDead() {
		if (IsDying && Timer >= DeathTicks) return true;
		if (!IsDying) {
			NPC.ai[1] = Dying;
			Timer = 0f;
			NPC.netUpdate = true;
		}
		NPC.life = 1;
		NPC.dontTakeDamage = true;
		return false;
	}

	private void Die() {
		NPC.life = 1;
		NPC.dontTakeDamage = true;
		NPC.velocity *= 0.9f;
		if (Timer < DeathTicks) {
			DeathEffects();
			return;
		}
		Scatter();
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		NPC.dontTakeDamage = false;
		NPC.life = 0;
		NPC.checkDead();
	}

	private void DeathEffects() {
		if (Main.dedServ) return;
		float k = Timer / DeathTicks;
		Lighting.AddLight(NPC.Center, 0.2f + 0.4f * k, 0.5f, 0.6f);
		VfxShake.At(NPC.Center, 1f + 5f * k, 0.3f, 1200f);
		for (int i = 0; i < 2; i++)
			new SmokeParticle(NPC.Center + Main.rand.NextVector2Circular(30f, 40f), new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -Main.rand.NextFloat(0.8f, 2f)),
				(i == 0 ? new Color(14, 12, 22) : new Color(40, 18, 60)) * ElderFx.Shade, 0.9f, 2.4f, 50).Emit();
		if (Timer % 25 == 0) {
			SoundEngine.PlaySound(SoundID.NPCHit36 with { Pitch = -0.5f + k }, NPC.Center);
			new RingParticle(NPC.Center, BossColors.ElderViolet, 6f, 80f + Timer, 24).Emit();
		}
	}

	// The hat, the lantern, the hands and the coat go their own ways in a burst of smoke and sparks.
	private void Scatter() {
		if (Main.dedServ) return;
		VfxShake.BossPhase(NPC.Center);
		new RingParticle(NPC.Center, BossColors.ElderTeal, 10f, 260f, 30).Emit();
		new RingParticle(NPC.Center, BossColors.ElderViolet, 6f, 180f, 26).Emit();
		for (int i = 0; i < 40; i++)
			new SmokeParticle(NPC.Center, Main.rand.NextVector2Circular(7f, 7f), new Color(24, 14, 36) * ElderFx.Shade, 1f, 3f, 60).Emit();
		for (int i = 0; i < 30; i++)
			new SparkParticle(NPC.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 12f), i % 2 == 0 ? BossColors.ElderTeal : BossColors.ElderViolet, 0.9f, 28, 0.93f).Emit();
		foreach (string name in ElderGoreLoader.Names) {
			int copies = name == "Hand" ? 2 : name == "Shard" ? 3 : 1;
			for (int c = 0; c < copies; c++) {
				Vector2 push = Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(2f, 5f) - Vector2.UnitY * 2f;
				Vector2 from = name switch {
					"Hat" => NPC.Center + new Vector2(0f, -40f),
					"Lantern" => LanternPos,
					"Hand" => NPC.Center + new Vector2((c * 2 - 1) * 84f, 18f),
					_ => NPC.Center + Main.rand.NextVector2Circular(24f, 30f)
				};
				Gore.NewGore(NPC.GetSource_FromThis(), from, push, Mod.Find<ModGore>(name).Type);
			}
		}
	}

	// The coat sinks and trembles harder as the end nears.
	private void DrawDeath(SpriteBatch batch, Vector2 screenPos) {
		float k = Timer / DeathTicks;
		Vector2 shake = Main.rand.NextVector2Circular(1f, 1f) * (1f + 6f * k);
		SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		batch.Draw(TextureAssets.Npc[Type].Value, NPC.Center + shake + new Vector2(0f, 12f * k) - screenPos, NPC.frame, Color.White, 0f,
			NPC.frame.Size() * 0.5f, 1f, effects, 0f);
	}
}
