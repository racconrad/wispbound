namespace Wispbound.Common.Resonance
{
	/// <summary>Implemented by a ModItem or ModProjectile whose hits apply a Resonance mark.</summary>
	public interface IMarkSource
	{
		Mark Mark { get; }
	}
}
