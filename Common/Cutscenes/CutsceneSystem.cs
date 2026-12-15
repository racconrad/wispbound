using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Cutscenes.Shows;
using Wispbound.Common.Net;

namespace Wispbound.Common.Cutscenes;

internal enum Scene : byte { Flesh, Rite, Arrive, Fall }

/// <summary>Plays the summoning scenes on every screen.</summary>
public class CutsceneSystem : ModSystem
{
	private static readonly List<CutsceneShow> shows = new();
	private static readonly Color Dread = new(70, 130, 135);

	internal static void Play(Scene scene, Vector2 at, int pillar = 0) {
		if (Main.netMode == NetmodeID.Server) {
			ModPacket packet = Packets.Begin(PacketType.Cutscene);
			packet.Write((byte)scene);
			packet.WriteVector2(at);
			packet.Write((byte)pillar);
			packet.Send();
			return;
		}
		CutsceneShow show = scene switch {
			Scene.Flesh => new FleshShow(),
			Scene.Rite => new RiteShow(),
			Scene.Arrive => new ArriveShow(pillar),
			_ => new FallShow(pillar),
		};
		show.At = at;
		shows.Add(show);
	}

	internal static void Read(BinaryReader reader) => Play((Scene)reader.ReadByte(), reader.ReadVector2(), reader.ReadByte());

	public override void OnWorldUnload() => shows.Clear();

	public override void PostUpdateEverything() {
		if (Main.dedServ) return;
		// The countdown is the game's own and every client has it, so the omen needs no message.
		if (OmenShow.Due && !shows.Exists(s => s is OmenShow)) shows.Add(new OmenShow());
		for (int i = shows.Count - 1; i >= 0; i--) {
			shows[i].Update();
			shows[i].Age++;
			if (shows[i].Done) shows.RemoveAt(i);
		}
	}

	public override void PostDrawTiles() {
		if (shows.Count == 0) return;
		SpriteBatch batch = Main.spriteBatch;
		batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None,
			Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		foreach (CutsceneShow show in shows) show.Draw(batch);
		batch.End();
	}

	public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
		float depth = OmenShow.Depth;
		if (depth <= 0f) return;
		tileColor = Color.Lerp(tileColor, tileColor.MultiplyRGB(Dread), depth);
		backgroundColor = Color.Lerp(backgroundColor, backgroundColor.MultiplyRGB(Dread), depth);
	}
}
