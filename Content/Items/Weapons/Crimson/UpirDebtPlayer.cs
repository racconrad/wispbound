using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Crimson;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Weapons.Crimson;

public class UpirDebtPlayer : ModPlayer
{
	public int BloodDebt;
	public int DebtGraceTicks;
	private int healCooldown;
	private int drainTicker;

	public void StealLife(int amount) {
		if (amount <= 0)
			return;
		DebtGraceTicks = 240; // 4 seconds of grace before blood debt comes due.
		if (healCooldown > 0)
			return;
		healCooldown = 14;
		int space = System.Math.Max(0, 60 - BloodDebt);
		int gain = System.Math.Min(amount, System.Math.Max(1, space));
		if (Main.myPlayer == Player.whoAmI)
			Player.Heal(gain);
		BloodDebt = System.Math.Min(60, BloodDebt + gain);
		Player.AddBuff(ModContent.BuffType<BloodDebtBuff>(), 245);
	}

	public override void PostUpdate() {
		if (healCooldown > 0)
			healCooldown--;
		if (BloodDebt <= 0)
			return;
		if (DebtGraceTicks > 0) {
			DebtGraceTicks--;
			Player.AddBuff(ModContent.BuffType<BloodDebtBuff>(), System.Math.Max(2, DebtGraceTicks));
			return;
		}
		// Stopped hitting for 4 s: repay blood debt in life.
		Player.AddBuff(ModContent.BuffType<BloodDebtBuff>(), 10);
		if (++drainTicker < 6)
			return;
		drainTicker = 0;
		int pay = System.Math.Min(2, BloodDebt);
		BloodDebt -= pay;
		if (Player.statLife > 1) {
			int lost = System.Math.Min(pay, Player.statLife - 1);
			Player.statLife -= lost;
			if (!Main.dedServ) {
				CombatText.NewText(Player.Hitbox, Color.Crimson, -lost);
				SoundEngine.PlaySound(SoundID.NPCHit1 with { Pitch = -0.4f, Volume = 0.35f }, Player.Center);
				for (int i = 0; i < 4; i++)
					VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Player.Hitbox), new Vector2(0f, -1f), DustID.TintableDustLighted, new Color(255, 72, 88), 1f, ambient: false);
			}
		}
	}

	public override void UpdateDead() {
		BloodDebt = 0;
		DebtGraceTicks = 0;
	}
}
