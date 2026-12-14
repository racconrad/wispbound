using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.NPCs.Fae.Unseelie;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Common.Vanilla.Looks;

// Bosses and spirit creatures of the mod give off real light and their sprite is faintly lit additively.
public class MagicShine : GlobalNPC
{
	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) {
		if (!lateInstantiation || npc.ModNPC?.Mod != Mod || npc.ModNPC is GuardianAttack or ShroudFae) return false; // the shroud fae must stay hidden in the dark
		if (npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type]) return true;
		string area = npc.ModNPC.GetType().Namespace ?? "";
		return area.EndsWith(".NPCs") || area.Contains(".Guardians") || area.Contains(".Fae") || area.Contains(".Boss") || area.Contains(".Sky");
	}

	private static float Strength(NPC npc) => (npc.boss ? 1f : 0.7f) * npc.Opacity;

	public override void PostAI(NPC npc) {
		if (npc.Opacity > 0.1f) Shine.Light(npc.Center, Shine.Of(TextureAssets.Npc[npc.type].Value), Strength(npc));
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (npc.IsABestiaryIconDummy || npc.frame.Height <= 0 || Shine.DrawsItself(npc.ModNPC.GetType(), typeof(ModNPC))
			|| !VfxArt.Visible(npc.Center, 300f)) return;
		Texture2D texture = TextureAssets.Npc[npc.type].Value;
		// Same spot the game draws the sprite: bottom of the frame 4px under the hitbox.
		Vector2 at = npc.Bottom - screenPos + new Vector2(0f, 4f + npc.gfxOffY + npc.ModNPC.DrawOffsetY - npc.frame.Height * npc.scale * 0.5f);
		SpriteEffects flip = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		Shine.Overlay(spriteBatch, texture, at, npc.frame, Shine.Of(texture), npc.rotation, npc.frame.Size() * 0.5f, npc.scale, flip,
			Strength(npc), npc.whoAmI);
	}
}
