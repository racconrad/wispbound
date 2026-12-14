namespace Wispbound.Common.Vfx.Kit;

// The Oracle's effects, in the same five rows of six as the guardians':
// charge, ink drop, torn page (the Cast row), impact and underline stroke (the Ground row).
public sealed partial class VfxSheet
{
	public static readonly VfxSheet Oracle = new("FxOracle", 106, 102);
	public static readonly VfxSheet OracleEnding = new("OracleEnding", 160, 132);
}
