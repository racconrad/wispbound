using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Swords;

// Where the blade was on the last ticks of this swing, relative to its wielder.
public class SwordTrailPlayer : ModPlayer
{
	internal const int Size = 8;

	private readonly (Vector2 Offset, float Rotation)[] poses = new (Vector2, float)[Size];
	private int newest, previous;

	internal int Count { get; private set; }

	// 0 is this tick.
	internal (Vector2 Offset, float Rotation) Pose(int age) => poses[(newest - age + Size) % Size];

	public override void PostUpdate() {
		int left = Player.itemAnimation;
		// The count going up means a new swing: its trail must not join the last one.
		if (left == 0 || left > previous) Count = 0;
		previous = left;
		if (Main.dedServ || left == 0 || !SwordRules.IsSword(Player.HeldItem)) return;
		newest = (newest + 1) % Size;
		poses[newest] = (Player.itemLocation - Player.MountedCenter, Player.itemRotation);
		if (Count < Size) Count++;
	}
}
