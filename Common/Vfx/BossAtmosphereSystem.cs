using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Abyss;
using Wispbound.Content.NPCs.Boss;
using Wispbound.Content.NPCs.Events;
using Wispbound.Content.NPCs.Sky;

namespace Wispbound.Common.Vfx;

// Drives themed vanilla Filters.Scene screen filters and sky tints per active boss, always cleaned up on exit.
public sealed class BossAtmosphereSystem : ModSystem
{
	private const float MaxRangeSq = 2600f * 2600f;

	private string ownedFilter;
	private Color skyTint;
	private float skyTintStrength;

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override void OnWorldUnload() => ClearAll();

	public override void Unload() => ClearAll();

	public override void PostUpdateEverything() {
		if (Main.gameMenu || !Main.LocalPlayer.active) {
			ClearAll();
			return;
		}

		NPC boss = FindClosestBoss(Main.LocalPlayer.Center);
		if (boss == null) {
			ClearAll();
			return;
		}

		bool phase2 = boss.ModNPC switch {
			ElderWisp or HollowSovereign => boss.ai[0] == 1f,
			Alkonost or Sirin => boss.ai[0] >= 1f,
			_ => boss.life < boss.lifeMax * 0.5f,
		};

		(string filterKey, float intensity, Color tint, float tintWeight) = ProfileFor(boss, phase2);
		UpdateFilter(Config.Effects.Filters ? filterKey : null, boss.Center, intensity);
		skyTint = tint;
		skyTintStrength = MathHelper.Lerp(skyTintStrength, tintWeight, 0.08f);
	}

	public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
		if (skyTintStrength <= 0.01f) return;
		tileColor = Color.Lerp(tileColor, skyTint, skyTintStrength * 0.45f);
		backgroundColor = Color.Lerp(backgroundColor, skyTint, skyTintStrength * 0.65f);
	}

	private static (string key, float intensity, Color tint, float weight) ProfileFor(NPC boss, bool p2) => boss.ModNPC switch {
		Poludnitsa => ("HeatDistortion", p2 ? 6f : 4.2f, new Color(255, 224, 155), p2 ? 0.52f : 0.36f),
		// No screen filter: vanilla "Graveyard" reads an image we never give it and drew a column of stray glyphs.
		ElderWisp => (null, 0f, new Color(55, 95, 125), p2 ? 0.35f : 0.25f),
		HollowSovereign => ("MonolithNebula", p2 ? 0.52f : 0.36f, new Color(14, 38, 68), p2 ? 0.62f : 0.45f),
		Alkonost => ("MonolithSolar", p2 ? 0.32f : 0.22f, new Color(255, 228, 165), p2 ? 0.42f : 0.28f),
		Sirin => ("MonolithStardust", p2 ? 0.42f : 0.28f, new Color(102, 112, 205), p2 ? 0.48f : 0.32f),
		RaijuBeast => ("MonolithVortex", p2 ? 0.42f : 0.28f, new Color(88, 128, 162), p2 ? 0.45f : 0.3f),
		ReedBailiff => ("WaterDistortion", p2 ? 0.65f : 0.45f, new Color(110, 162, 112), p2 ? 0.42f : 0.28f),
		HuntMaster => ("Blizzard", p2 ? 0.36f : 0.24f, new Color(92, 152, 188), p2 ? 0.5f : 0.34f),
		_ => (null, 0f, Color.White, 0f),
	};

	private static NPC FindClosestBoss(Vector2 playerCenter) {
		NPC best = null;
		float bestSq = MaxRangeSq;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.ModNPC is not (ElderWisp or HollowSovereign or Alkonost or Sirin or EventChampion))
				continue;
			float d = Vector2.DistanceSquared(npc.Center, playerCenter);
			if (d < bestSq) {
				bestSq = d;
				best = npc;
			}
		}
		return best;
	}

	private void UpdateFilter(string key, Vector2 focus, float intensity) {
		if (ownedFilter != null && ownedFilter != key)
			ReleaseOwnedFilter();

		if (key == null) return;
		Filter filter = Filters.Scene[key];
		if (filter == null) return;

		if (!filter.IsActive()) {
			Filters.Scene.Activate(key, focus);
			ownedFilter = key;
		}
		if (ownedFilter != key) return;

		var shader = filter.GetShader();
		shader.UseTargetPosition(focus);
		if (key == "Graveyard") shader.UseProgress(intensity).UseIntensity(1.1f);
		else if (key is "HeatDistortion" or "WaterDistortion" or "Blizzard") shader.UseIntensity(intensity);
		else shader.UseOpacity(intensity);
	}

	private void ReleaseOwnedFilter() {
		if (ownedFilter == null) return;
		Filter filter = Filters.Scene[ownedFilter];
		if (filter != null && filter.IsActive())
			Filters.Scene.Deactivate(ownedFilter);
		ownedFilter = null;
	}

	private void ClearAll() {
		ReleaseOwnedFilter();
		skyTintStrength = 0f;
	}
}
