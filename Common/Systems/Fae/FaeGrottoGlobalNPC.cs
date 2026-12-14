using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Tiles;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Common.Systems.Fae
{
	public class FaeGrottoGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		private int _lastHitOwner = -1;
		private int _prevReactionCd;

		public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers) =>
			_lastHitOwner = player.whoAmI;

		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			if (projectile.friendly && !projectile.hostile && (uint)projectile.owner < Main.maxPlayers)
				_lastHitOwner = projectile.owner;
		}

		public override void PostAI(NPC npc) {
			if (Main.netMode == NetmodeID.MultiplayerClient) return;
			ResonanceGlobalNPC rg = npc.GetGlobalNPC<ResonanceGlobalNPC>();
			// A jump in reactionCooldown signals that a Resonance reaction just triggered on this NPC.
			if (rg.reactionCooldown > _prevReactionCd + 5 && rg.reactionCooldown >= Common.Resonance.Resonance.MinCooldownTicks - 1)
				TryTriggerChimeShard(npc);
			_prevReactionCd = rg.reactionCooldown;
		}

		private void TryTriggerChimeShard(NPC npc) {
			if ((uint)_lastHitOwner >= Main.maxPlayers) return;
			Player owner = Main.player[_lastHitOwner];
			if (!owner.active || owner.dead) return;
			FaeGrottoPlayer fp = owner.GetModPlayer<FaeGrottoPlayer>();
			if (!fp.ChimeShard || !fp.ConsumeChimeProcCooldown()) return;

			var sources = FindNearbyCrystals(npc.Center, 16, 3);
			int damage = Main.hardMode ? 20 : 11;
			if (sources.Count == 0) {
				RingBurst(npc.Center, _lastHitOwner, Math.Max(6, damage - 3), 112f);
				return;
			}
			for (int i = 0; i < sources.Count; i++)
				RingBurst(sources[i], _lastHitOwner, damage, 128f);
		}

		private static List<Vector2> FindNearbyCrystals(Vector2 origin, int tileRadius, int maxCount) {
			var list = new List<Vector2>(maxCount);
			int cx = (int)(origin.X / 16f);
			int cy = (int)(origin.Y / 16f);
			int x0 = Math.Max(2, cx - tileRadius);
			int x1 = Math.Min(Main.maxTilesX - 3, cx + tileRadius);
			int y0 = Math.Max(2, cy - tileRadius);
			int y1 = Math.Min(Main.maxTilesY - 3, cy + tileRadius);

			int bigFae = ModContent.TileType<FaeCrystalClusterTile>();
			int smallFae = ModContent.TileType<FaeCrystalClusterSmallTile>();
			int geode = TileID.Amethyst;
			int prism = TileID.Amethyst;

			for (int x = x0; x <= x1 && list.Count < maxCount; x += 2) {
				for (int y = y0; y <= y1 && list.Count < maxCount; y += 2) {
					Tile t = Main.tile[x, y];
					if (!t.HasTile) continue;
					if (!IsCrystalTile(t.TileType, bigFae, smallFae, geode, prism)) continue;
					Vector2 world = new Vector2(x * 16 + 8, y * 16 + 8);
					if (FarEnough(world, list, 64f))
						list.Add(world);
				}
			}
			return list;
		}

		private static bool IsCrystalTile(ushort id, int bigFae, int smallFae, int geode, int prism) =>
			id == bigFae || id == smallFae || id == geode || id == prism ||
			id is TileID.Crystals or TileID.ExposedGems or TileID.CrystalBlock or
				TileID.Amethyst or TileID.Topaz or TileID.Sapphire or TileID.Emerald or TileID.Ruby or TileID.Diamond;

		private static bool FarEnough(Vector2 pos, List<Vector2> list, float minDist) {
			float minSq = minDist * minDist;
			for (int i = 0; i < list.Count; i++)
				if (Vector2.DistanceSquared(pos, list[i]) < minSq) return false;
			return true;
		}

		private static void RingBurst(Vector2 center, int ownerIdx, int damage, float radius) {
			float radSq = radius * radius;
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC target = Main.npc[i];
				if (!target.active || target.friendly || target.townNPC || target.immortal || target.dontTakeDamage || !target.CanBeChasedBy())
					continue;
				if (Vector2.DistanceSquared(target.Center, center) > radSq) continue;
				int dir = target.Center.X >= center.X ? 1 : -1;
				target.PlayerInteraction(ownerIdx);
				target.SimpleStrikeNPC(damage, dir, false, 1.5f, DamageClass.Generic, noPlayerInteraction: true);
			}
			if (Main.netMode == NetmodeID.Server) return;
			SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.35f, Pitch = 0.2f, PitchVariance = 0.3f }, center);
			for (int k = 0; k < 10; k++) {
				Vector2 vel = Main.rand.NextVector2Circular(2.8f, 2.8f);
				Dust d = Dust.NewDustPerfect(center, DustID.IceTorch, vel, 80, new Color(165, 240, 255), 1.1f);
				d.noGravity = true;
			}
		}
	}
}
