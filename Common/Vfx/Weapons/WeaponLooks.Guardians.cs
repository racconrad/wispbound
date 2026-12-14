using S = Wispbound.Common.Vfx.Kit.VfxTrails.TrailShape;

namespace Wispbound.Common.Vfx.Weapons;

internal static partial class WeaponLooks
{
	private static void AddGuardians() {
		Add("BreezeStaff", 0xa8f078, 0x34b44c, Cast.Gather, Mote.Ribbon, Hit.Bloom, S.Taper, 5f, "LeafDart");
		Add("TideStaff", 0xe4faff, 0x2478e8, Cast.Halo, Mote.Bubble, Hit.Cloud, S.Taper, 0f, "TideBubble");
		Add("OasisStaff", 0xffe070, 0xf0661c, Cast.Fan, Mote.Glow, Hit.Rise, S.Plume, 5f, "SeekingEmber");
		Add("BrambleBow", 0x8ce870, 0x785a28, Cast.Stab, Mote.Shard, Hit.Splash, S.Taper, 4f, "ThornSeed", "BramblePatch");
		Add("SurgeBlade", 0x6cc8ff, 0x1c52b8, Cast.Arc, Mote.Bubble, Hit.Fork, S.Plume, 0f, "SurgeSerpent");
		Add("DevilLash", 0xffb430, 0xb83c14, Cast.Twin, Mote.Smoke, Hit.Pillar, S.Taper, 0f, "DevilLashWhip", "LashDevil");
		Add("TrinityStaff", 0xf4ecff, 0x8c6ce8, Cast.Orbit, Mote.Glow, Hit.Bloom, S.Taper, 0f, "TrinityWisp", "TrinityBurst");
		Add("BlessedBreezeStaff", 0xfff0b0, 0x34b44c, Cast.Sigil, Mote.Ribbon, Hit.Ring, S.Plume, 6f);
		Add("BlessedTideStaff", 0xfff0b0, 0x2478e8, Cast.Column, Mote.Bubble, Hit.Ring, S.Taper, 5f);
		Add("BlessedOasisStaff", 0xfff0b0, 0xf0661c, Cast.Flash, Mote.Glow, Hit.Burst, S.Plume, 6f);
		Add("BlessedBrambleBow", 0xfff0b0, 0x8ce870, Cast.Fan, Mote.Shard, Hit.Fall, S.Blade, 5f);
		Add("BlessedSurgeBlade", 0xfff0b0, 0x1c52b8, Cast.Cleave, Mote.Bubble, Hit.Cross, S.Blade, 7f);
		Add("BlessedDevilLash", 0xfff0b0, 0xb83c14, Cast.Twin, Mote.Spark, Hit.Rise, S.Collapse, 0f);
		Add("BlessedTrinityStaff", 0xfff0b0, 0x8c6ce8, Cast.Sigil, Mote.Glow, Hit.Pillar, S.Collapse, 0f);
		Add("ElementalBlaster", 0xfff4d0, 0xd89040, Cast.Flash, Mote.Shard, Hit.Cross, S.Bolt, 0f);
	}
}
