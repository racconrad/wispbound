using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Systems.Sky
{
	public class IriySystem : ModSystem
	{
		public static bool downedAlkonostSirin;
		public static Rectangle TempleBounds;
		// Temple chests already opened once: each springs its ambush only the first time.
		public static readonly HashSet<Point> Ambushed = new();
		// The Wall of Flesh leaves the world being converted for a moment: the temple waits this long.
		private const int Settle = 120;
		private int waited;
		// Ticks until the temple may send out another guard, so they stay a rare interruption.
		public static int GuardCooldown;

		public static bool HasTemple => TempleBounds.Width > 0 && TempleBounds.Height > 0;

		public static bool IsNearTemple(Vector2 worldPos, int tileMargin = 22) {
			if (!HasTemple) return false;
			int tx = (int)(worldPos.X / 16f);
			int ty = (int)(worldPos.Y / 16f);
			return tx >= TempleBounds.Left - tileMargin && tx < TempleBounds.Right + tileMargin &&
				ty >= TempleBounds.Top - tileMargin && ty < TempleBounds.Bottom + tileMargin;
		}

		public override void ClearWorld() {
			downedAlkonostSirin = false;
			waited = 0;
			TempleBounds = Rectangle.Empty;
			Ambushed.Clear();
		}

		public override void OnWorldLoad() => ClearWorld();
		public override void OnWorldUnload() => ClearWorld();

		public override void SaveWorldData(TagCompound tag) {
			if (downedAlkonostSirin)
				tag["downedAlkonostSirin"] = true;
			if (Ambushed.Count > 0) {
				tag["iriyAmbushX"] = Ambushed.Select(c => c.X).ToArray();
				tag["iriyAmbushY"] = Ambushed.Select(c => c.Y).ToArray();
			}
			if (HasTemple) {
				tag["iriyX"] = TempleBounds.X;
				tag["iriyY"] = TempleBounds.Y;
				tag["iriyW"] = TempleBounds.Width;
				tag["iriyH"] = TempleBounds.Height;
			}
		}

		public override void LoadWorldData(TagCompound tag) {
			downedAlkonostSirin = tag.GetBool("downedAlkonostSirin");
			Ambushed.Clear();
			if (tag.ContainsKey("iriyAmbushX") && tag.ContainsKey("iriyAmbushY")) {
				int[] xs = tag.GetIntArray("iriyAmbushX"), ys = tag.GetIntArray("iriyAmbushY");
				for (int i = 0; i < Math.Min(xs.Length, ys.Length); i++) Ambushed.Add(new Point(xs[i], ys[i]));
			}
			if (tag.ContainsKey("iriyW") && tag.ContainsKey("iriyH")) {
				TempleBounds = new Rectangle(tag.GetInt("iriyX"), tag.GetInt("iriyY"),
					tag.GetInt("iriyW"), tag.GetInt("iriyH"));
			}
			else {
				TempleBounds = Rectangle.Empty;
			}
		}

		public override void NetSend(BinaryWriter writer) {
			writer.Write(downedAlkonostSirin);
			writer.Write(TempleBounds.X);
			writer.Write(TempleBounds.Y);
			writer.Write(TempleBounds.Width);
			writer.Write(TempleBounds.Height);
		}

		public override void NetReceive(BinaryReader reader) {
			downedAlkonostSirin = reader.ReadBoolean();
			int x = reader.ReadInt32();
			int y = reader.ReadInt32();
			int w = reader.ReadInt32();
			int h = reader.ReadInt32();
			TempleBounds = new Rectangle(x, y, w, h);
		}

		// One search for each temple when Hardmode begins, or on loading a world already in it. A sky with no room is tried again next load.
		public override void PostUpdateWorld() {
			if (GuardCooldown > 0) GuardCooldown--;
			if (waited > Settle || !Main.hardMode || HasTemple && RotShrineSite.Raised || Main.netMode == NetmodeID.MultiplayerClient || !WorldFeatures.SkyTemple) return;
			if (++waited <= Settle) return;
			if (!HasTemple && IriyTemple.TryBuild()) IriyNotice.Announce();
			if (!RotShrineSite.Raised) RotShrineSite.TryRaise();
		}
	}
}
