using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Fae.Unseelie;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Fae.Unseelie;

public partial class UnseelieAccessoryPlayer : ModPlayer
{
	public bool hexedThimble, sanguineLocket, cinderRibbon, shroudVeil, hushBell, marshLanternCharm;
	private int _siphonHits, _siphonHitCd, _siphonKillCd, _bloodlustTicks, _emberCd;
	private int _stillTicks, _shroudCd, _shroudDashTicks, _hushCd, _marshCd, _marshSpeedTicks;
	private int _hexCrits, _hexCd, _stitchTicks, _stitchEchoCd, _hexPinTicks;
	private int _stitchA = -1, _stitchB = -1, _hexPinNpc = -1;
	private bool _shroudReady;

	public override void ResetEffects() =>
		hexedThimble = sanguineLocket = cinderRibbon = shroudVeil = hushBell = marshLanternCharm = false;

	public override void UpdateDead() {
		_siphonHits = _siphonHitCd = _siphonKillCd = _bloodlustTicks = _emberCd = 0;
		_stillTicks = _shroudCd = _shroudDashTicks = _hushCd = _marshCd = _marshSpeedTicks = 0;
		_hexCrits = _hexCd = _stitchTicks = _stitchEchoCd = _hexPinTicks = 0;
		_shroudReady = false;
		_stitchA = _stitchB = _hexPinNpc = -1;
	}

	public override void PostUpdateEquips() {
		if (_siphonHitCd > 0) _siphonHitCd--;
		if (_siphonKillCd > 0) _siphonKillCd--;
		if (_emberCd > 0) _emberCd--;
		if (_shroudCd > 0) _shroudCd--;
		if (_hushCd > 0) _hushCd--;
		if (_marshCd > 0) _marshCd--;
		if (_hexCd > 0) _hexCd--;
		if (_stitchEchoCd > 0) _stitchEchoCd--;

		if (_bloodlustTicks > 0) {
			_bloodlustTicks--;
			Player.GetAttackSpeed(DamageClass.Melee) += 0.12f;
			Player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.12f;
		}
		if (_marshSpeedTicks > 0) { _marshSpeedTicks--; Player.moveSpeed += 0.18f; }
		if (_shroudDashTicks > 0) { _shroudDashTicks--; Player.moveSpeed += 0.25f; }

		UpdateShroudVeil();
		UpdateHushBell();
		UpdateHexStitch();

		if (cinderRibbon && _emberCd <= 0 && Player.whoAmI == Main.myPlayer && MathF.Abs(Player.velocity.X) > 4.5f) {
			_emberCd = 14;
			Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Bottom - new Vector2(0f, 8f),
				new Vector2(-Player.velocity.X * 0.15f, -0.4f), ModContent.ProjectileType<CinderRibbonEmber>(),
				16, 0.5f, Player.whoAmI);
		}
	}

	private void UpdateShroudVeil() {
		if (!shroudVeil) { _stillTicks = 0; _shroudReady = false; return; }
		if (_shroudReady) {
			Player.aggro -= 400;
			if (!Main.dedServ && Main.rand.NextBool(4))
				VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Player.Hitbox), new Vector2(0f, -0.5f), DustID.TintableDustLighted, new Color(110, 220, 230), 1.05f);
			return;
		}
		if (_shroudCd <= 0 && Player.velocity.LengthSquared() < 0.12f) {
			if (++_stillTicks >= 60) {
				_shroudReady = true;
				_stillTicks = 0;
				if (!Main.dedServ) {
					SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.35f, Volume = 0.4f }, Player.Center);
					ResonanceVisualSystem.AddRing(Player.Center, Common.Resonance.Resonance.ColorFor(Mark.Haunt), 44f);
				}
			}
		}
		else _stillTicks = 0;
	}

	private void UpdateHushBell() {
		if (!hushBell) return;
		Player.aggro -= 250;
		if (_hushCd > 0 || Player.whoAmI != Main.myPlayer) return;

		bool close = false;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.CanBeChasedBy() && Vector2.DistanceSquared(npc.Center, Player.Center) <= 112f * 112f) { close = true; break; }
		}
		if (!close) return;

		_hushCd = 360;
		int dmg = Main.hardMode ? 24 : 12;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (!npc.CanBeChasedBy() || Vector2.DistanceSquared(npc.Center, Player.Center) > 160f * 160f) continue;
			if (!npc.boss) { npc.AddBuff(BuffID.Slow, 180); npc.velocity *= 0.6f; }
			Common.Resonance.Resonance.Apply(npc, Mark.Haunt, Player.whoAmI, dmg);
		}
		if (!Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.25f, Volume = 0.65f }, Player.Center);
			ResonanceVisualSystem.AddRing(Player.Center, Common.Resonance.Resonance.ColorFor(Mark.Haunt), 160f);
		}
	}
}
