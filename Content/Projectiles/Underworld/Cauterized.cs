using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Underworld;

namespace Wispbound.Content.Projectiles.Underworld;

public class Cauterized : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;
	private UnderworldHits targetState;

	public override void SetDefaults() {
		Projectile.width = 14;
		Projectile.height = 10;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 300;
	}

	public override bool? CanDamage() => false;

	public override void AI() {
		int npcIndex = (int)Projectile.ai[0];
		if (npcIndex < 0 || npcIndex >= Main.maxNPCs) {
			Projectile.Kill();
			return;
		}
		NPC target = Main.npc[npcIndex];
		var state = target.GetGlobalNPC<UnderworldHits>();
		targetState ??= state;
		if (!target.active || targetState != state || !Main.player[Projectile.owner].active) {
			Projectile.Kill();
			return;
		}
		state.CauterizeThrough = Main.GameUpdateCount + 1;
		Projectile.Center = target.Top - new Vector2(0f, 10f);
		if (Main.netMode != NetmodeID.Server) Lighting.AddLight(Projectile.Center, 0.55f, 0.17f, 0.04f);
	}
}
