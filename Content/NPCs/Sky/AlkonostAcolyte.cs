using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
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
	public class AlkonostAcolyte : ModNPC
	{
		private byte _state;
		private int _timer;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.TrailCacheLength[Type] = 5;
			NPCID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			NPC.width = 34;
			NPC.height = 40;
			NPC.lifeMax = 130;
			NPC.defense = 11;
			NPC.damage = 28;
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
				new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.AlkonostAcolyte"),
			]);
		}

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(_state);
			writer.Write((short)_timer);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			_state = reader.ReadByte();
			_timer = reader.ReadInt16();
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
			Lighting.AddLight(NPC.Center, 0.34f, 0.28f, 0.12f);

			if (_state == 0) {
				float side = NPC.Center.X < player.Center.X ? -1f : 1f;
				Vector2 anchor = player.Center + new Vector2(side * 340f, -75f + MathF.Sin(Main.GameUpdateCount * 0.06f + NPC.whoAmI) * 28f);
				Vector2 desired = (anchor - NPC.Center).SafeNormalize(Vector2.UnitY) * 4.4f;
				NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.07f);
				if (++_timer >= 105 && Vector2.DistanceSquared(NPC.Center, player.Center) < 1100f * 1100f && Main.netMode != NetmodeID.MultiplayerClient) {
					_state = 1;
					_timer = 0;
					NPC.netUpdate = true;
				}
			}
			else {
				NPC.velocity *= 0.88f;
				if (_timer == 0 && !Main.dedServ)
					SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.2f, Volume = 0.55f }, NPC.Center);
				PartVfx.Charge(NPC.Center, VfxStyle.Static, BossColors.Alkonost, _timer / 38f, 44f);
				if (_timer == 37)
					PartVfx.Cast(NPC.Center, new Vector2(0f, -1f), VfxStyle.Static, BossColors.Alkonost);
				if (++_timer >= 38 && Main.netMode != NetmodeID.MultiplayerClient) {
					if (NPC.ai[0]++ % 2 == 0)
						AcolyteOmenProj.SunVolley(NPC, player.Center);
					else {
						int proj = ModContent.ProjectileType<AcolyteChimeFeatherProj>();
						for (int side = -1; side <= 1; side += 2) {
							Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(side * 22f, -6f),
								new Vector2(side * 2.2f, -1.5f), proj, 14, 0f, Main.myPlayer, 0f);
						}
					}
					_state = 0;
					_timer = 0;
					NPC.netUpdate = true;
				}
			}
		}

		public override bool PreDraw(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
			MysticGlow.DrawMinor(NPC, spriteBatch, screenPos, drawColor, BossColors.Alkonost);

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
