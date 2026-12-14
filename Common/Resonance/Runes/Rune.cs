using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;
using Luminance.Assets;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance.Forms;
using Wispbound.Content.Items.Crystals;

namespace Wispbound.Common.Resonance.Runes
{
	// One equipped gear as seen in the world: it orbits as its own item sprite. Symbol is the element or class index, used for effects.
	public readonly record struct Rune(GearRole Role, int Symbol, int ItemType, Color Color, bool Active, int Power, float Swell);

	// The equipped runes of a player circle it on a tilted ring: the half behind is drawn under the body, smaller and darker.
	public static class RuneOrbit
	{
		private static readonly int[] GearTypes = new int[GearInfo.Count];
		private static readonly Color Dormant = new(110, 115, 150);

		public static int Collect(Player player, Rune[] into) {
			ResonancePlayer rp = player.GetModPlayer<ResonancePlayer>();
			FormPlayer form = player.GetModPlayer<FormPlayer>();
			int n = 0;
			for (int r = 0; r < 4; r++) {
				GearRole role = (GearRole)r;
				(Color color, int power) = CrystalSlotFx.Look(rp, role);
				if (power == 0) continue;
				GearId id = GearSynergy.In(rp, role).id;
				int symbol = role switch {
					GearRole.Lens => id - GearId.VanguardLens,
					GearRole.Shard => (int)rp.shardElement - 1,
					_ => (int)GearInfo.ElementOf(id) - 1
				};
				// All ranks of a gear share one sprite, so rank I stands for the equipped one.
				int type = role == GearRole.Shard ? rp.shardItem : GearTypes[(int)id] is var known and not 0 ? known
					: GearTypes[(int)id] = ModContent.Find<ModItem>("Wispbound", id + "1").Type;
				bool isForm = role == GearRole.Form;
				// A Form on cooldown is dormant until it can fire again; the other runes are always on.
				into[n++] = new Rune(role, symbol, type, color, !isForm || form.Ready, power, isForm && symbol == (int)Mark.Void - 1 ? form.voidCharge * 0.06f : 0f);
			}
			return n;
		}

		public static Vector2 Position(Player player, int index, int count, out float depth, out float spin) {
			float t = Main.GlobalTimeWrappedHourly;
			float angle = t * 1.7f + index * MathHelper.TwoPi / count;
			depth = MathF.Sin(angle);
			spin = t * 2.4f + index * 1.3f;
			return player.MountedCenter + new Vector2(MathF.Cos(angle) * 36f, depth * 11f + 6f + MathF.Sin(t * 2.2f + index * 1.7f) * 2f + player.gfxOffY);
		}

		public static Color Tint(in Rune rune) => rune.Active ? rune.Color : Color.Lerp(rune.Color, Dormant, 0.7f);

		public static void Draw(ref PlayerDrawSet info, in Rune rune, Vector2 world, float depth, float spin) {
			Color tint = Tint(rune);
			float near = 0.5f + 0.5f * depth;
			float scale = (0.55f + 0.2f * near + rune.Swell) * (rune.Active ? 1f + 0.04f * MathF.Sin(Main.GlobalTimeWrappedHourly * 5f + spin) : 1f);
			float shade = 0.55f + 0.45f * near;
			Vector2 at = (world - Main.screenPosition).Floor();
			Texture2D bloom = MiscTexturesRegistry.BloomCircleSmall.Value;
			// Alpha zero adds light instead of covering what is behind.
			info.DrawDataCache.Add(new DrawData(bloom, at, null, tint with { A = 0 } * (shade * (rune.Active ? 0.5f : 0.15f)), 0f,
				bloom.Size() * 0.5f, scale * 44f / bloom.Width, SpriteEffects.None));
			Main.instance.LoadItem(rune.ItemType);
			Texture2D sprite = TextureAssets.Item[rune.ItemType].Value;
			// The sprite keeps its own colours; a dormant rune only greys out. It turns about its vertical axis, so its width follows a cosine.
			float turn = 0.5f + 0.5f * MathF.Abs(MathF.Cos(spin));
			info.DrawDataCache.Add(new DrawData(sprite, at, null, (rune.Active ? Color.White : Color.Lerp(Color.White, Dormant, 0.6f)) * shade, 0f,
				sprite.Size() * 0.5f, new Vector2(turn, 1f) * (scale * 1.4f), SpriteEffects.None));
		}
	}
}
