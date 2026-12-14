using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Items.Materials.Guardians;

public class StormCore : GuardianWill
{
	protected override GuardianElement Element => GuardianElement.Storm;
}

public class WillOWispCore : GuardianWill
{
	protected override GuardianElement Element => GuardianElement.Wisp;
}

public class CrystalCore : GuardianWill
{
	protected override GuardianElement Element => GuardianElement.Crystal;
}
