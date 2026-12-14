using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Sky;

// Head, two wings and tail cut from each harpy's falling pose.
[Autoload(false)]
public class IriyGore(string name) : ModGore
{
	public override string Name => name;
	public override string Texture => "Wispbound/Content/NPCs/Sky/Gores/" + name;
}

public class IriyGoreLoader : ILoadable
{
	public const int Pieces = 4;

	public void Load(Mod mod) {
		foreach (string boss in new[] { "Alkonost", "Sirin" })
			for (int i = 0; i < Pieces; i++)
				mod.AddContent(new IriyGore($"{boss}Gore{i}"));
	}

	public void Unload() { }

	public static void Scatter(NPC npc, bool solar) {
		if (Main.netMode == NetmodeID.Server) return;
		Mod mod = ModContent.GetInstance<Wispbound>();
		string boss = solar ? "Alkonost" : "Sirin";
		Vector2[] at = { new(0f, -36f), new(-28f, 0f), new(28f, 0f), new(0f, 36f) };
		for (int i = 0; i < Pieces; i++) {
			Vector2 push = at[i].SafeNormalize(Vector2.UnitY) * Main.rand.NextFloat(2f, 4.5f) - Vector2.UnitY * 1.5f;
			Gore.NewGore(npc.GetSource_Death(), npc.Center + at[i] - new Vector2(16f), push, mod.Find<ModGore>($"{boss}Gore{i}").Type);
		}
	}
}
