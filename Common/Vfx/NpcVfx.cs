using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Bosses;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs;
using Wispbound.Content.NPCs.Abyss;
using Wispbound.Content.NPCs.Boss;
using Wispbound.Content.NPCs.Events;
using Wispbound.Content.NPCs.Guardians;
using Wispbound.Content.NPCs.Sky;

namespace Wispbound.Common.Vfx;

public sealed class NpcVfx : GlobalNPC
{
	private VfxTrail trail;
	private BossAfterimage afterimage;
	private Color? palette;
	private VfxStyle? resolvedStyle;
	private bool seen;
	private int observedPhase = -1;
	private bool deathPlayed;
	private ulong lastHit = ulong.MaxValue, lastLunge;
	private float lastSpeed;
	public override bool InstancePerEntity => true;
	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;
	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
		lateInstantiation && entity.ModNPC?.Mod == Mod
		// Guardians, the Knocker and the Veil Wanderer draw their own particles.
		&& entity.ModNPC is not (global::Wispbound.Content.NPCs.Caverns.Knocker or global::Wispbound.Content.NPCs.VeilWanderer or GuardianBase or GuardianAttack or ThresholdGuardian or SovereignPiece
			or global::Wispbound.Content.NPCs.Critters.Raccoon);
	public override void PostAI(NPC npc) {
		if (Main.dedServ || npc.IsABestiaryIconDummy) return;
		bool boss = MainBoss(npc);
		int phase = boss ? Phase(npc) : 0;
		if (observedPhase < 0) observedPhase = phase;
		if (IsElderMasquerading(npc)) {
			trail.Reset();
			afterimage.Reset();
			return;
		}

		float radius = Radius(npc);
		if (!VfxArt.Visible(npc.Center, radius + 140f)) {
			trail.Reset();
			afterimage.Reset();
			observedPhase = phase;
			return;
		}

		Color color = Tint(npc);
		VfxStyle style = Style(npc);
		if (!seen) {
			seen = true;
			if (boss) BossVfx.OnIntro(npc, color);
			// Townsfolk were here before the world loaded; their arrivals stage themselves.
			else if (!npc.townNPC) PartVfx.Appear(npc.Center, style, color, radius / 46f);
		}
		if (phase > observedPhase) {
			observedPhase = phase;
			BossVfx.OnPhase(npc, color);
		}

		if (boss) {
			trail.Record(npc.Center);
			if (Main.GameUpdateCount % 2 == 0) afterimage.Record(npc);
			BossVfx.TickAttack(npc, trail, color, observedPhase > 0);
			Lunge(npc, style, color);
		}
		else if ((Main.GameUpdateCount + (ulong)npc.whoAmI) % 12 == 0 && npc.Opacity > 0.1f) {
			VfxArt.DustBurst(npc.Center, color, 1, radius * 0.45f, 1.15f, 0.92f, 0.65f, ambient: true);
		}
	}
	// A sudden burst of speed is a dash: kick the element out behind the boss so the start of the move reads.
	private void Lunge(NPC npc, VfxStyle style, Color color) {
		float speed = npc.velocity.Length();
		if (speed - lastSpeed > 7f && Main.GameUpdateCount - lastLunge > 30) {
			lastLunge = Main.GameUpdateCount;
			PartVfx.Cast(npc.Center, -npc.velocity, style, color, 1.4f);
			VfxShake.Cue(npc.Center);
		}
		lastSpeed = speed;
	}

	// Only bosses get a halo; ordinary enemies show just their sprite, as in vanilla.
	public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (npc.IsABestiaryIconDummy || !MainBoss(npc) || IsElderMasquerading(npc)
			|| !VfxArt.Visible(npc.Center, Radius(npc) * 2.8f + 128f)) return true;

