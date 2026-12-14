using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Marble.Innocent;

// Her own pieces fall apart when she dies: head, torso, robe, halo, spear and a snake lock.
[Autoload(false)]
public class InnocentGore(string name) : ModGore
{
	public override string Name => name;
	public override string Texture => LastInnocent.Art + name;
}

public class InnocentGoreLoader : ILoadable
{
	// Each piece and where it sits on her body, so it falls from its own place.
	private static readonly (string Name, Vector2 Offset)[] Pieces = {
		("InnocentGoreHead", new(0f, -96f)), ("InnocentHalo", new(0f, -126f)), ("InnocentTorso", new(0f, -6f)),
		("InnocentRobe0", new(-34f, 78f)), ("InnocentRobe1", new(0f, 90f)), ("InnocentRobe2", new(34f, 78f)),
		("InnocentSpear", new(118f, 0f)), ("InnocentGoreSnake", new(-40f, -92f)),
	};

	public void Load(Mod mod) {
		foreach (var (name, _) in Pieces) mod.AddContent(new InnocentGore(name));
	}

	public void Unload() { }

	public static void Scatter(NPC npc) {
		if (Main.netMode == NetmodeID.Server) return;
		Mod mod = ModContent.GetInstance<global::Wispbound.Wispbound>();
		foreach (var (name, offset) in Pieces) {
			Vector2 push = offset.SafeNormalize(Vector2.UnitY) * Main.rand.NextFloat(1.5f, 4f) - Vector2.UnitY * 2f;
			Gore.NewGore(npc.GetSource_Death(), npc.Center + offset - new Vector2(20f), push, mod.Find<ModGore>(name).Type);
		}
	}
}
