using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Systems.Sky;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Sky;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Common.Commands;

// /vfxtest <name>: plays one sky effect, boss pattern or creature at the cursor without fighting the bosses.
// Boss hazards stay alive for a short preview and the player is immune meanwhile.
public class VfxTestCommand : ModCommand
{
	private const int PreviewTicks = 600;

	public override CommandType Type => CommandType.Chat;
	public override string Command => "vfxtest";
	public override string Usage => "/vfxtest <name|list>";
	public override string Description => Language.GetTextValue("Mods.Wispbound.Commands.VfxTestDescription");

	private static readonly Dictionary<string, Action<NPC, Player>> Tests = new() {
		["spiral"] = (n, p) => IriyPatterns.Spiral(n, true, 0f, 12),
		["spiral-moon"] = (n, p) => IriyPatterns.Spiral(n, false, 0f, 12),
		["halo"] = (n, p) => IriyPatterns.Halo(n, true),
		["halo-moon"] = (n, p) => IriyPatterns.Halo(n, false),
		["glissando"] = (n, p) => { for (int i = 0; i < 9; i++) { n.Center += new Vector2(40f, 0f); IriyPatterns.Glissando(n, i % 2 == 0 ? 1f : -1f); } },
		["afterimage"] = (n, p) => IriyPatterns.Afterimage(n, 1f),
		["slant"] = (n, p) => IriyPatterns.Slant(n, true, 1f),
		["slant-moon"] = (n, p) => IriyPatterns.Slant(n, false, -1f),
		["pinwheel"] = (n, p) => { for (int beat = 0; beat < 60; beat += 10) IriyPatterns.Pinwheel(n, true, beat, 1f); },
		["tears"] = (n, p) => { for (int i = -2; i <= 2; i++) { n.Center += new Vector2(i * 30f, 0f); IriyPatterns.Tear(n); } },
		["crescent"] = (n, p) => IriyPatterns.Crescent(n),
		["fan"] = (n, p) => IriyAttacks.Aimed(n, 0, 5, 5.6f),
		["wave"] = (n, p) => IriyAttacks.Wave(n, p.Center + new Vector2(0f, -240f), 0, 1),
		["wave-moon"] = (n, p) => IriyAttacks.Wave(n, p.Center + new Vector2(0f, 240f), 1, -1),
		["bells"] = (n, p) => IriyAttacks.Bells(n, p.Center, 1, 48),
		["eclipse"] = (n, p) => Eclipse(n),
		["echo"] = (n, p) => { for (int i = -1; i <= 1; i++) Spawn(n, p.Center + new Vector2(i * 110f, 0f), ModContent.ProjectileType<CantorEcho>(), Math.Abs(i) * 10f); },
		["ring"] = (n, p) => ResonanceVisualSystem.AddRing(n.Center, BossColors.Alkonost, 120f, pixel: true),
		["arc"] = (n, p) => ResonanceVisualSystem.AddArc(p.Center, n.Center, Resonance.Resonance.ColorFor(Mark.Static)),
		["release"] = (n, p) => IriyVfx.Release(n.Center, true),
		["release-moon"] = (n, p) => IriyVfx.Release(n.Center, false),
		["appear"] = (n, p) => PartVfx.Appear(n.Center, VfxStyle.Haunt, BossColors.Sirin),
		["vanish"] = (n, p) => PartVfx.Vanish(n.Center, VfxStyle.Static, BossColors.Alkonost),
		["cast"] = (n, p) => PartVfx.Cast(n.Center, n.Center - p.Center, VfxStyle.Static, BossColors.Alkonost),
		["gore"] = (n, p) => IriyGoreLoader.Scatter(n, true),
		["gore-moon"] = (n, p) => IriyGoreLoader.Scatter(n, false),
		["wispfire"] = (n, p) => { for (int i = 0; i < 12; i++) WispFlame.Emit(n.Center, Vector2.Zero, i % 3 == 0 ? BossColors.ElderViolet : BossColors.ElderTeal, 1.2f, 1, 10f); },
		["ghostfire"] = (n, p) => global::Wispbound.Common.Vfx.Weapons.GhostFire.Burst(n.Center),
		["innocent"] = (n, p) => SpawnNpc(n.Center + new Vector2(0f, -200f), ModContent.NPCType<global::Wispbound.Content.NPCs.Marble.Innocent.LastInnocent>()),
		["cantor"] = (n, p) => SpawnNpc(n.Center, ModContent.NPCType<SirinCantor>()),
		["acolyte"] = (n, p) => SpawnNpc(n.Center, ModContent.NPCType<AlkonostAcolyte>()),
		["acolyte-moon"] = (n, p) => SpawnNpc(n.Center, ModContent.NPCType<SirinAcolyte>()),
	};

	public override void Action(CommandCaller caller, string input, string[] args) {
		string name = args.Length > 0 ? args[0].ToLowerInvariant() : "list";
		if (!Tests.TryGetValue(name, out Action<NPC, Player> test)) {
			caller.Reply("/vfxtest " + string.Join(", ", Tests.Keys));
			return;
		}
		if (Main.netMode != NetmodeID.SinglePlayer || IriyEncounter.Living(true) != null || IriyEncounter.Living(false) != null) {
			caller.Reply("/vfxtest: single player only, and not during the Alkonost and Sirin fight.");
			return;
		}
		Player player = caller.Player;
		// The patterns read their singer's position and target; a bare NPC at the cursor stands in for her.
		NPC singer = new() { Center = Main.MouseWorld, target = player.whoAmI };
		IriyEncounter.StartPreview(player.Center, PreviewTicks);
		test(singer, player);
		caller.Reply("/vfxtest " + name, BossColors.Alkonost);
	}

	private static void Eclipse(NPC singer) {
		Spawn(singer, singer.Center, ModContent.ProjectileType<ChoirOrb>(), 0f);
		for (int i = 0; i < 6; i++)
			Projectile.NewProjectile(singer.GetSource_FromAI(), singer.Center, Vector2.Zero, ModContent.ProjectileType<ChoirSpirit>(),
				0, 0f, Main.myPlayer, 0f, i % 2, i * MathHelper.TwoPi / 6f);
	}

	private static void Spawn(NPC singer, Vector2 at, int type, float ai0) =>
		Projectile.NewProjectile(singer.GetSource_FromAI(), at, Vector2.Zero, type, 30, 0f, Main.myPlayer, ai0);

	private static void SpawnNpc(Vector2 at, int type) =>
		NPC.NewNPC(new Terraria.DataStructures.EntitySource_Misc("VfxTest"), (int)at.X, (int)at.Y, type);
}
