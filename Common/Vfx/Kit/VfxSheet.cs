using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Vfx.Kit;

// A horizontal strip of equally sized pixel-art frames under Common/Vfx/Sheets, shared by projectiles and particles.
// Cells are separated by a transparent gutter so a rotated or scaled frame never samples its neighbour.
public sealed partial class VfxSheet
{
	public static readonly VfxSheet Crystal = new("GraniteCrystal", 32, 32);
	public static readonly VfxSheet Rock = new("GraniteRock", 30, 28);
	public static readonly VfxSheet Wave = new("GraniteWave", 72, 24);
	// White silhouettes meant to be tinted at draw time.
	public static readonly VfxSheet Beam = new("GraniteBeam", 96, 48);
	public static readonly VfxSheet Flare = new("ChargeFlare", 36, 34);
	public static readonly VfxSheet Dust = new("GraniteDust", 106, 50);
	public static readonly VfxSheet Cracks = new("GraniteCracks", 224, 38);
	public static readonly VfxSheet Debris = new("GraniteDebris", 24, 20);

	public const int Gutter = 2;
	private readonly string _path;
	private Asset<Texture2D> _asset;

	public int CellWidth { get; }
	public int CellHeight { get; }
	public int Frames => Texture.Width / (CellWidth + Gutter * 2);
	public Texture2D Texture => (_asset ??= ModContent.Request<Texture2D>(_path, AssetRequestMode.ImmediateLoad)).Value;

	private VfxSheet(string name, int cellWidth, int cellHeight) {
		_path = "Wispbound/Common/Vfx/Sheets/" + name;
		CellWidth = cellWidth;
		CellHeight = cellHeight;
	}

	public Rectangle Frame(int index) => new(System.Math.Clamp(index, 0, Frames - 1) * (CellWidth + Gutter * 2) + Gutter, 0, CellWidth, CellHeight);

	// The origin is the middle of the cell, or the middle of its bottom edge for things that stand on the floor.
	// There is no scale on purpose: sheets are painted at Terraria's pixel size and drawn at it.
	public void Draw(SpriteBatch batch, int frame, Vector2 worldPos, Color color, float rotation = 0f,
		SpriteEffects effects = SpriteEffects.None, bool groundOrigin = false) {
		Vector2 origin = new(CellWidth * 0.5f, groundOrigin ? CellHeight : CellHeight * 0.5f);
		batch.Draw(Texture, worldPos - Main.screenPosition, Frame(frame), color, rotation, origin, 1f, effects, 0f);
	}

	// A circle of copies, so an area effect shows its reach without stretching the art.
	public void PlayCircle(Vector2 center, float radius, int lifetime, int first = 0) {
		if (Main.dedServ) return;
		int copies = System.Math.Max(4, (int)(MathHelper.TwoPi * radius / CellWidth));
		for (int i = 0; i < copies; i++) {
			Vector2 out_ = (i * MathHelper.TwoPi / copies).ToRotationVector2() * System.Math.Max(0f, radius - CellWidth * 0.5f);
			new SheetParticle(this, first, 6, center + out_, Vector2.Zero, 0f, lifetime, Color.White).Emit();
		}
	}

	// Repeats the middle of a frame along a line, so a beam of any length keeps its pixel size.
	public void DrawTiled(SpriteBatch batch, int frame, Vector2 start, float angle, float length, Color color, int margin = 2) {
		Rectangle cell = Frame(frame);
		int tile = CellWidth - margin * 2;
		Vector2 direction = angle.ToRotationVector2();
		Vector2 origin = new(0f, CellHeight * 0.5f);
		for (float at = 0f; at < length; at += tile) {
			int width = (int)System.Math.Min(tile, length - at);
			Rectangle source = new(cell.X + margin, cell.Y, width, CellHeight);
			batch.Draw(Texture, start + direction * at - Main.screenPosition, source, color, angle, origin, 1f, SpriteEffects.None, 0f);
		}
	}
}
