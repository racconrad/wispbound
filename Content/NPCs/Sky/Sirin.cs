using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Systems.Sky;
using Wispbound.Content.Items.Sky;

namespace Wispbound.Content.NPCs.Sky;

[AutoloadBossHead]
public class Sirin : IriySister
{
	protected override bool Solar => false;
	protected override int Weapon => ModContent.ItemType<SirinDirgeBow>();
	protected override int Sister => ModContent.NPCType<Alkonost>();

	protected override void RunVerse() {
		int beat = IriyEncounter.Beat;
		if (beat == 0) BossAudio.Play(IriyEncounter.Attack switch {
			0 => BossAudio.SirinBell,
			3 => BossAudio.SirinBell with { Pitch = -0.25f },
			4 => BossAudio.SirinSong with { Pitch = -0.15f },
			5 => BossAudio.SirinSong with { Pitch = 0.12f },
			_ => BossAudio.SirinSong with { Pitch = IriyEncounter.Attack == 1 ? -0.22f : 0.08f },
		}, NPC.Center);
		if (beat is 48 or 118) IriyVfx.Release(NPC.Center, false);
		if (Main.netMode != NetmodeID.MultiplayerClient) IriySongs.Sing(NPC, false);
	}
}
