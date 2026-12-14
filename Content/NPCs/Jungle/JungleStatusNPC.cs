using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Jungle;

public class JungleStatusNPC : GlobalNPC
{
	private static readonly Color RattleTint = new(208, 255, 216);

	public override bool InstancePerEntity => true;
	public int RootHoldTicks;
	public int RattleMarkTicks;
	public int RattleChimeCooldown;

	public override void ResetEffects(NPC npc) {
		if (RootHoldTicks > 0)
			RootHoldTicks--;
		if (RattleMarkTicks > 0)
			RattleMarkTicks--;
		if (RattleChimeCooldown > 0)
			RattleChimeCooldown--;
	}

	public override void PostAI(NPC npc) {
		if (RootHoldTicks > 0 && !npc.boss) {
			npc.velocity.X *= 0.12f;
			if (!Main.dedServ && Main.rand.NextBool(4))
				Dust.NewDust(npc.BottomLeft - new Vector2(0, 6), npc.width, 6, DustID.JungleGrass, 0f, -0.6f);
		}
		if (RattleMarkTicks > 0 && !Main.dedServ && Main.rand.NextBool(6))
			VfxArt.SpawnDust(npc.TopLeft + new Vector2(Main.rand.NextFloat(npc.width), Main.rand.NextFloat(8f)), new Vector2(0f, -0.8f),
				DustID.TintableDustLighted, RattleTint, 1f);
	}

	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (RattleMarkTicks > 0)
			modifiers.SourceDamage *= 1.15f;
	}

	public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) =>
		TryRattleEcho(npc, damageDone);

	public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) =>
		TryRattleEcho(npc, damageDone);

	private void TryRattleEcho(NPC npc, int damageDone) {
		if (RattleMarkTicks <= 0 || RattleChimeCooldown > 0 || damageDone <= 0)
			return;
		RattleChimeCooldown = 25;
		if (!Main.dedServ)
			SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.6f, Volume = 0.45f }, npc.Center);
		int echoDmg = System.Math.Max(4, damageDone / 4);
		for (int i = 0; i < Main.maxNPCs; i++) {
			NPC other = Main.npc[i];
			if (!other.active || other.friendly || other.whoAmI == npc.whoAmI || other.DistanceSQ(npc.Center) > 192f * 192f)
				continue;
			if (other.GetGlobalNPC<JungleStatusNPC>().RattleMarkTicks <= 0)
				continue;
			other.SimpleStrikeNPC(echoDmg, 0, false, 0f, DamageClass.Magic);
		}
	}

	public static bool HasNearbyTree(Vector2 worldPos, int tileRadius) {
		Point c = worldPos.ToTileCoordinates();
		for (int x = c.X - tileRadius; x <= c.X + tileRadius; x += 2) {
			for (int y = c.Y - tileRadius; y <= c.Y + tileRadius; y += 2) {
				if (!WorldGen.InWorld(x, y, 2))
					continue;
				Tile t = Framing.GetTileSafely(x, y);
				if (t.HasTile && (t.TileType == TileID.Trees || t.TileType == TileID.PalmTree || t.TileType == TileID.VanityTreeSakura))
					return true;
			}
		}
		return false;
	}

	public static bool FindTreeNode(Vector2 near, int tileRadius, out Vector2 node) {
		Point c = near.ToTileCoordinates();
		float bestSq = float.MaxValue;
		node = Vector2.Zero;
		for (int x = c.X - tileRadius; x <= c.X + tileRadius; x += 2) {
			for (int y = c.Y - tileRadius; y <= c.Y + tileRadius; y += 2) {
				if (!WorldGen.InWorld(x, y, 2))
					continue;
				Tile t = Framing.GetTileSafely(x, y);
				if (!t.HasTile || t.TileType != TileID.Trees)
					continue;
				Vector2 w = new Vector2(x * 16 + 8, y * 16 + 8);
				float d = Vector2.DistanceSquared(near, w);
				if (d < bestSq && d > 48f * 48f) {
					bestSq = d;
					node = w;
				}
			}
		}
		return bestSq < float.MaxValue;
	}
}
