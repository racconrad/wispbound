using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Wispbound.Common.Larp;

// Nonsense that happens to someone pretending very hard.
public partial class LarpPlayer
{
	private static readonly int[] Relics = { ItemID.OldShoe, ItemID.TinCan, ItemID.FishingSeaweed, ItemID.Wood, ItemID.DirtBlock };

	private int banter = 60 * 20, antic = 60 * 45;

	private void Antics() {
		if (Player.dead) return;
		if (--banter <= 0) {
			banter = Main.rand.Next(60 * 35, 60 * 80);
			Say(Line("Idle." + Class));
		}
		if (--antic > 0) return;
		antic = Main.rand.Next(60 * 60, 60 * 150);
		switch (Main.rand.Next(5)) {
			case 0: LevelUp(); break;
			case 1: Trip(); break;
			case 2: Relic(); break;
			default: Speciality(); break;
		}
	}

	// The trick of the chosen class, as this character imagines it.
	private void Speciality() {
		Say(Line("Trick." + Class));
		switch (Class) {
			case LarpClass.Warrior:
				// The war cry is so odd that whoever hears it gets confused.
				SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.8f }, Player.Center);
				foreach (NPC npc in Main.ActiveNPCs)
					if (!npc.friendly && npc.Distance(Player.Center) < 400f) npc.AddBuff(BuffID.Confused, 180);
				break;
			case LarpClass.Ranger:
				for (int i = 0; i < 3; i++)
					Projectile.NewProjectile(Player.GetSource_FromThis(), Player.MountedCenter, Main.rand.NextVector2CircularEdge(8f, 8f),
						ProjectileID.ConfettiGun, 0, 0f, Player.whoAmI);
				break;
			case LarpClass.Mage:
				Release(NPCID.Frog);
				break;
			default:
				Release(NPCID.Bunny);
				break;
		}
	}

	// The game's own way of letting a critter go, which also works on a server.
	private void Release(int critter) {
		NPC.ReleaseNPC((int)Player.Center.X, (int)Player.Bottom.Y, critter, 0, Player.whoAmI);
		Confetti(Player.Center);
	}

	private void LevelUp() {
		Say(Line("LevelUp"), Color.Gold);
		SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.5f }, Player.Center);
		Confetti(Player.Top);
	}

	private void Trip() {
		if (Player.velocity.Y != 0f) return;
		Say(Line("Trip"), Color.White);
		Player.velocity = new Vector2(Player.direction * 6f, -3.5f);
		SoundEngine.PlaySound(SoundID.Dig, Player.Center);
	}

	private void Relic() {
		Say(Line("Relic"), Color.Gold);
		Player.QuickSpawnItem(Player.GetSource_GiftOrReward(), Main.rand.Next(Relics));
	}

	private static void Confetti(Vector2 at) {
		for (int i = 0; i < 30; i++)
			Dust.NewDustPerfect(at, Main.rand.Next(DustID.Confetti, DustID.Confetti + 4),
				new Vector2(Main.rand.NextFloat(-4f, 4f), -Main.rand.NextFloat(2f, 7f)), 0, default, 1.3f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (LarpWorld.On && Class != LarpClass.None && target.life <= 0 && hush == 0 && Main.rand.NextBool(8)) {
			hush = 90;
			Say(Line("Kill." + Class));
		}
	}

	public override void OnHurt(Player.HurtInfo info) {
		if (LarpWorld.On && Player.whoAmI == Main.myPlayer && Class != LarpClass.None && Main.rand.NextBool(5)) Say(Line("Excuse"), Color.White);
	}

	public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource) {
		if (LarpWorld.On && !pvp && Class != LarpClass.None && Main.rand.NextBool(2))
			damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Wispbound.Larp.Death." + Class, Player.name));
		return true;
	}
}
