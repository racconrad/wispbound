namespace Wispbound.Common.Resonance
{
	// Append only. The first ten are biome shards (crafted), the last ten come from bosses and events.
	public enum ShardId : byte
	{
		Forest, Corruption, Crimson, Desert, Snow, Jungle, Ocean, Hallow, Underworld, Mushroom,
		Eye, Hive, Bone, Flesh, Bloom, Temple, Tide, BloodMoon, Eclipse, Lunar,
	}

	// The fourth slot: a shard boosts every reaction that uses its element.
	public static class ShardInfo
	{
		public const int Count = 20;

		private static readonly Mark[] Elements = {
			Mark.Spore, Mark.Void, Mark.Void, Mark.Haunt, Mark.Shard, Mark.Spore, Mark.Static, Mark.Shard, Mark.Haunt, Mark.Static,
			Mark.Void, Mark.Spore, Mark.Haunt, Mark.Void, Mark.Spore, Mark.Shard, Mark.Static, Mark.Haunt, Mark.Static, Mark.Shard,
		};

		public static Mark ElementOf(ShardId id) => Elements[(int)id];

		// 1 for biome shards, 2 for boss and event shards.
		public static int TierOf(ShardId id) => id <= ShardId.Mushroom ? 1 : 2;

		public static float DamageBonus(int tier) => tier == 2 ? 0.2f : 0.1f;

		public static int CooldownCut(int tier) => tier == 2 ? 8 : 0;

		public static string ItemName(ShardId id) => id + "Shard";
	}
}
