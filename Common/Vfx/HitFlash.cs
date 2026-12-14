using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Abyss;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Common.Vfx;

// Impact frame: a hit enemy flashes white, at its real size. Crits from the local player add a short shake.
public sealed class HitFlash : GlobalNPC
{
	private const int Ticks = 9;
	private int left;
	private float power;

	public override bool InstancePerEntity => true;
	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;
	// These draw a different texture than their own sheet, so a copy of the sheet would not line up.
	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
		lateInstantiation && entity.ModNPC?.Mod == Mod && entity.ModNPC is not (GuardianBase or GuardianAttack or ThresholdGuardian or SovereignPiece);

	public override void HitEffect(NPC npc, NPC.HitInfo hit) {
		if (npc.life <= 0) return;
		// Bosses are hit constantly; restarting only from the second half keeps them from glowing nonstop.
		if (left > Ticks / 2) return;
		left = Ticks;
		power = hit.Crit ? 1f : 0.65f;
	}

	public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) => Shake(npc, player, hit);
	public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) =>
		Shake(npc, Main.player[projectile.owner], hit);

	private static void Shake(NPC npc, Player player, NPC.HitInfo hit) {
		if (hit.Crit && player.whoAmI == Main.myPlayer) VfxShake.At(npc.Center, npc.boss ? 2.5f : 1.5f, 0.4f, 900f);
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (left <= 0 || npc.IsABestiaryIconDummy) return;
		float t = left-- / (float)Ticks;
		Texture2D texture = TextureAssets.Npc[npc.type].Value;
		Rectangle frame = npc.frame;
		if (frame.Width <= 0 || frame.Height <= 0) return;
		// The same anchor vanilla uses: the bottom of the hitbox, raised by the frame height.
		Vector2 at = new(npc.Center.X, npc.Bottom.Y - frame.Height * npc.scale * 0.5f + 4f + npc.ModNPC.DrawOffsetY + npc.gfxOffY);
		// Alpha zero adds light on top of the sprite without leaving the alpha-blended batch.
		Color white = Color.White with { A = 0 } * (power * t);
		spriteBatch.Draw(texture, at - screenPos, frame, white, npc.rotation, frame.Size() * 0.5f, npc.scale,
			npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
	}
}
