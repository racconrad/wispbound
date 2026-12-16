using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Reworks;

// What the reworked weapons remember about their wielder.
public class ReworkPlayer : ModPlayer
{
	private const int Parry = 20;

	private Dictionary<int, int> counts;
	private uint stabbed, cast;
	internal int Pressure;
	internal bool Riposte;

	public override void Initialize() => counts = new Dictionary<int, int>();

	// True on every nth call for the same key.
	internal bool Every(int key, int nth) {
		counts.TryGetValue(key, out int count);
		counts[key] = ++count % nth;
		return count % nth == 0;
	}

	internal void Stabbed() => stabbed = Main.GameUpdateCount;

	// Casts in a row build the sceptre's pressure; a pause lets it out.
	internal float Pump() {
		Pressure = Main.GameUpdateCount - cast <= 60 ? System.Math.Min(20, Pressure + 1) : 0;
		cast = Main.GameUpdateCount;
		return Pressure / 20f;
	}

	// A blow that lands just after a stab is turned: half damage, and the next stab answers twice as hard.
	public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers) {
		if (!ReworkRules.IsShortsword(Player.HeldItem) || !ReworkRules.On(Player.HeldItem.type) || Main.GameUpdateCount - stabbed > Parry) return;
		modifiers.FinalDamage *= 0.5f;
		Riposte = true;
		SoundEngine.PlaySound(SoundID.Item150 with { Pitch = 0.5f }, Player.Center);
		new RingParticle(Player.MountedCenter, Color.White, 8f, 60f, 16).Emit();
	}
}
