using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Systems.Structures;

// Fireflies and drifting sparks around the generated living trees.
public class LivingTreeGlow : ModSystem
{
	private static readonly List<Rectangle> areas = [];

	public static IReadOnlyList<Rectangle> All => areas;

	public static void Add(Rectangle area) => areas.Add(area);

	public override void ClearWorld() => areas.Clear();

	public override void SaveWorldData(TagCompound tag) {
		if (areas.Count > 0)
			tag["areas"] = areas.SelectMany(a => new[] { a.X, a.Y, a.Width, a.Height }).ToArray();
	}

	public override void LoadWorldData(TagCompound tag) {
		int[] data = tag.GetIntArray("areas");
		for (int i = 0; i + 3 < data.Length; i += 4)
			areas.Add(new Rectangle(data[i], data[i + 1], data[i + 2], data[i + 3]));
	}

	public override void NetSend(BinaryWriter writer) {
		writer.Write((byte)areas.Count);
		foreach (Rectangle area in areas) {
			writer.Write(area.X);
			writer.Write(area.Y);
			writer.Write(area.Width);
			writer.Write(area.Height);
		}
	}

	public override void NetReceive(BinaryReader reader) {
		areas.Clear();
		for (int count = reader.ReadByte(); count > 0; count--)
			areas.Add(new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32()));
	}

	public override void PostUpdateDusts() {
		if (Main.dedServ || Main.gameMenu || areas.Count == 0) return;
		Rectangle view = new((int)(Main.screenPosition.X / 16f), (int)(Main.screenPosition.Y / 16f), Main.screenWidth / 16, Main.screenHeight / 16);
		foreach (Rectangle area in areas) {
			if (!area.Intersects(view) || !Main.rand.NextBool(3)) continue;
			int x = Main.rand.Next(area.Left, area.Right), y = Main.rand.Next(area.Top, area.Bottom);
			if (!WorldGen.InWorld(x, y) || WorldGen.SolidTile(x, y)) continue;
			Dust dust = Dust.NewDustPerfect(new Vector2(x, y) * 16f + Main.rand.NextVector2Square(0f, 16f),
				Main.rand.NextBool(3) ? DustID.YellowTorch : DustID.GreenTorch, Main.rand.NextVector2Circular(0.5f, 0.4f), Scale: Main.rand.NextFloat(0.9f, 1.4f));
			dust.noGravity = true;
			dust.fadeIn = 1.3f;
		}
	}
}
