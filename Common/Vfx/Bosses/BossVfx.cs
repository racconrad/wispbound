using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Abyss;
using Wispbound.Content.NPCs.Boss;
using Wispbound.Content.NPCs.Dungeon.Keepers;
using Wispbound.Content.NPCs.Events;
using Wispbound.Content.NPCs.Jungle.Prism;
using Wispbound.Content.NPCs.Sky;

namespace Wispbound.Common.Vfx.Bosses;

internal static class BossVfx
{
	public static void OnIntro(NPC npc, Color color) {
		if (!Visible(npc)) return;
		BossIntroSystem.Start(npc, color);
		ImpactVfx.Drama(npc.Center, color, 0.8f);
		switch (npc.ModNPC) {
			case ElderWisp: BossVfxForestAbyss.ElderIntro(npc, color); break;
			case HollowSovereign: BossVfxForestAbyss.SovereignIntro(npc, color); break;
			case Alkonost: BossVfxSky.AlkonostIntro(npc, color); break;
			case Sirin: BossVfxSky.SirinIntro(npc, color); break;
			case Poludnitsa: BossVfxNoon.PoludnitsaIntro(npc, color); break;
			case RaijuBeast: BossVfxStorm.RaijuIntro(npc, color); break;
			case MirePrism: BossVfxMire.PrismIntro(npc, color); break;
			case Librarian: BossVfxKeepers.LibrarianIntro(npc, color); break;
			case ChainedCustodian: BossVfxKeepers.CustodianIntro(npc, color); break;
		}
	}

	public static void OnPhase(NPC npc, Color color) {
		if (!Visible(npc)) return;
		ImpactVfx.Drama(npc.Center, color, 1.1f);
		switch (npc.ModNPC) {
			case ElderWisp: BossVfxForestAbyss.ElderPhase(npc, color); break;
			case HollowSovereign: BossVfxForestAbyss.SovereignPhase(npc, color); break;
			case Alkonost: BossVfxSky.AlkonostPhase(npc, color); break;
			case Sirin: BossVfxSky.SirinPhase(npc, color); break;
			case Poludnitsa: BossVfxNoon.PoludnitsaPhase(npc, color); break;
			case RaijuBeast: BossVfxStorm.RaijuPhase(npc, color); break;
			case MirePrism: BossVfxMire.PrismPhase(npc, color); break;
			case Librarian: BossVfxKeepers.LibrarianPhase(npc, color); break;
			case ChainedCustodian: BossVfxKeepers.CustodianPhase(npc, color); break;
		}
	}

	public static void OnDeath(NPC npc, Color color) {
		if (!Visible(npc)) return;
		ImpactVfx.Drama(npc.Center, color, 1.6f);
		switch (npc.ModNPC) {
			case ElderWisp: BossVfxForestAbyss.ElderDeath(npc, color); break;
			case HollowSovereign: BossVfxForestAbyss.SovereignDeath(npc, color); break;
			case Alkonost: BossVfxSky.AlkonostDeath(npc, color); break;
			case Sirin: BossVfxSky.SirinDeath(npc, color); break;
			case Poludnitsa: BossVfxNoon.PoludnitsaDeath(npc, color); break;
			case RaijuBeast: BossVfxStorm.RaijuDeath(npc, color); break;
			case MirePrism: BossVfxMire.PrismDeath(npc, color); break;
			case Librarian: BossVfxKeepers.LibrarianDeath(npc, color); break;
			case ChainedCustodian: BossVfxKeepers.CustodianDeath(npc, color); break;
		}
	}

	public static void TickAttack(NPC npc, in VfxTrail trail, Color color, bool phase2) {
		if (!Visible(npc)) return;
		switch (npc.ModNPC) {
			case ElderWisp: BossVfxForestAbyss.ElderTick(npc, trail, color, phase2); break;
			case HollowSovereign: BossVfxForestAbyss.SovereignTick(npc, color, phase2); break;
			case Alkonost: BossVfxSky.AlkonostTick(npc, trail, color, phase2); break;
			case Sirin: BossVfxSky.SirinTick(npc, trail, color, phase2); break;
			case Poludnitsa: BossVfxNoon.PoludnitsaTick(npc, color, phase2); break;
			case RaijuBeast: BossVfxStorm.RaijuTick(npc, trail, color, phase2); break;
			case MirePrism: BossVfxMire.PrismTick(npc, color); break;
			case Librarian: BossVfxKeepers.LibrarianTick(npc, color); break;
			case ChainedCustodian: BossVfxKeepers.CustodianTick(npc, color); break;
		}
	}

	private static bool Visible(NPC npc) => !Main.dedServ && !npc.IsABestiaryIconDummy
		&& VfxArt.Visible(npc.Center, System.Math.Max(npc.width, npc.height) + 220f);
	public static void EmitEnemyTouch(NPC npc, VfxStyle style, Color color, bool death) {
		if (!Visible(npc)) return;
		Vector2 c = npc.Center;
		int count = death ? 6 : 2;
		switch (style) {
			case VfxStyle.Haunt:
				for (int i = 0; i < count; i++)
					new GlowParticle(c + Main.rand.NextVector2Circular(12f, 12f), new Vector2(Main.rand.NextFloat(-1.2f, 1.2f), -Main.rand.NextFloat(1f, 2.8f)), color, death ? 1f : 0.7f, 24, 0.94f, -0.03f).Emit();
				if (death) new RibbonParticle(c, new Vector2(Main.rand.NextFloat(-2f, 2f), -3f), color, 8f, 26, 0.08f).Emit();
				break;
			case VfxStyle.Spore:
				for (int i = 0; i < count; i++)
					new SmokeParticle(c + Main.rand.NextVector2Circular(10f, 10f), Main.rand.NextVector2Circular(2f, 1.6f) + new Vector2(0f, 0.4f), color, 0.6f, 1.4f, 28, 0.92f, 0.03f, additive: true).Emit();
				break;
			case VfxStyle.Shard:
				for (int i = 0; i < count; i++)
					new ShardParticle(c, Main.rand.NextVector2CircularEdge(3.5f, 3.5f), color, death ? 1.1f : 0.75f, 20).Emit();
				break;
			case VfxStyle.Static:
				for (int i = 0; i < count; i++)
					new SparkParticle(c, Main.rand.NextVector2CircularEdge(5.5f, 5.5f), color, death ? 1.1f : 0.8f, 14, 0.88f).Emit();
				break;
			case VfxStyle.Void:
				if (death) new RingParticle(c, color, 46f, 4f, 20, darkCore: true).Emit();
				for (int i = 0; i < count; i++) {
					Vector2 off = Main.rand.NextVector2CircularEdge(26f, 26f);
					new GlowParticle(c + off, -off * 0.1f, color, 0.85f, 18, 0.92f).Emit();
				}
				break;
		}
	}
}
