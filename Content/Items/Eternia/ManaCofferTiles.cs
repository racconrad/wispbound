using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Events;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Items.Eternia;

public class ManaCofferTile : ModTile
{
	private static readonly Color Mana = new(120, 255, 160);

	// How far it gathers: 40 tiles.
	internal virtual float Reach => 640f;
	internal virtual bool Eternal => false;
	internal virtual int Capacity => 32;
	protected virtual string ItemKey => nameof(ManaCoffer);

	public override void SetStaticDefaults() {
		Main.tileFrameImportant[Type] = Main.tileNoAttach[Type] = Main.tileLighted[Type] = true;
		TileID.Sets.DisableSmartCursor[Type] = true;
		// Mining the floor from under it would spill mana that fades outside the event.
		TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.CoordinateHeights = [16, 18];
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, 2, 0);
		TileObjectData.newTile.HookPostPlaceMyPlayer = ModContent.GetInstance<ManaCofferEntity>().Generic_HookPostPlaceMyPlayer;
		TileObjectData.addTile(Type);
		AddMapEntry(Mana, Language.GetText($"Mods.Wispbound.Items.{ItemKey}.DisplayName"));
		DustType = DustID.GreenFairy;
	}

	private static Point16 TopLeft(int i, int j) => new(i - Main.tile[i, j].TileFrameX % 36 / 18, j - Main.tile[i, j].TileFrameY / 18);

	private static ManaCofferEntity Entity(Point16 at) =>
		TileEntity.ByPosition.TryGetValue(at, out TileEntity found) ? found as ManaCofferEntity : null;

	private static bool Guarded(int i, int j) => !DD2Event.Ongoing && Entity(TopLeft(i, j))?.Stored > 0;

	public override bool CanKillTile(int i, int j, ref bool blockDamaged) {
		if (!Guarded(i, j)) return true;
		blockDamaged = false;
		return false;
	}

	public override bool CanExplode(int i, int j) => !Guarded(i, j);

	// Breaking it spills what it holds.
	public override void KillMultiTile(int i, int j, int frameX, int frameY) {
		ManaCofferEntity coffer = Entity(new Point16(i, j));
		if (coffer != null && coffer.Stored > 0 && Main.netMode != NetmodeID.MultiplayerClient)
			Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ItemID.DD2EnergyCrystal, coffer.Stored);
		ModContent.GetInstance<ManaCofferEntity>().Kill(i, j);
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;

	public override void MouseOver(int i, int j) {
		Player player = Main.LocalPlayer;
		player.noThrow = 2;
		player.cursorItemIconEnabled = true;
		player.cursorItemIconID = ItemID.DD2EnergyCrystal;
		player.cursorItemIconText = $"{Entity(TopLeft(i, j))?.Stored ?? 0}";
	}

	public override bool RightClick(int i, int j) {
		Entity(TopLeft(i, j))?.Click(Main.LocalPlayer);
		return true;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) =>
		(r, g, b) = Eternal ? (0.3f, 0.6f, 0.5f) : (0.1f, 0.3f, 0.2f);

	public override void NearbyEffects(int i, int j, bool closer) {
		if (closer && DD2Event.Ongoing && Main.rand.NextBool(Eternal ? 60 : 90) && Entity(TopLeft(i, j))?.Stored > 0)
			new SparkParticle(new Vector2(i * 16f + Main.rand.NextFloat(16f), j * 16f + Main.rand.NextFloat(16f)),
				new Vector2(0f, -0.6f), Mana, 0.8f, 30, 0.98f).Emit();
	}

	// Outside the event a coffer is just furniture.
	public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
		if (!DD2Event.Ongoing || Main.tile[i, j].TileFrameX % 36 != 0 || Main.tile[i, j].TileFrameY != 0) return;
		if (Entity(new Point16(i, j)) is not { } coffer) return;
		Vector2 offScreen = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
		float bob = MathF.Sin(Main.GameUpdateCount * 0.05f + i) * 2f;
		ManaCofferGauge.Draw(spriteBatch, new Vector2(i * 16f + 16f, j * 16f - 18f + bob), offScreen, coffer.Stored, Capacity);
	}
}

// The final coffer, taken from Betsy: it reaches the whole arena.
public class EternalManaCofferTile : ManaCofferTile
{
	internal override float Reach => 2400f;
	internal override bool Eternal => true;
	internal override int Capacity => 80;
	protected override string ItemKey => nameof(EternalManaCoffer);
}
