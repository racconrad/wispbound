using Terraria.ModLoader;
using Wispbound.Content.Buffs.Fae;
using Wispbound.Content.Items.Fae.Seelie;

namespace Wispbound.Content.NPCs.Fae.Seelie;

public class FireflyFae : SeelieFaeBase
{
	protected override SeelieKind Kind => SeelieKind.Firefly;
	protected override int BuffType => ModContent.BuffType<FireflyFaeBuff>();
	protected override int CaughtItemType => ModContent.ItemType<FireflyFaeItem>();
}

public class FrostFae : SeelieFaeBase
{
	protected override SeelieKind Kind => SeelieKind.Frost;
	protected override int BuffType => ModContent.BuffType<FrostFaeBuff>();
	protected override int CaughtItemType => ModContent.ItemType<FrostFaeItem>();
}

public class MirageFae : SeelieFaeBase
{
	protected override SeelieKind Kind => SeelieKind.Mirage;
	protected override int BuffType => ModContent.BuffType<MirageFaeBuff>();
	protected override int CaughtItemType => ModContent.ItemType<MirageFaeItem>();
}

public class Kodama : SeelieFaeBase
{
	protected override SeelieKind Kind => SeelieKind.Kodama;
	protected override int BuffType => ModContent.BuffType<KodamaBuff>();
	protected override int CaughtItemType => ModContent.ItemType<KodamaItem>();
}

public class FoamFae : SeelieFaeBase
{
	protected override SeelieKind Kind => SeelieKind.Foam;
	protected override int BuffType => ModContent.BuffType<FoamFaeBuff>();
	protected override int CaughtItemType => ModContent.ItemType<FoamFaeItem>();
}

public class PrismFae : SeelieFaeBase
{
	protected override SeelieKind Kind => SeelieKind.Prism;
	protected override int BuffType => ModContent.BuffType<PrismFaeBuff>();
	protected override int CaughtItemType => ModContent.ItemType<PrismFaeItem>();
}

public class SporeFae : SeelieFaeBase
{
	protected override SeelieKind Kind => SeelieKind.Spore;
	protected override int BuffType => ModContent.BuffType<SporeFaeBuff>();
	protected override int CaughtItemType => ModContent.ItemType<SporeFaeItem>();
}

public class CloudFae : SeelieFaeBase
{
	protected override SeelieKind Kind => SeelieKind.Cloud;
	protected override int BuffType => ModContent.BuffType<CloudFaeBuff>();
	protected override int CaughtItemType => ModContent.ItemType<CloudFaeItem>();
}

public class QuartzFae : SeelieFaeBase
{
	protected override SeelieKind Kind => SeelieKind.Quartz;
	protected override int BuffType => ModContent.BuffType<QuartzFaeBuff>();
	protected override int CaughtItemType => ModContent.ItemType<QuartzFaeItem>();
}
