using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Reworks;

// Buffs, so that whatever holds or drags an enemy also holds when the server runs it.
public abstract class ReworkDebuff : ModBuff
{
	protected abstract int Icon { get; }

	public override string Texture => "Terraria/Images/Buff_" + Icon;

	public override void SetStaticDefaults() => Main.debuff[Type] = true;
}

public class HarpoonedBuff : ReworkDebuff { protected override int Icon => BuffID.Slow; }

public class LaceratedBuff : ReworkDebuff { protected override int Icon => BuffID.Bleeding; }

public class BubbledBuff : ReworkDebuff { protected override int Icon => BuffID.Gills; }

public class HeldBuff : ReworkDebuff { protected override int Icon => BuffID.Webbed; }

public class ReworkNPC : GlobalNPC
{
	private const float Exposed = 1.15f;

	private static bool Light(NPC npc) => !npc.boss && npc.knockBackResist > 0f;

	public override void PostAI(NPC npc) {
		if (npc.HasBuff<HarpoonedBuff>() && Light(npc)) {
			Player holder = Main.player[Player.FindClosest(npc.position, npc.width, npc.height)];
			if (npc.Distance(holder.Center) > 80f) npc.velocity = Vector2.Lerp(npc.velocity, npc.DirectionTo(holder.Center) * 7f, 0.15f);
		}
		if (npc.HasBuff<BubbledBuff>() && Light(npc)) {
			npc.velocity = new Vector2(npc.velocity.X * 0.9f, -0.8f);
			if (!Main.dedServ && Main.rand.NextBool(2))
				Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2CircularEdge(npc.width * 0.7f, npc.height * 0.7f), DustID.BubbleBurst_Blue, Vector2.Zero).noGravity = true;
		}
		if (npc.HasBuff<HeldBuff>() && Light(npc)) npc.velocity.X *= 0.6f;
	}

	// The game's harpoon chain, from the wielder to what it hooked.
	public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (!npc.HasBuff<HarpoonedBuff>() || !Light(npc)) return true;
		Vector2 from = Main.player[Player.FindClosest(npc.position, npc.width, npc.height)].MountedCenter, line = npc.Center - from;
		Texture2D chain = TextureAssets.Chain.Value;
		float length = line.Length(), angle = line.ToRotation() - MathHelper.PiOver2;
		for (float at = chain.Height / 2f; at < length; at += chain.Height) {
			Vector2 link = from + line * (at / length);
			spriteBatch.Draw(chain, link - screenPos, null, Lighting.GetColor(link.ToTileCoordinates()), angle, chain.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}
		return true;
	}

	public override void UpdateLifeRegen(NPC npc, ref int damage) {
		if (!npc.HasBuff<LaceratedBuff>()) return;
		npc.lifeRegen -= 32;
		if (damage < 4) damage = 4;
	}

	public override void DrawEffects(NPC npc, ref Color drawColor) {
		if (npc.HasBuff<LaceratedBuff>() && Main.rand.NextBool(3)) Dust.NewDust(npc.position, npc.width, npc.height, DustID.Blood);
	}

	// A harpooned enemy is open to everything else.
	public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
		if (projectile.type != ProjectileID.Harpoon && npc.HasBuff<HarpoonedBuff>()) modifiers.FinalDamage *= Exposed;
	}

	public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers) {
		if (npc.HasBuff<HarpoonedBuff>()) modifiers.FinalDamage *= Exposed;
	}
}
