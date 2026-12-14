using System;
using Terraria;

namespace Wispbound.Common.Systems.Temple;

internal sealed partial class TempleMaze
{
	private enum Outline { Ziggurat, TwinTowers, GreatSpire }

	private Outline outline;
	// How often the walk goes on from its last cell, and how often it prefers to go sideways.
	private float persistence, sideways;

	// Drawn anew in every world, so no two temples are walked the same way.
	private void ChooseLayout() {
		outline = (Outline)WorldGen.genRand.Next(3);
		persistence = new[] { 0.9f, 0.7f, 0.45f }[WorldGen.genRand.Next(3)];
		sideways = new[] { 0.75f, 0.5f, 0.25f }[WorldGen.genRand.Next(3)];
	}

	private bool InOutline(int column, int row) {
		int middle = Columns / 2, off = Math.Abs(column - middle), up = Rows - 1 - row;
		if (TempleSanctum.Shelters(this, column, row))
			return true;
		return outline switch {
			Outline.Ziggurat => off <= Math.Max(3, middle - up / 3 * 3 / 2),
			Outline.TwinTowers => off <= middle - up / 3 && (row >= Rows / 4 || off >= 3),
			_ => off <= Math.Max(3, middle - up / 4 * 3),
		};
	}
}
