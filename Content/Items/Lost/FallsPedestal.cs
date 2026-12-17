using Wispbound.Common.Secrets;

namespace Wispbound.Content.Items.Lost;

// The waterfall hall's plinth: one drowned weapon, out of one for each class.
public class FallsPedestal : RelicPedestal
{
	public override string Texture => "Wispbound/Content/Items/Lost/RelicPedestal";

	protected override int[] Held => FallsWeapons.All;
}
