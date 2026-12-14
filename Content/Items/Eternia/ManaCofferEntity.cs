using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Eternia;

// The mana a placed coffer holds, kept as a count so it outlives the event that wipes loose Etherian Mana.
public class ManaCofferEntity : ModTileEntity
{
	// Freshly dropped or handed out mana is left alone long enough for a player standing by to take it.
	private const int Grace = 30;
	private const float Arm = 320f;

	internal int Stored;

	private Vector2 Mouth => Position.ToWorldCoordinates(16f, 8f);
	private ManaCofferTile Coffer => TileLoader.GetTile(Main.tile[Position.X, Position.Y].TileType) as ManaCofferTile;

	public override bool IsTileValidForEntity(int x, int y) =>
		Main.tile[x, y].HasTile && TileLoader.GetTile(Main.tile[x, y].TileType) is ManaCofferTile;

	public override void Update() {
		if (Coffer is not { } coffer) return;
		Straighten();
		if (!DD2Event.Ongoing) return;
		bool gathered = false;
		for (int i = 0; i < Main.maxItems && Stored < coffer.Capacity; i++) {
			Item item = Main.item[i];
			if (!item.active || item.type != ItemID.DD2EnergyCrystal || item.timeSinceItemSpawned < Grace
				|| item.Distance(Mouth) > coffer.Reach) continue;
			int taken = Math.Min(item.stack, coffer.Capacity - Stored);
			Fly(item.Center, taken);
			Stored += taken;
			item.stack -= taken;
			if (item.stack <= 0) item.TurnToAir();
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncItem, number: i);
			gathered = true;
		}
		if (gathered) Sync();
	}

	// Coffers placed while they wore vanilla's chest sheet still point at its column.
	private void Straighten() {
		if (Main.tile[Position.X, Position.Y].TileFrameX < 36) return;
		for (int x = 0; x < 2; x++)
			for (int y = 0; y < 2; y++) {
				Tile tile = Main.tile[Position.X + x, Position.Y + y];
				tile.TileFrameX = (short)(x * 18);
			}
		if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, Position.X, Position.Y, 2, 2);
	}

	private void Fly(Vector2 from, int amount) =>
		Projectile.NewProjectile(new EntitySource_TileEntity(this), from, Vector2.Zero, ModContent.ProjectileType<ManaStreamProj>(),
			0, 0f, Main.myPlayer, Mouth.X, Mouth.Y, amount);

	// A click while holding mana puts it in; any other click takes it all out.
	internal void Click(Player player) {
		int held = player.HeldItem.type == ItemID.DD2EnergyCrystal ? player.HeldItem.stack : 0;
		if (held == 0) {
			if (!DD2Event.Ongoing) {
				if (Stored > 0) CombatText.NewText(player.getRect(), Color.LightGreen, Language.GetTextValue("Mods.Wispbound.Items.ManaCoffer.Fades"));
				return;
			}
			Send(ResonancePacket.ManaTake, player, 0);
			return;
		}
		int given = Math.Min(held, (Coffer?.Capacity ?? 0) - Stored);
		if (given <= 0) return;
		player.HeldItem.stack -= given;
		if (player.HeldItem.stack <= 0) player.HeldItem.TurnToAir();
		if (player.selectedItem == 58) Main.mouseItem = player.HeldItem.Clone();
		Send(ResonancePacket.ManaGive, player, given);
	}

	private void Send(ResonancePacket kind, Player player, int amount) {
		if (Main.netMode != NetmodeID.MultiplayerClient) {
			Apply(kind, player, amount);
			return;
		}
		ModPacket packet = ModContent.GetInstance<Wispbound>().GetPacket();
		packet.Write((byte)kind);
		packet.Write(ID);
		packet.Write(amount);
		packet.Send();
	}

	internal static void Read(ResonancePacket kind, BinaryReader reader, int whoAmI) {
		int id = reader.ReadInt32(), amount = reader.ReadInt32();
		if (TileEntity.ByID.TryGetValue(id, out TileEntity found) && found is ManaCofferEntity coffer)
			coffer.Apply(kind, Main.player[whoAmI], amount);
	}

	private void Apply(ResonancePacket kind, Player player, int amount) {
		if (player.dead || Coffer is not { } coffer) return;
		if (kind == ResonancePacket.ManaGive) {
			amount = Math.Clamp(amount, 0, coffer.Capacity);
			int fits = player.Distance(Mouth) > Arm ? 0 : Math.Min(amount, coffer.Capacity - Stored);
			if (fits > 0) {
				Fly(player.Center, fits);
				Stored += fits;
			}
			// The coffer may have filled while the mana was on its way: the rest goes back to its owner.
			if (amount > fits) Drop(player, amount - fits);
		}
		else if (Stored > 0 && DD2Event.Ongoing && player.Distance(Mouth) <= Arm) {
			Drop(player, Stored);
			Stored = 0;
		}
		Sync();
	}

	private void Drop(Player player, int amount) =>
		Item.NewItem(new EntitySource_TileEntity(this), player.getRect(), ItemID.DD2EnergyCrystal, amount);

	private void Sync() {
		if (Main.netMode == NetmodeID.Server)
			NetMessage.SendData(MessageID.TileEntitySharing, number: ID, number2: Position.X, number3: Position.Y);
	}

	public override void SaveData(TagCompound tag) => tag["stored"] = Stored;
	public override void LoadData(TagCompound tag) => Stored = tag.GetInt("stored");
	public override void NetSend(BinaryWriter writer) => writer.Write(Stored);
	public override void NetReceive(BinaryReader reader) => Stored = reader.ReadInt32();
}