		Color color = Tint(npc);
		afterimage.Draw(spriteBatch, npc, screenPos, color, observedPhase > 0);
		BossAfterimage.DrawBossGlow(spriteBatch, npc, screenPos, color, Radius(npc), observedPhase > 0);
		return true;
	}

	public override void HitEffect(NPC npc, NPC.HitInfo hit) {
		if (Main.dedServ || Cutscenes.CutsceneShow.Staging || IsElderMasquerading(npc) || !VfxArt.Visible(npc.Center, 260f)) return;
		float radius = Radius(npc);
		bool boss = MainBoss(npc);
		VfxStyle style = Style(npc);
		Color color = Tint(npc);
		if (npc.life <= 0) {
			if (deathPlayed) return;
			deathPlayed = true;
			if (boss) BossVfx.OnDeath(npc, color);
			else {
				BossVfx.EmitEnemyTouch(npc, style, color, death: true);
				VfxSystem.Play(npc.Center, color, radius * 1.15f, VfxBeat.Death, style);
			}
			return;
		}

		ulong tick = Main.GameUpdateCount;
		if (lastHit != ulong.MaxValue && tick - lastHit < 8 || !VfxArt.Visible(npc.Center, radius + 80f)) return;
		lastHit = tick;
		Vector2 position = npc.Center - Vector2.UnitX * (hit.HitDirection * npc.width * 0.32f);
		VfxSystem.Play(position, color, radius * (hit.Crit ? 0.95f : 0.65f), VfxBeat.Impact, style);
		if (!boss) BossVfx.EmitEnemyTouch(npc, style, color, death: false);
	}
	private Color Tint(NPC npc) => palette ??= VfxPalette.For(npc.ModNPC);
	private VfxStyle Style(NPC npc) => resolvedStyle ??= ResolveStyle(npc.ModNPC);
	private static VfxStyle ResolveStyle(ModNPC modNpc) {
		if (modNpc is ElderWisp or Sirin or SirinAcolyte or SirinCantor) return VfxStyle.Haunt;
		if (modNpc is HollowSovereign or HollowShade) return VfxStyle.Void;
		if (modNpc is Alkonost or AlkonostAcolyte or RaijuBeast) return VfxStyle.Static;
		if (modNpc is Poludnitsa) return VfxStyle.Shard;

		string ns = modNpc?.GetType().Namespace ?? string.Empty;
		if (ns.Contains(".Abyss") || ns.Contains(".Corruption") || ns.Contains(".Crimson")) return VfxStyle.Void;
		if (ns.Contains(".Mire") || ns.Contains(".Jungle") || ns.Contains(".Mushroom")) return VfxStyle.Spore;
		if (ns.Contains(".Geode") || ns.Contains(".Desert") || ns.Contains(".Caverns") || ns.Contains(".Snow")) return VfxStyle.Shard;
		if (ns.Contains(".Storm") || ns.Contains(".Hallow") || ns.Contains(".Underworld")) return VfxStyle.Static;
		return VfxStyle.Haunt;
	}
	private static bool MainBoss(NPC npc) =>
		(npc.boss || npc.ModNPC is EventChampion) && (npc.realLife < 0 || npc.realLife == npc.whoAmI);
	private static bool IsElderMasquerading(NPC npc) =>
		npc.ModNPC is ElderWisp && (int)npc.ai[1] == 0;
	private static int Phase(NPC npc) => npc.ModNPC switch {
		ElderWisp or HollowSovereign or Alkonost or Sirin => (int)npc.ai[0],
		// These keep their phase in ai3 and turn it on their own schedule, not at half life.
		global::Wispbound.Content.NPCs.Jungle.Prism.MirePrism or global::Wispbound.Content.NPCs.Dungeon.Keepers.KeeperBoss => (int)npc.ai[3],
		_ => npc.life < npc.lifeMax * 0.5f ? 1 : 0,
	};
	private static float Radius(NPC npc) => Math.Clamp(Math.Max(npc.width, npc.height) * 0.68f, 24f, 122f);
}
