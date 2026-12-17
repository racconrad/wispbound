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

// What each of the seven gems does to a socketed weapon.
internal static class GemTraits
{
	public const int Count = 7;

	private static readonly int[] Gems = [ItemID.Amethyst, ItemID.Topaz, ItemID.Sapphire, ItemID.Emerald, ItemID.Ruby, ItemID.Diamond, ItemID.Amber];
	private static readonly int[] Staffs = [ItemID.AmethystStaff, ItemID.TopazStaff, ItemID.SapphireStaff, ItemID.EmeraldStaff, ItemID.RubyStaff, ItemID.DiamondStaff, ItemID.AmberStaff];
	private static readonly Mark[] Marks = [Mark.Void, Mark.Static, Mark.Shard, Mark.Spore, Mark.Haunt, Mark.Shard, Mark.Spore];
	private static readonly Color[] Colors = [new(180, 110, 255), new(255, 215, 70), new(110, 170, 255), new(90, 230, 130), new(255, 70, 80), new(235, 245, 255), new(255, 165, 50)];

	public static int GemOf(int itemType) => Array.IndexOf(Gems, itemType);

	public static int StaffOf(int itemType) => Array.IndexOf(Staffs, itemType);

	public static int ItemOf(int gem) => Gems[gem];

	public static Color ColorOf(int gem) => gem < 0 ? Color.White : Colors[gem];

	public static Mark MarkOf(int gem) => gem < 0 ? Mark.None : Marks[gem];

	// A hit by a bolt carrying `level` of one gem. Each extra level hits harder and comes round sooner; the Hard Mode staff adds a second trick to each gem.
	public static void Hit(Player player, IEntitySource source, NPC target, int gem, int level, int damage, DamageClass kind, bool hard = false) {
		ReworkPlayer arms = player.GetModPlayer<ReworkPlayer>();
		int strong = (int)(damage * (1f + 0.25f * (level - 1)));
		bool Nth(int nth, int extra = 0) => arms.Every(1 << 21 | extra << 4 | gem, Math.Max(1, nth - (level - 1)));
		void Fx(EffectKind effect, EffectTone tone, Vector2 at, Vector2 velocity, int amount) => ReworkEffect.Spawn(player, source, effect, tone, at, velocity, amount, kind);
		switch (gem) {
			case 0:
				if (Nth(2))
					for (int i = hard ? -1 : 0; i <= (hard ? 1 : 0); i++) Fx(EffectKind.Seeker, EffectTone.Violet, target.Center, new Vector2(i * 4f, -6f), strong * 2 / 3);
				break;
			case 1:
				if (hard) target.AddBuff(BuffID.Electrified, 180);
				if (Nth(3)) Fx(EffectKind.Orbit, EffectTone.Peel, target.Center, Vector2.Zero, hard ? strong / 2 : strong / 3);
				break;
			case 2:
				if (Nth(3)) Fx(EffectKind.Zone, EffectTone.Frost, target.Bottom, Vector2.Zero, strong / 2);
				if (hard && Nth(6, 1)) Fx(EffectKind.Nova, EffectTone.Frost, target.Center, Vector2.Zero, strong * 3 / 2);
				break;
			case 3:
				target.AddBuff(hard ? BuffID.Venom : BuffID.Poisoned, 180 * level);
				if (Nth(3)) Fx(EffectKind.Zone, EffectTone.Grave, target.Bottom, Vector2.Zero, strong / 2);
				if (Nth(hard ? 4 : 6, 2)) player.Heal(hard ? level * 2 : level);
				break;
			case 4:
				target.AddBuff(hard ? BuffID.OnFire3 : BuffID.OnFire, 180 * level);
				if (Nth(hard ? 3 : 4)) Fx(EffectKind.Nova, EffectTone.Blood, target.Center, Vector2.Zero, hard ? strong * 3 / 2 : strong);
				break;
			case 5:
				if (Nth(3))
					for (int side = -1; side <= 1; side += 2) Fx(EffectKind.Wave, EffectTone.Steel, target.Bottom, new Vector2(side * 9f, 0f), strong / 2);
				if (hard && Nth(6, 1)) Fx(EffectKind.Nova, EffectTone.Steel, target.Center, Vector2.Zero, strong * 2);
				break;
			default:
				target.AddBuff(BuffID.Ichor, (hard ? 180 : 120) * level);
				if (hard) target.AddBuff(BuffID.Oiled, 180 * level);
				if (hard && Nth(2))
					for (int side = -1; side <= 1; side += 2) Fx(EffectKind.Seeker, EffectTone.Peel, target.Center, new Vector2(side * 4.5f, -5f), strong * 2 / 3);
				else if (!hard && Nth(3))
					Fx(EffectKind.Zone, EffectTone.Peel, target.Bottom, Vector2.Zero, strong / 2);
				break;
		}
	}
}
