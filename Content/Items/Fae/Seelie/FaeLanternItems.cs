using Terraria.ModLoader;
using Wispbound.Content.NPCs.Fae.Seelie;

namespace Wispbound.Content.Items.Fae.Seelie;

public class FireflyFaeLantern : FaeLanternItemBase
{
	protected override SeelieKind Kind => SeelieKind.Firefly;
	protected override int CritterItemType => ModContent.ItemType<FireflyFaeItem>();
}

public class FrostFaeLantern : FaeLanternItemBase
{
	protected override SeelieKind Kind => SeelieKind.Frost;
	protected override int CritterItemType => ModContent.ItemType<FrostFaeItem>();
}

public class MirageFaeLantern : FaeLanternItemBase
{
	protected override SeelieKind Kind => SeelieKind.Mirage;
	protected override int CritterItemType => ModContent.ItemType<MirageFaeItem>();
}

public class KodamaLantern : FaeLanternItemBase
{
	protected override SeelieKind Kind => SeelieKind.Kodama;
	protected override int CritterItemType => ModContent.ItemType<KodamaItem>();
}

public class FoamFaeLantern : FaeLanternItemBase
{
	protected override SeelieKind Kind => SeelieKind.Foam;
	protected override int CritterItemType => ModContent.ItemType<FoamFaeItem>();
}

public class PrismFaeLantern : FaeLanternItemBase
{
	protected override SeelieKind Kind => SeelieKind.Prism;
	protected override int CritterItemType => ModContent.ItemType<PrismFaeItem>();
}

public class SporeFaeLantern : FaeLanternItemBase
{
	protected override SeelieKind Kind => SeelieKind.Spore;
	protected override int CritterItemType => ModContent.ItemType<SporeFaeItem>();
}

public class CloudFaeLantern : FaeLanternItemBase
{
	protected override SeelieKind Kind => SeelieKind.Cloud;
	protected override int CritterItemType => ModContent.ItemType<CloudFaeItem>();
}

public class QuartzFaeLantern : FaeLanternItemBase
{
	protected override SeelieKind Kind => SeelieKind.Quartz;
	protected override int CritterItemType => ModContent.ItemType<QuartzFaeItem>();
}
