namespace Wispbound.Common.Resonance
{
	public enum Mark : byte
	{
		None = 0,
		Haunt = 1,
		Spore = 2,
		Shard = 3,
		Static = 4,
		Void = 5,
	}

	public enum HitClass : byte
	{
		None = 0,
		Melee = 1,
		Ranged = 2,
		Magic = 3,
		Summon = 4,
	}

	public struct ResonanceHit
	{
		public Mark Mark;
		public HitClass HitClass;
		public int Owner;
		public int Damage;
		public bool IsCrit;
		public bool IsWhip;
		public bool IsMinion;
		public bool IsCloseMelee;
		public int ItemType;
	}
}
