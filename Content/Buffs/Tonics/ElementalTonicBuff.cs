using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Buffs.Tonics
{
	public abstract class ElementalTonicBuff : ModBuff
	{
		protected abstract Mark Mark { get; }

		public override void Update(Player player, ref int buffIndex) =>
			player.GetModPlayer<ResonancePlayer>().tonicMark = Mark;
	}
}
