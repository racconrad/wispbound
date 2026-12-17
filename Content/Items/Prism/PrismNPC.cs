using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader.IO;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Net;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Prism;

// What the Prism weapons leave on an enemy: sap buds (blade) and vines that join it to others (bow).
public class PrismNPC : GlobalNPC
{
	public const int VineTicks = 300;
	public const float VineShare = 0.35f, VineReach = 600f;
	public override bool InstancePerEntity => true;
	public int Buds, Vined;

	// Called on the attacker's game after it changes Buds or Vined: the server takes the values and passes them to every client.
	public void Sync(NPC npc) {
		if (Main.netMode != NetmodeID.MultiplayerClient) return;
		ModPacket packet = Packets.Begin(PacketType.PrismMark);
		packet.Write((short)npc.whoAmI);
		packet.Write((byte)Buds);
		packet.Write((short)Vined);
		packet.Send();
	}

	public static void Read(BinaryReader reader) {
		int index = reader.ReadInt16();
		int buds = reader.ReadByte(), vined = reader.ReadInt16();
		if (index < 0 || index >= Main.maxNPCs || !Main.npc[index].active) return;
		PrismNPC state = Main.npc[index].GetGlobalNPC<PrismNPC>();
		state.Buds = Math.Clamp(buds, 0, 2);
		state.Vined = Math.Clamp(vined, 0, VineTicks);
		Main.npc[index].netUpdate = true;
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) {
		binaryWriter.Write((byte)Buds);
		binaryWriter.Write((short)Vined);
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) {
		Buds = binaryReader.ReadByte();
		Vined = binaryReader.ReadInt16();
	}

	public override void PostAI(NPC npc) {
		if (Vined > 0) Vined--;
	}

	// Buds sit over the enemy as pips; vined enemies are tied to each other with a vine of blocks.
	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		for (int i = 0; i < Buds; i++) {
			Vector2 at = npc.Top - screenPos + new Vector2((i - 0.5f * (Buds - 1)) * 12f, -14f + MathF.Sin(Main.GameUpdateCount * 0.1f + i) * 2f);
			PixelFx.Rect(spriteBatch, at + new Vector2(0f, 4f), 2, 1, new Color(60, 160, 70));
			PixelFx.Block(spriteBatch, at, new Color(255, 150, 190), 2);
			PixelFx.Block(spriteBatch, at + new Vector2(-1f, -1f), new Color(255, 225, 235));
		}
		if (Vined <= 0) return;
		float fade = MathF.Min(1f, Vined / 60f);
		foreach (NPC other in Main.ActiveNPCs)
			if (other.whoAmI > npc.whoAmI && other.CanBeChasedBy() && other.GetGlobalNPC<PrismNPC>().Vined > 0 && other.Distance(npc.Center) < VineReach)
				PixelFx.Line(spriteBatch, npc.Center - screenPos, other.Center - screenPos, new Color(40, 130, 50) * fade, new Color(110, 220, 80) * fade, 1, 14f, new Color(255, 150, 190) * fade);
	}

	public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) => Share(npc, player, hit, damageDone);

	public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) =>
		Share(npc, Main.player[projectile.owner], hit, damageDone);

	// A vined enemy passes part of each hit on to the others it is joined to.
	private void Share(NPC npc, Player player, NPC.HitInfo hit, int damageDone) {
		if (Vined <= 0 || player.whoAmI != Main.myPlayer) return;
		foreach (NPC other in Main.ActiveNPCs)
			if (other.whoAmI != npc.whoAmI && other.CanBeChasedBy() && other.GetGlobalNPC<PrismNPC>().Vined > 0 && other.Distance(npc.Center) < VineReach)
				other.SimpleStrikeNPC((int)(damageDone * VineShare), hit.HitDirection);
	}
}
