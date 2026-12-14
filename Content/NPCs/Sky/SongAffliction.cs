using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Sky;

/// <summary>Song wave effects on non-boss enemies (Pacify, Rout, Lure, Ground). Bosses only take bonus damage.</summary>
public class SongAffliction : GlobalNPC
{
	public const int ModeLull = 1;
	public const int ModeDirge = 2;
	public const int ModeChorale = 3;
	public const int ModeDuet = 4;

	public override bool InstancePerEntity => true;
	private int mode;
	private int ticks;
	private Vector2 anchor;

	public static void ModifyBossDamage(NPC target, ref NPC.HitModifiers modifiers) {
		if (target.boss)
			modifiers.SourceDamage *= 1.2f;
	}

	public static void Apply(NPC target, int songMode, Vector2 focusPoint, int duration = 150) {
		if (target.boss || target.friendly)
			return;
		SongAffliction state = target.GetGlobalNPC<SongAffliction>();
		state.mode = songMode;
		state.ticks = duration;
		state.anchor = focusPoint;
		if (songMode == ModeDirge)
			target.AddBuff(BuffID.Confused, duration);
	}

	public override void PostAI(NPC npc) {
		if (ticks <= 0 || npc.boss)
			return;
		ticks--;

		switch (mode) {
			case ModeLull:
				// Pacified: dampens chase velocity and gently drifts away from the player.
				npc.velocity *= 0.86f;
				if (npc.HasValidTarget) {
					Vector2 away = (npc.Center - Main.player[npc.target].Center).SafeNormalize(Vector2.Zero);
					npc.velocity += away * 0.25f;
				}
				break;
			case ModeDirge:
				// Routed: actively flees away from the nearest player.
				if (npc.HasValidTarget) {
					Vector2 flee = (npc.Center - Main.player[npc.target].Center).SafeNormalize(Vector2.Zero);
					npc.velocity.X = MathHelper.Lerp(npc.velocity.X, flee.X * 5.5f, 0.14f);
				}
				break;
			case ModeChorale:
				// Lured: pulled steadily toward the song's harmonic focus point.
				Vector2 toFocus = anchor - npc.Center;
				if (toFocus.Length() > 24f)
					npc.velocity = Vector2.Lerp(npc.velocity, toFocus.SafeNormalize(Vector2.Zero) * 5.5f, 0.16f);
				else
					npc.velocity *= 0.8f;
				break;
			case ModeDuet:
				// Discordant: loses lift and sways unpredictably in short rhythmic jolts.
				npc.velocity.Y = Math.Max(npc.velocity.Y, 1.8f);
				npc.velocity.X += (float)Math.Sin(ticks * 0.35f) * 0.45f;
				break;
		}

		if (Main.netMode != NetmodeID.Server && ticks % 8 == 0) {
			Color color = mode is ModeLull or ModeChorale ? BossColors.Alkonost : BossColors.Sirin;
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(npc.Hitbox), new Vector2(0f, -1.2f) + Main.rand.NextVector2Circular(2f, 2f),
				DustID.TintableDustLighted, color, 0.85f);
		}
	}
}
