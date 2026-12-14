using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Common.Systems.Fae
{
	public partial class FaeGrottoPlayer : ModPlayer
	{
		private const int BlessingDuration = 3 * 60 * 60;
		private const int BlessingCooldownTicks = 10 * 60 * 60;

		public bool ChimeShard;
		public bool CapglowCharm;
		public bool MoonmossLocket;
		public bool AmberAmulet;
		public bool BlightWard;

		private int _blessingCooldown;
		private int _chimeSoundCooldown;
		private int _chimeProcCooldown;
		private int _blightTick;

		internal bool ConsumeChimeProcCooldown() {
			if (_chimeProcCooldown > 0) return false;
			_chimeProcCooldown = 25;
			return true;
		}

		public override void ResetEffects() {
			ChimeShard = CapglowCharm = MoonmossLocket = AmberAmulet = BlightWard = false;
		}

		public override void UpdateDead() {
			if (_blessingCooldown > 0) _blessingCooldown--;
			ResetTrinketTimers();
		}

		public override void SaveData(TagCompound tag) {
			if (_blessingCooldown > 0) tag["faeBlessingCd"] = _blessingCooldown;
		}

		public override void LoadData(TagCompound tag) =>
			_blessingCooldown = tag.ContainsKey("faeBlessingCd") ? tag.GetInt("faeBlessingCd") : 0;

		public override void PostUpdate() {
			if (_blessingCooldown > 0) _blessingCooldown--;
			if (_chimeSoundCooldown > 0) _chimeSoundCooldown--;
			if (_chimeProcCooldown > 0) _chimeProcCooldown--;
			if (Main.netMode == NetmodeID.Server || Player.whoAmI != Main.myPlayer) return;
			CheckTileInteractions();
		}

		private void CheckTileInteractions() {
			int left = Math.Max(1, (int)(Player.position.X / 16f));
			int right = Math.Min(Main.maxTilesX - 2, (int)((Player.position.X + Player.width) / 16f));
			int top = Math.Max(1, (int)(Player.position.Y / 16f));
			int bottom = Math.Min(Main.maxTilesY - 2, (int)((Player.position.Y + Player.height) / 16f));

			int ringType = ModContent.TileType<FairyRingTile>();
			int bigCrystal = ModContent.TileType<FaeCrystalClusterTile>();
			int smallCrystal = ModContent.TileType<FaeCrystalClusterSmallTile>();
			bool moving = Player.velocity.LengthSquared() > 0.35f;

			for (int x = left; x <= right; x++) {
				for (int y = top; y <= bottom; y++) {
					Tile t = Main.tile[x, y];
					if (!t.HasTile) continue;
					if (_blessingCooldown <= 0 && t.TileType == ringType)
						GrantFairyBlessing();
					if (moving && _chimeSoundCooldown <= 0 && (t.TileType == bigCrystal || t.TileType == smallCrystal)) {
						_chimeSoundCooldown = 28;
						float pitch = t.TileType == smallCrystal ? 0.32f : 0.12f;
						SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.26f, Pitch = pitch, PitchVariance = 0.25f }, Player.Center);
					}
				}
			}
		}

		private void GrantFairyBlessing() {
			_blessingCooldown = BlessingCooldownTicks;
			Player.AddBuff(ModContent.BuffType<FaeBlessing>(), BlessingDuration);
			SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.45f, Pitch = 0.25f }, Player.Center);
			for (int i = 0; i < 16; i++) {
				Vector2 vel = Main.rand.NextVector2Circular(2.2f, 2.2f) + new Vector2(0f, -1.2f);
				Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.TintableDustLighted, vel.X, vel.Y, 90, new Color(195, 255, 225), 1.15f);
				d.noGravity = true;
			}
		}
	}
}
