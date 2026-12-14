using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Guardians;

// One gore per torn fragment of her body and phase.
[Autoload(false)]
public class ThresholdGore(string name) : ModGore
{
	public override string Name => name;
	public override string Texture => "Wispbound/Content/NPCs/Guardians/Gores/" + name;
}

public class ThresholdGoreLoader : ILoadable
{
	public const int Pieces = 7;

	public void Load(Mod mod) {
		for (int piece = 0; piece < Pieces; piece++)
			for (int phase = 1; phase <= 2; phase++)
				mod.AddContent(new ThresholdGore($"Phase{phase}Piece{piece}"));
	}

	public void Unload() { }
}

public partial class ThresholdGuardian
{
	// Changing phase tears a few pieces off her; her death scatters all of them.
	private void Shed(int phase, bool everything) {
		if (Main.netMode == Terraria.ID.NetmodeID.Server) return;
		int sheet = System.Math.Min(phase, 2);
		for (int piece = 0; piece < ThresholdGoreLoader.Pieces; piece++) {
			// Piece 0 is her heart: loose in mid-fight it would look like a second guardian.
			if (!everything && (piece == 0 || !Main.rand.NextBool(3))) continue;
			int type = Mod.Find<ModGore>($"Phase{sheet}Piece{piece}").Type;
			Vector2 push = Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(1.5f, 4f) - Vector2.UnitY;
			Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center + push * 12f, push, type);
		}
	}
}
