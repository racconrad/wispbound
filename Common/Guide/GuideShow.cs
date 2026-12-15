using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Wispbound.Common.Systems.Cave;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Common.Guide;

/// <summary>
/// How the Guide shows things: he calls the player over when he has something new, holds up what he is talking
/// about and points the way to it. All of it is drawn for the local player only.
/// </summary>
public class GuideShow : GlobalNPC
{
	private const int ShowTicks = 420, CallEvery = 360, CallTicks = 90, CallNear = 480;
	private static string subject;
	private static int show, call, wait;

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.Guide;

	internal static void Present(string about) => (subject, show) = (about, ShowTicks);

	public override void PostAI(NPC npc) {
		if (Main.dedServ) return;
		if (show > 0) show--;
		if (call > 0) call--;
		Player player = Main.LocalPlayer;
		if (wait > 0) wait--;
		if (!Calls(npc, player)) return;
		if (wait == 0) {
			(call, wait) = (CallTicks, CallEvery);
			SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.4f }, npc.Center);
		}
		if (call == 0) return;
		// Turns to you and hops on the spot.
		npc.direction = npc.spriteDirection = player.Center.X < npc.Center.X ? -1 : 1;
		npc.gfxOffY = -MathF.Abs(MathF.Sin(call * MathHelper.Pi / 22f)) * 9f;
	}

	private static bool Calls(NPC npc, Player player) => npc.velocity == Vector2.Zero && npc.rotation == 0f && player.talkNPC != npc.whoAmI
		&& player.Center.WithinRange(npc.Center, CallNear) && player.GetModPlayer<GuideAdvicePlayer>().HasNews;

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (npc.IsABestiaryIconDummy) return;
		Vector2 top = npc.Top - screenPos + new Vector2(0f, npc.gfxOffY);
		if (show > 0 && Main.LocalPlayer.talkNPC == npc.whoAmI) {
			DrawItem(spriteBatch, top);
			DrawArrow(spriteBatch, npc, top);
			return;
		}
		if (!Main.LocalPlayer.GetModPlayer<GuideAdvicePlayer>().HasNews) return;
		float bob = MathF.Sin(Main.GlobalTimeWrappedHourly * 4f) * 3f;
		Utils.DrawBorderString(spriteBatch, "!", top + new Vector2(0f, -18f + bob), Color.Gold, 1.5f, 0.5f, 0.5f);
		if (call > 0)
			Utils.DrawBorderString(spriteBatch, Language.GetTextValue("Mods.Wispbound.Advice.Call"), top + new Vector2(0f, -44f),
				Color.White, 0.9f, 0.5f, 0.5f);
	}

	private static void DrawItem(SpriteBatch spriteBatch, Vector2 top) {
		int item = GuideAdvice.ItemFor(subject);
		if (item <= ItemID.None) return;
		Main.instance.LoadItem(item);
		Texture2D texture = TextureAssets.Item[item].Value;
		Rectangle frame = Main.itemAnimations[item]?.GetFrame(texture) ?? texture.Frame();
		float bob = MathF.Sin(Main.GlobalTimeWrappedHourly * 3f) * 2f;
		spriteBatch.Draw(texture, top + new Vector2(0f, -24f + bob), frame, Color.White, 0f, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
	}

	// Three chevrons travelling toward the place, when the world knows where it is.
	private static void DrawArrow(SpriteBatch spriteBatch, NPC npc, Vector2 top) {
		if (Target(npc) is not { } target) return;
		float angle = (target - npc.Center).ToRotation();
		Vector2 origin = top + new Vector2(0f, -56f), ahead = angle.ToRotationVector2();
		for (int i = 0; i < 3; i++) {
			float along = (Main.GlobalTimeWrappedHourly * 30f + i * 14f) % 42f;
			Vector2 tip = origin + ahead * along;
			Color color = Color.Gold * (1f - along / 48f);
			Stroke(spriteBatch, tip, angle + MathHelper.Pi * 0.78f, color);
			Stroke(spriteBatch, tip, angle - MathHelper.Pi * 0.78f, color);
		}
	}

	private static void Stroke(SpriteBatch spriteBatch, Vector2 from, float angle, Color color) =>
		spriteBatch.Draw(TextureAssets.MagicPixel.Value, from, new Rectangle(0, 0, 1, 1), color, angle, new Vector2(0f, 0.5f),
			new Vector2(10f, 3f), SpriteEffects.None, 0f);

	private static Vector2? Target(NPC npc) => subject switch {
		"Keeper" or "Wall" => new Vector2(npc.Center.X, Main.UnderworldLayer * 16f),
		"Sky" => IriySystem.HasTemple ? IriySystem.TempleBounds.Center.ToVector2() * 16f : null,
		"Innocent" => Middle(MarbleSanctum.Bounds),
		"Sovereign" => Middle(AbyssArena.Bounds),
		_ => null
	};

	private static Vector2? Middle(Rectangle tiles) => tiles.Width > 0 ? tiles.Center.ToVector2() * 16f : null;
}
