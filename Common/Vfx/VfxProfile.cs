using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Events;
using Wispbound.Content.Projectiles;
using Wispbound.Content.Projectiles.Abyss;
using Wispbound.Content.Projectiles.Boss;
using Wispbound.Content.Projectiles.Sky;

using Wispbound.Content.Projectiles.Guardians;
using Wispbound.Content.Projectiles.VanillaBoss;
using Wispbound.Content.Projectiles.Storm;

namespace Wispbound.Common.Vfx;

internal enum VfxStyle : byte { Default, Neutral, Haunt, Spore, Shard, Static, Void }

internal static class VfxProfile
{
	public static bool ShouldSuppress(Projectile p) {
		if (p.Opacity < 0.08f || ProjectileID.Sets.IsAWhip[p.type]) return true;
		// BossProjectileVfx.Handles runs before this in ProjectileVfx, so its hazards (WispPath, ElderRoot, EventHazard, ...) are not listed here.
		return p.ModProjectile is BossDart or BossLine or GuardianPet or ImpureCoinRite
			or ThresholdHaloRing or BlessedHookHead or FairyTetherBeam or PrismBounceBeam
            or StormChargeNode or StormArc or SovereignBeam or ChoirWave or ChoirBell or AcolyteOmenProj
            or Content.Projectiles.Moon.MoonRiteProj or Content.Projectiles.Moon.MoonBeamProj or Content.Projectiles.Moon.MoonSlashProj;
	}

	public static VfxStyle Resolve(Projectile p) {
		if (p.ModProjectile is IMarkSource src && src.Mark != Mark.None)
			return FromMark(src.Mark);

		if (p.friendly && p.TryGetGlobalProjectile<ResonanceGlobalProjectile>(out var gp) && gp.Mark != Mark.None)
			return FromMark(gp.Mark);

		// Main boss and biome hostile projectiles get the mark profile matching their theme.
		return p.ModProjectile switch {
			// Elder Wisp & Wild Hunt (spectral spirit)
			SpiritBolt or HuntArrow or HuntHound or EchoRider or GaleGust or FairyTetherBeam => VfxStyle.Haunt,
			// Sirin (weeping twilight haunt)
			SorrowTearProj or SorrowDirgeProj or SorrowBellProj or SirinArrowProj or SirinWispProj or AcolyteLamentBladeProj => VfxStyle.Haunt,
			// Hollow Sovereign & Abyss (collapsing void)
			VoidOrb => VfxStyle.Void,
			// Alkonost & Raiju (harmonic/storm lightning)
			JoyNoteProj or DawnChordProj or JoyGlissandoProj or AlkonostNoteProj or AcolyteChimeFeatherProj
				or ThunderBall or SparkAftershock or StaticBoltHostile or StormChargeNode => VfxStyle.Static,
			// Poludnitsa, Glass Rain & Geode (angular facets)
			NoonSickle or ShardBurstHostile or PrismBounceBeam => VfxStyle.Shard,
			// Reed Bailiff & Mire (billowing spores)
			BailiffMillstone or SporeCloud or SporeRingShroom => VfxStyle.Spore,
			_ => VfxStyle.Neutral,
		};
	}

	public static VfxStyle FromMark(Mark mark) => mark switch {
		Mark.Haunt => VfxStyle.Haunt,
		Mark.Spore => VfxStyle.Spore,
		Mark.Shard => VfxStyle.Shard,
		Mark.Static => VfxStyle.Static,
		Mark.Void => VfxStyle.Void,
		_ => VfxStyle.Neutral,
	};

	public static void EmitAmbient(VfxStyle style, Projectile p, Color color, float radius, ulong tick) {
		switch (style) {
			case VfxStyle.Haunt: HauntVfxProfile.EmitAmbient(p, color, radius, tick); break;
			case VfxStyle.Spore: SporeVfxProfile.EmitAmbient(p, color, radius, tick); break;
			case VfxStyle.Shard: ShardVfxProfile.EmitAmbient(p, color, radius, tick); break;
			case VfxStyle.Static: StaticVfxProfile.EmitAmbient(p, color, radius, tick); break;
			case VfxStyle.Void: VoidVfxProfile.EmitAmbient(p, color, radius, tick); break;
		}
	}

	public static void Draw(VfxStyle style, SpriteBatch batch, Projectile p, in VfxTrail trail, Color color, float radius, float opacity) {
		switch (style) {
			case VfxStyle.Haunt: HauntVfxProfile.Draw(batch, p, trail, color, radius, opacity); break;
			case VfxStyle.Spore: SporeVfxProfile.Draw(batch, p, trail, color, radius, opacity); break;
			case VfxStyle.Shard: ShardVfxProfile.Draw(batch, p, trail, color, radius, opacity); break;
			case VfxStyle.Static: StaticVfxProfile.Draw(batch, p, trail, color, radius, opacity); break;
			case VfxStyle.Void: VoidVfxProfile.Draw(batch, p, trail, color, radius, opacity); break;
			case VfxStyle.Neutral: NeutralVfxProfile.Draw(batch, p, trail, color, radius, opacity); break;
		}
	}

	public static void EmitBurstDust(VfxStyle style, Vector2 center, Color color, float radius, int count, float speed, float scale, float lift) {
		switch (style) {
			case VfxStyle.Haunt: HauntVfxProfile.EmitBurstDust(center, color, radius, count); break;
			case VfxStyle.Spore: SporeVfxProfile.EmitBurstDust(center, color, radius, count); break;
			case VfxStyle.Shard: ShardVfxProfile.EmitBurstDust(center, color, radius, count); break;
			case VfxStyle.Static: StaticVfxProfile.EmitBurstDust(center, color, radius, count); break;
			case VfxStyle.Void: VoidVfxProfile.EmitBurstDust(center, color, radius, count); break;
			case VfxStyle.Neutral: VfxArt.DustBurst(center, color, System.Math.Min(count, 4), radius * 0.1f, speed * 0.6f, scale * 0.75f, lift); break;
			default: VfxArt.DustBurst(center, color, count, radius * 0.14f, speed, scale, lift); break;
		}
	}

	public static bool DrawBurst(VfxStyle style, SpriteBatch batch, Vector2 pos, Color color, float radius, float progress, float fade) {
		switch (style) {
			case VfxStyle.Haunt: HauntVfxProfile.DrawBurst(batch, pos, color, radius, progress, fade); return true;
			case VfxStyle.Spore: SporeVfxProfile.DrawBurst(batch, pos, color, radius, progress, fade); return true;
			case VfxStyle.Shard: ShardVfxProfile.DrawBurst(batch, pos, color, radius, progress, fade); return true;
			case VfxStyle.Static: StaticVfxProfile.DrawBurst(batch, pos, color, radius, progress, fade); return true;
			case VfxStyle.Void: VoidVfxProfile.DrawBurst(batch, pos, color, radius, progress, fade); return true;
			case VfxStyle.Neutral:
				VfxArt.Ring(batch, pos, color, progress, radius * (0.2f + 0.55f * (1f - fade * fade)), fade * 0.35f);
				return true;
			default: return false;
		}
	}
}
