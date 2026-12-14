using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Desert;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Events;

public class EventAccessoryPlayer : ModPlayer
{
	public bool FernFlower, RaijuTail, NoonKerchief;
	private int _fernCd, _raijuCd, _noonCd;
	private float _fallStartY;
	private bool _wasAirborne;

	public override void ResetEffects() => FernFlower = RaijuTail = NoonKerchief = false;

	public override void UpdateDead() {
		_fernCd = _raijuCd = _noonCd = 0;
		_wasAirborne = false;
	}

	public override void PostUpdateEquips() {
		if (_fernCd > 0) _fernCd--;
		if (_raijuCd > 0) _raijuCd--;
		if (_noonCd > 0) _noonCd--;
		UpdateRaijuLanding();
	}

	private void UpdateRaijuLanding() {
		bool airborne = Player.velocity.Y != 0f;
		if (airborne && (!_wasAirborne || Player.position.Y < _fallStartY)) _fallStartY = Player.position.Y;
		if (RaijuTail && !airborne && _wasAirborne && _raijuCd <= 0 && Player.whoAmI == Main.myPlayer) {
			float fallTiles = (Player.position.Y - _fallStartY) / 16f;
			if (fallTiles >= 6f) {
				_raijuCd = 180;
				float mult = MathHelper.Clamp(1f + (fallTiles - 6f) * 0.05f, 1f, 1.5f);
				int dmg = (int)((Main.hardMode ? 50 : 28) * mult);
				BurstArea(Player.Bottom, 144f, dmg, 4.5f, Mark.Static, SoundID.Item122 with { Pitch = 0.1f, Volume = 0.65f }, Common.Resonance.Resonance.ColorFor(Mark.Static));
			}
		}
		_wasAirborne = airborne;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Player.whoAmI != Main.myPlayer) return;
		if (NoonKerchief && Main.dayTime && _noonCd <= 0) {
			_noonCd = (int)MathHelper.Lerp(420f, 270f, DesertSun.NoonFactor());
			int dmg = Main.hardMode ? 34 : 20;
			int dir = target.Center.X >= Player.Center.X ? 1 : -1;
			Player.ApplyDamageToNPC(target, dmg, 1f, dir, false, DamageClass.Generic);
			target.AddBuff(BuffID.OnFire, 240);
			Common.Resonance.Resonance.Apply(target, Mark.Shard, Player.whoAmI, dmg);
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.35f, Volume = 0.5f }, target.Center);
				ResonanceVisualSystem.AddRing(target.Center, new Color(255, 210, 95), 68f);
			}
		}
	}

	internal void TriggerFernBloom() {
		if (!FernFlower || _fernCd > 0 || Player.whoAmI != Main.myPlayer) return;
		_fernCd = 150;
		Player.Heal(6);
		int dmg = Main.hardMode ? 30 : 18;
		BurstArea(Player.Center, 160f, dmg, 2f, Mark.Spore, SoundID.Item4 with { Pitch = 0.3f, Volume = 0.55f }, new Color(245, 130, 170));
	}

	private void BurstArea(Vector2 center, float radius, int dmg, float kb, Mark mark, SoundStyle sound, Color ringColor) {
		float rSq = radius * radius;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (!npc.CanBeChasedBy() || Vector2.DistanceSquared(npc.Center, center) > rSq) continue;
			int dir = npc.Center.X >= center.X ? 1 : -1;
			Player.ApplyDamageToNPC(npc, dmg, kb, dir, false, DamageClass.Generic);
			Common.Resonance.Resonance.Apply(npc, mark, Player.whoAmI, dmg);
		}
		if (!Main.dedServ) {
			SoundEngine.PlaySound(sound, center);
			ResonanceVisualSystem.AddRing(center, ringColor, radius);
		}
	}
}
