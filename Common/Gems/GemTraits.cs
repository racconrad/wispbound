using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Reworks;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Reworks;

namespace Wispbound.Common.Gems;

// What each of the six gems does to a staff's bolt. A vanilla gem staff carries one gem's trait; the gem staff carries up to three.
internal static class GemTraits
{
	public const int Count = 6;

	private static readonly int[] Gems = [ItemID.Amethyst, ItemID.Topaz, ItemID.Sapphire, ItemID.Emerald, ItemID.Ruby, ItemID.Diamond];
	private static readonly int[] Staffs = [ItemID.AmethystStaff, ItemID.TopazStaff, ItemID.SapphireStaff, ItemID.EmeraldStaff, ItemID.RubyStaff, ItemID.DiamondStaff];
	private static readonly Mark[] Marks = [Mark.Void, Mark.Static, Mark.Shard, Mark.Spore, Mark.Haunt, Mark.Shard];
	private static readonly Color[] Colors = [new(180, 110, 255), new(255, 215, 70), new(110, 170, 255), new(90, 230, 130), new(255, 70, 80), new(235, 245, 255)];

	public static int GemOf(int itemType) => Array.IndexOf(Gems, itemType);

	public static int StaffOf(int itemType) => Array.IndexOf(Staffs, itemType);

	public static int ItemOf(int gem) => Gems[gem];

	public static Color ColorOf(int gem) => gem < 0 ? Color.White : Colors[gem];

	public static Mark MarkOf(int gem) => gem < 0 ? Mark.None : Marks[gem];

	// A hit by a bolt carrying `level` of one gem. Each extra level hits harder and comes round sooner.
	public static void Hit(Player player, IEntitySource source, NPC target, int gem, int level, int damage, DamageClass kind) {
		ReworkPlayer arms = player.GetModPlayer<ReworkPlayer>();
		int strong = (int)(damage * (1f + 0.25f * (level - 1)));
		bool Nth(int nth) => arms.Every(1 << 21 | gem, Math.Max(1, nth - (level - 1)));
		void Fx(EffectKind effect, EffectTone tone, Vector2 at, Vector2 velocity, int amount) => ReworkEffect.Spawn(player, source, effect, tone, at, velocity, amount, kind);
		switch (gem) {
			case 0:
				if (Nth(2)) Fx(EffectKind.Seeker, EffectTone.Violet, target.Center, -Vector2.UnitY * 6f, strong * 2 / 3);
				break;
			case 1:
				if (Nth(3)) Fx(EffectKind.Orbit, EffectTone.Peel, target.Center, Vector2.Zero, strong / 3);
				break;
			case 2:
				if (Nth(3)) Fx(EffectKind.Zone, EffectTone.Frost, target.Bottom, Vector2.Zero, strong / 2);
				break;
			case 3:
				target.AddBuff(BuffID.Poisoned, 180 * level);
				if (Nth(3)) Fx(EffectKind.Zone, EffectTone.Grave, target.Bottom, Vector2.Zero, strong / 2);
				if (Nth(6)) player.Heal(level);
				break;
			case 4:
				target.AddBuff(BuffID.OnFire, 180 * level);
				if (Nth(4)) Fx(EffectKind.Nova, EffectTone.Blood, target.Center, Vector2.Zero, strong);
				break;
			default:
				if (Nth(3))
					for (int side = -1; side <= 1; side += 2) Fx(EffectKind.Wave, EffectTone.Steel, target.Bottom, new Vector2(side * 9f, 0f), strong / 2);
				break;
		}
	}
}
