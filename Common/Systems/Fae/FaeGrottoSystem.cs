using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Fae
{
	public class FaeGrottoSystem : ModSystem
	{
		private static readonly List<Point> Centers = new();

		public static IReadOnlyList<Point> GrottoCenters => Centers;

		internal static void RecordCenter(Point center) => Centers.Add(center);

		public static bool TryFindNearestGrotto(Point tilePos, int maxTiles, out Point nearest) {
			nearest = Point.Zero;
			long bestSq = (long)maxTiles * maxTiles;
			bool found = false;
			for (int i = 0; i < Centers.Count; i++) {
				Point c = Centers[i];
				long dx = c.X - tilePos.X;
				long dy = c.Y - tilePos.Y;
				long dSq = dx * dx + dy * dy;
				if (dSq <= bestSq) {
					bestSq = dSq;
					nearest = c;
					found = true;
				}
			}
			return found;
		}

		public override void ClearWorld() => Centers.Clear();

		public override void SaveWorldData(TagCompound tag) {
			if (Centers.Count == 0) return;
			int[] xs = new int[Centers.Count];
			int[] ys = new int[Centers.Count];
			for (int i = 0; i < Centers.Count; i++) {
				xs[i] = Centers[i].X;
				ys[i] = Centers[i].Y;
			}
			tag["faeGrottoX"] = xs;
			tag["faeGrottoY"] = ys;
		}

		public override void LoadWorldData(TagCompound tag) {
			Centers.Clear();
			if (!tag.ContainsKey("faeGrottoX") || !tag.ContainsKey("faeGrottoY")) return;
			int[] xs = tag.GetIntArray("faeGrottoX");
			int[] ys = tag.GetIntArray("faeGrottoY");
			int len = System.Math.Min(xs.Length, ys.Length);
			for (int i = 0; i < len; i++)
				Centers.Add(new Point(xs[i], ys[i]));
		}

		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
			if (!WorldFeatures.FaeGrottoes) return;
			// Late, so the Shimmer already exists when the side is chosen.
			int index = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
			if (index < 0) index = tasks.Count;
			tasks.Insert(index, new PassLegacy("Wispbound Fae Grottoes", FaeGrottoWorldGen.Generate));
		}
	}
}
