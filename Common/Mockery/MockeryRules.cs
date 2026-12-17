namespace Wispbound.Common.Mockery;

internal static class MockeryRules
{
	// Any death at all, and a wish that brought nothing.
	public const int Anywhere = 10000, WellOdds = 20;

	// One in this many deaths gets laughed at. The Dungeon Guardian is certain the first time; the shameful deaths
	// come before the merely costly ones.
	public static int Odds(bool earlySlime, bool moonLord, bool platinum, bool eventOn, bool guardian, bool firstGuardian) =>
		guardian ? firstGuardian ? 1 : 10 : earlySlime || moonLord ? 10 : platinum || eventOn ? 50 : Anywhere;
}
