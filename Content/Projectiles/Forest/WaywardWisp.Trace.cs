using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Forest;

public partial class WaywardWisp
{
	public override void SendExtraAI(BinaryWriter writer) {
		if (!IsReplaying) return;
		writer.Write((byte)count);
		for (int i = 0; i < count; i++) {
			writer.Write(path[i].X);
			writer.Write(path[i].Y);
		}
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		if (!IsReplaying) return;
		int length = reader.ReadByte();
		count = System.Math.Min(length, MaxPoints);
		for (int i = 0; i < length; i++) {
			Vector2 point = new(reader.ReadSingle(), reader.ReadSingle());
			if (i < count) path[i] = point;
		}
	}

	private void DrawTrail() {
		Lighting.AddLight(Projectile.Center, 0.22f, 0.48f, 0.38f);
		if (IsReplaying || Main.myPlayer != Projectile.owner || ++Projectile.localAI[1] % 8 != 0) return;
		for (int i = 0; i < count; i += 2) SpawnMote(path[i], i == 0 ? 1.25f : 0.68f);
	}

	private void SpawnMote(Vector2 position, float scale) =>
		VfxArt.SpawnDust(position, Vector2.Zero, DustID.TintableDustLighted, VfxPalette.For(this), scale);
}
