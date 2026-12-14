using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Sky;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.NPCs.Sky
{
	public class SirinAcolyte : ModNPC
	{
		private byte _state;
		private int _timer;
		private float _targetY;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.TrailCacheLength[Type] = 5;
			NPCID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			NPC.width = 34;
			NPC.height = 40;
			NPC.lifeMax = 125;
			NPC.defense = 10;
			NPC.damage = 30;
			NPC.knockBackResist = 0.45f;
			NPC.noGravity = true;
			NPC.aiStyle = -1;
			NPC.value = Item.buyPrice(silver: 4);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange([
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
				new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.SirinAcolyte"),
			]);
		}

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(_state);
			writer.Write((short)_timer);
			writer.Write(_targetY);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			_state = reader.ReadByte();
			_timer = reader.ReadInt16();
			_targetY = reader.ReadSingle();
		}

		public override void AI() {
			if (!NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.TargetClosest(false);
				NPC.netUpdate = true;
			}
			if (!NPC.HasValidTarget) {
				NPC.velocity.Y -= 0.08f;
				NPC.EncourageDespawn(15);
				return;
			}

			Player player = Main.player[NPC.target];
			NPC.spriteDirection = player.Center.X >= NPC.Center.X ? 1 : -1;
			Lighting.AddLight(NPC.Center, 0.2f, 0.22f, 0.48f);

			if (_state == 0) {
				Vector2 perch = player.Center + new Vector2(MathF.Sin(Main.GameUpdateCount * 0.04f + NPC.whoAmI) * 95f, -240f);
				Vector2 desired = (perch - NPC.Center).SafeNormalize(Vector2.UnitY) * 4.6f;
				NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.07f);
				if (++_timer >= 110 && Vector2.DistanceSquared(NPC.Center, player.Center) < 1100f * 1100f && Main.netMode != NetmodeID.MultiplayerClient) {
					_state = 1;
					_timer = 0;
					_targetY = player.Center.Y;
					NPC.netUpdate = true;
				}
			}
			else {
				NPC.velocity *= 0.86f;
				if (_timer == 0 && !Main.dedServ)
					SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.35f, Volume = 0.55f }, NPC.Center);
				PartVfx.Charge(NPC.Center, VfxStyle.Haunt, BossColors.Sirin, _timer / 40f, 44f);
				if (_timer == 39)
					PartVfx.Cast(NPC.Center + new Vector2(0f, 16f), Vector2.UnitY, VfxStyle.Haunt, BossColors.Sirin);
				if (++_timer >= 40 && Main.netMode != NetmodeID.MultiplayerClient) {
					float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
					if (NPC.ai[0]++ % 2 == 0)
						AcolyteOmenProj.MoonRing(NPC, player.Center);
					else
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0f, 16f),
							new Vector2(0f, 2.5f), ModContent.ProjectileType<AcolyteLamentBladeProj>(), 14, 0f, Main.myPlayer, _targetY, dir);
					_state = 0;
					_timer = 0;
					NPC.netUpdate = true;
				}
			}
		}

		public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (_state != 1) return;
			Texture2D px = TextureAssets.MagicPixel.Value;
			int len = (int)Math.Clamp(_targetY - NPC.Center.Y, 40f, 700f);
			Vector2 top = NPC.Center - screenPos;
			spriteBatch.Draw(px, new Rectangle((int)top.X - 1, (int)top.Y + 12, 2, len), BossColors.Sirin * 0.45f);
		}

		public override bool PreDraw(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
			MysticGlow.DrawMinor(NPC, spriteBatch, screenPos, drawColor, BossColors.Sirin);

		public override void FindFrame(int frameHeight) {
			if (++NPC.frameCounter >= 6) {
				NPC.frameCounter = 0;
				NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
			}
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ItemID.Feather, 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StormShard>(), 2, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ChoralFeather>(), 12));
		}
	}
}
