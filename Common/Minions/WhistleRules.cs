using System;

namespace Wispbound.Common.Minions;

internal enum Command { Strike, Hold, Focus, Spread, Recall }

internal static class WhistleRules
{
	public static Command Next(Command command) => (Command)(((int)command + 1) % Enum.GetValues<Command>().Length);

	// Where the minion in this place of the line stands when spread out, from its owner.
	public static (float X, float Y) Spread(int place) {
		float angle = place * 2.39996f, radius = 130f + place % 3 * 50f;
		return (MathF.Cos(angle) * radius, MathF.Sin(angle) * radius * 0.6f);
	}
}
