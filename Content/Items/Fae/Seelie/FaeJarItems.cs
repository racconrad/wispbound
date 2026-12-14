using Terraria.ModLoader;
using Wispbound.Content.NPCs.Fae.Seelie;

namespace Wispbound.Content.Items.Fae.Seelie;

public class FireflyFaeJar : FaeJarItemBase
{
	protected override SeelieKind Kind => SeelieKind.Firefly;
	protected override int CritterItemType => ModContent.ItemType<FireflyFaeItem>();
}

public class FrostFaeJar : FaeJarItemBase
{
	protected override SeelieKind Kind => SeelieKind.Frost;
	protected override int CritterItemType => ModContent.ItemType<FrostFaeItem>();
}

public class MirageFaeJar : FaeJarItemBase
{
	protected override SeelieKind Kind => SeelieKind.Mirage;
	protected override int CritterItemType => ModContent.ItemType<MirageFaeItem>();
}

public class KodamaJar : FaeJarItemBase
{
	protected override SeelieKind Kind => SeelieKind.Kodama;
	protected override int CritterItemType => ModContent.ItemType<KodamaItem>();
}

public class FoamFaeJar : FaeJarItemBase
{
	protected override SeelieKind Kind => SeelieKind.Foam;
	protected override int CritterItemType => ModContent.ItemType<FoamFaeItem>();
}

public class PrismFaeJar : FaeJarItemBase
{
	protected override SeelieKind Kind => SeelieKind.Prism;
	protected override int CritterItemType => ModContent.ItemType<PrismFaeItem>();
}

public class SporeFaeJar : FaeJarItemBase
{
	protected override SeelieKind Kind => SeelieKind.Spore;
	protected override int CritterItemType => ModContent.ItemType<SporeFaeItem>();
}

public class CloudFaeJar : FaeJarItemBase
{
	protected override SeelieKind Kind => SeelieKind.Cloud;
	protected override int CritterItemType => ModContent.ItemType<CloudFaeItem>();
}

public class QuartzFaeJar : FaeJarItemBase
{
	protected override SeelieKind Kind => SeelieKind.Quartz;
	protected override int CritterItemType => ModContent.ItemType<QuartzFaeItem>();
}
