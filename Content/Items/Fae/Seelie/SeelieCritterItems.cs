using Terraria.ModLoader;
using Wispbound.Content.NPCs.Fae.Seelie;

namespace Wispbound.Content.Items.Fae.Seelie;

public class FireflyFaeItem : SeelieCritterItemBase
{
	protected override SeelieKind Kind => SeelieKind.Firefly;
	protected override int NpcType => ModContent.NPCType<FireflyFae>();
}

public class FrostFaeItem : SeelieCritterItemBase
{
	protected override SeelieKind Kind => SeelieKind.Frost;
	protected override int NpcType => ModContent.NPCType<FrostFae>();
}

public class MirageFaeItem : SeelieCritterItemBase
{
	protected override SeelieKind Kind => SeelieKind.Mirage;
	protected override int NpcType => ModContent.NPCType<MirageFae>();
}

public class KodamaItem : SeelieCritterItemBase
{
	protected override SeelieKind Kind => SeelieKind.Kodama;
	protected override int NpcType => ModContent.NPCType<Kodama>();
}

public class FoamFaeItem : SeelieCritterItemBase
{
	protected override SeelieKind Kind => SeelieKind.Foam;
	protected override int NpcType => ModContent.NPCType<FoamFae>();
}

public class PrismFaeItem : SeelieCritterItemBase
{
	protected override SeelieKind Kind => SeelieKind.Prism;
	protected override int NpcType => ModContent.NPCType<PrismFae>();
}

public class SporeFaeItem : SeelieCritterItemBase
{
	protected override SeelieKind Kind => SeelieKind.Spore;
	protected override int NpcType => ModContent.NPCType<SporeFae>();
}

public class CloudFaeItem : SeelieCritterItemBase
{
	protected override SeelieKind Kind => SeelieKind.Cloud;
	protected override int NpcType => ModContent.NPCType<CloudFae>();
}

public class QuartzFaeItem : SeelieCritterItemBase
{
	protected override SeelieKind Kind => SeelieKind.Quartz;
	protected override int NpcType => ModContent.NPCType<QuartzFae>();
}
