using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Content.NPCs.Events;

public partial class Poludnitsa
{
	private void ThrowSickle(Player target) {
		NPC.velocity *= 0.85f;
		Face(target.Center.X);
		if (Timer < SickleWindup) {
			if (Timer == 0)
				BossAudio.Play(BossAudio.PoludnitsaShimmer with { Pitch = 0.1f }, NPC.Center);
			PartVfx.Charge(NPC.Center + new Vector2(NPC.direction * 22f, -6f), VfxStyle.Shard, BossColors.Alkonost, Timer / (float)SickleWindup, 60f);
			return;
		}
		if (Timer == SickleWindup) {
			BossAudio.Play(BossAudio.PoludnitsaSickle, NPC.Center);
			PartVfx.Cast(NPC.Center, Vector2.UnitX * NPC.direction, VfxStyle.Shard, BossColors.Alkonost, 1.3f);
			Fire(ModContent.ProjectileType<NoonSickle>(), NPC.Center, Vector2.Zero, 13, NPC.direction, 1f);
			if (SecondPhase)
				Fire(ModContent.ProjectileType<NoonSickle>(), NPC.Center, Vector2.Zero, 13, NPC.direction, -1f);
		}
		if (Timer >= SickleWindup + 85)
			Enter(Step);
	}

	private void CastMirage(Player target) {
		NPC.velocity *= 0.85f;
		Face(target.Center.X);
		if (Timer == 0) {
			BossAudio.Play(BossAudio.PoludnitsaShimmer, NPC.Center);
			if (Server) {
				int count = SecondPhase ? 4 : 3;
				float spacing = 225f;
				float startX = target.Center.X - (count - 1) * spacing * 0.5f;
				for (int i = 0; i < count; i++) {
					float x = startX + i * spacing;
					Vector2 floor = EventWorld.Ground(x, target.Center.Y - 120f);
					Fire(ModContent.ProjectileType<MirageFlare>(), floor, Vector2.Zero, 12, 48f + i * 16f);
				}
			}
		}
		if (Timer >= 125)
			Enter(Step);
	}

	private void Ask() {
		NPC.velocity *= 0.85f;
		// Damage is judged by each client for its own player, as vanilla does for contact hits.
		if (!Main.dedServ) {
			Player me = Main.LocalPlayer;
			bool near = !me.dead && NPC.Distance(me.Center) <= RiddleRange;
			if (Timer == 0 && near) {
				BossAudio.Play(BossAudio.PoludnitsaRiddle with { Pitch = reverseRiddle ? 0.2f : 0f }, me.Center);
				string key = reverseRiddle ? "Mods.Wispbound.Events.PoludnitsaHour.KeepMoving"
					: "Mods.Wispbound.Events.PoludnitsaHour.BeStill";
				Color text = reverseRiddle ? new Color(255, 115, 95) : new Color(255, 215, 90);
				CombatText.NewText(me.getRect(), text, Language.GetTextValue(key), true);
			}
			bool failed = reverseRiddle ? Math.Abs(me.velocity.X) < 1.5f : Math.Abs(me.velocity.X) > 1f;
			if (near && Timer >= AskTicks && Timer < AskTicks + GazeTicks && failed)
				me.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), (int)(NPC.damage * 1.5f), me.Center.X < NPC.Center.X ? -1 : 1);
		}
		if (Timer >= AskTicks + GazeTicks + 20)
			Enter(Step);
	}
}
