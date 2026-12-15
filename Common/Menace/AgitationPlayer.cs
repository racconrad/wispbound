using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Net;

namespace Wispbound.Common.Menace;

/// <summary>Each player's agitation. The server keeps the score; the player's own game only feels it.</summary>
public class AgitationPlayer : ModPlayer
{
	private readonly HashSet<int> opened = new();
	private float value, told;
	private int sent;

	// Read once a frame: the game recounts townsfolk while NPCs update, so a live read can fall short.
	internal bool Sheltered { get; private set; }

	internal float Value => Menace.On ? value : 0f;

	internal void Stir(float amount) => value = Agitation.Add(value, amount);

	public override void OnEnterWorld() => (value, told, sent) = (0f, 0f, 0);

	public override void PostUpdate() {
		Sheltered = Player.townNPCs >= 3f;
		if (Main.netMode != NetmodeID.MultiplayerClient && Menace.On) Count();
		if (Player.whoAmI == Main.myPlayer && !Main.dedServ) Feel();
	}

	private void Count() {
		// Each chest stirs things once.
		if (Player.chest >= 0 && opened.Add(Player.chest)) Stir(Agitation.Chest);
		if (Main.GameUpdateCount % 60 != 0) return;
		Stir(-(Sheltered ? Agitation.Resting : Agitation.Cooling));
		Send();
	}

	public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource) {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		value = Agitation.Death(value);
		Send();
	}

	private void Send() {
		if (Main.netMode != NetmodeID.Server || (int)value == sent) return;
		sent = (int)value;
		ModPacket packet = Packets.Begin(PacketType.Agitation);
		packet.Write((byte)sent);
		packet.Send(Player.whoAmI);
	}

	internal static void Read(BinaryReader reader) => Main.LocalPlayer.GetModPlayer<AgitationPlayer>().value = reader.ReadByte();

	// No meter: the sky, the far sounds and a line of text say it.
	private void Feel() {
		foreach (float mark in new[] { 40f, 75f })
			if (told < mark && value >= mark)
				Main.NewText(Language.GetTextValue("Mods.Wispbound.Menace.Stirred" + (int)mark), 220, 120, 120);
		// A little hysteresis, so hovering on a mark does not repeat its line.
		if (value > told || value < told - 10f) told = value;
		if (Value >= 40f && Main.rand.NextBool((int)(2400 - value * 14f)))
			SoundEngine.PlaySound(SoundID.Zombie105 with { Volume = 0.35f, Pitch = -0.6f },
				Player.Center + Main.rand.NextVector2CircularEdge(600f, 400f));
	}
}
