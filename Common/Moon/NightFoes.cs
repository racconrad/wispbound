using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.VanillaBoss;
using Wispbound.Common.Vanilla.Bosses;
using Wispbound.Common.Config;

namespace Wispbound.Common.Moon;

// Enemies under the night sky. A blue moon hardens all of them; after the first mechanical boss any night may also
// hand one the lunar blessing, which makes it far sturdier and lets it spit moonlight.
public class NightFoes : GlobalNPC
{
	private const int BlessedOdds = 8, BlueBlessedOdds = 3, DartEvery = 210;

	private bool moonlit, blessed;
	private int dart;

	public override bool InstancePerEntity => true;

	private static bool Common(NPC npc) => !npc.friendly && !npc.townNPC && !npc.boss && npc.damage > 0 && npc.lifeMax > 5
		&& !npc.SpawnedFromStatue && npc.aiStyle != NPCAIStyleID.Worm && npc.position.Y < Main.worldSurface * 16.0;

	public override void OnSpawn(NPC npc, IEntitySource source) {
		if (!WispboundWorldConfig.Now.LunarNights || Main.dayTime || source is EntitySource_Parent || !Common(npc)) return;
		moonlit = BlueMoon.Active;
		blessed = Main.hardMode && NPC.downedMechBossAny && Main.rand.NextBool(moonlit ? BlueBlessedOdds : BlessedOdds);
		if (!moonlit && !blessed) return;
		if (blessed) {
			npc.knockBackResist *= 0.4f;
			npc.value *= 2f;
		}
		npc.netUpdate = true;
	}

	// Scaled at the blows instead of in the stats, so every client agrees without touching life totals.
	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (moonlit) modifiers.FinalDamage *= 0.8f;
		if (blessed) modifiers.FinalDamage *= 0.6f;
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
		if (moonlit) modifiers.SourceDamage *= 1.2f;
		if (blessed) modifiers.SourceDamage *= 1.25f;
	}

	public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo) {
		if (blessed) target.AddBuff(BuffID.Slow, 180);
	}

	public override void PostAI(NPC npc) {
		if (!blessed) return;
		if (!Main.dedServ) {
			Lighting.AddLight(npc.Center, 0.25f, 0.4f, 0.75f);
			if (Main.rand.NextBool(5))
				new SparkParticle(npc.Center + Main.rand.NextVector2Circular(npc.width * 0.6f, npc.height * 0.6f),
					new Vector2(0f, -Main.rand.NextFloat(0.5f, 1.4f)), new Color(170, 200, 255), 0.8f, 26, 0.96f).Emit();
			// Two motes circle it like small moons.
			if (Main.GameUpdateCount % 3 == 0) {
				Vector2 orbit = (Main.GameUpdateCount * 0.09f).ToRotationVector2() * new Vector2(npc.width * 0.5f + 16f, npc.height * 0.35f);
				new SparkParticle(npc.Center + orbit, Vector2.Zero, new Color(220, 232, 255), 0.9f, 14, 1f).Emit();
				new SparkParticle(npc.Center - orbit, Vector2.Zero, new Color(150, 185, 255), 0.9f, 14, 1f).Emit();
			}
		}
		if (Main.netMode == NetmodeID.MultiplayerClient || ++dart < DartEvery || !npc.HasValidTarget) return;
		Player target = Main.player[npc.target];
		if (npc.Distance(target.Center) > 520f || !Collision.CanHitLine(npc.Center, 1, 1, target.Center, 1, 1)) return;
		dart = 0;
		BossPatternNPC.Dart(npc, BossStyles.MoonDart, npc.Center, npc.DirectionTo(target.Center) * 6f, 30, 34);
	}

	// The lunar globe: a soft orb of moonlight behind the blessed enemy.
	public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (!blessed) return true;
		Texture2D glow = VfxTextures.SoftGlow.Value;
		float size = Math.Max(npc.width, npc.height) * 2f + 28f;
		float pulse = 0.85f + 0.15f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f);
		spriteBatch.Draw(glow, npc.Center - screenPos, null, new Color(120, 170, 255, 0) * (0.6f * pulse), 0f,
			glow.Size() * 0.5f, size / glow.Width, SpriteEffects.None, 0f);
		return true;
	}

	public override void DrawEffects(NPC npc, ref Color drawColor) {
		if (blessed) drawColor = Color.Lerp(drawColor, new Color(120, 170, 255), 0.55f);
	}

	public override void ModifyTypeName(NPC npc, ref string typeName) {
		if (blessed) typeName = Language.GetTextValue("Mods.Wispbound.Night.Blessed", typeName);
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) {
		bitWriter.WriteBit(moonlit);
		bitWriter.WriteBit(blessed);
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) {
		moonlit = bitReader.ReadBit();
		blessed = bitReader.ReadBit();
	}

	// Ghosts walk the surface under a blue moon, and wraiths once the world has turned.
	public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
		if (!BlueMoon.Active || !spawnInfo.Player.ZoneOverworldHeight || spawnInfo.PlayerInTown || spawnInfo.Invasion) return;
		pool[NPCID.Ghost] = 1f;
		if (Main.hardMode) pool[NPCID.Wraith] = 0.8f;
	}

	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (!BlueMoon.Active || !player.ZoneOverworldHeight) return;
		spawnRate = (int)(spawnRate * 0.55f);
		maxSpawns = (int)(maxSpawns * 1.6f);
	}
}
