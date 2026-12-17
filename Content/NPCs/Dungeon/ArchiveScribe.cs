using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Structures;
using Wispbound.Common.Vfx;
using Wispbound.Content.Items.Keepers;
using Wispbound.Content.Projectiles.Dungeon;

namespace Wispbound.Content.NPCs.Dungeon;

// A hooded scribe from the Librarian's atlas. It walks like a fighter; in range it raises its quill staff, then throws one quill.
// Frames (6 per row): 0 idle, 1 walk, 2 raise, 3 throw, 4 unused, 5 collapse.
public class ArchiveScribe : ModNPC
{
	private enum Act : byte { Walk, Raise, Throw, Collapse }

	private const int RaiseTicks = 48, ThrowTicks = 24, ReleaseAt = 12, CollapseTicks = 36, Gap = 150, Range = 340;
	private Act act;
	private int timer, cooldown = Gap / 2;

	public override void SetStaticDefaults() {
		Main.npcFrameCount[Type] = 36;
		NPCID.Sets.NPCBestiaryDrawModifiers drawing = new() { Velocity = 1f };
		NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawing);
	}

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.AngryBones);
		AIType = NPCID.AngryBones;
		NPC.width = 32;
		NPC.height = 56;
		NPC.lifeMax = 520;
		NPC.damage = 55;
		NPC.defense = 18;
		NPC.knockBackResist = 0.4f;
		NPC.value = Item.buyPrice(gold: 1);
		NPC.HitSound = SoundID.NPCHit2;
		NPC.DeathSound = SoundID.NPCDeath2;
		// The game draws an NPC 4 px below its hitbox; the art already ends on the feet.
		DrawOffsetY = -4;
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write((byte)act);
		writer.Write(timer);
		writer.Write(cooldown);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		act = (Act)reader.ReadByte();
		timer = reader.ReadInt32();
		cooldown = reader.ReadInt32();
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) => act != Act.Collapse;

	// The killing blow starts the collapse; the end of it kills for real, so the loot drops once.
	public override bool CheckDead() {
		if (act == Act.Collapse) return timer >= CollapseTicks;
		NPC.life = 1;
		NPC.dontTakeDamage = true;
		if (Main.netMode != NetmodeID.MultiplayerClient) Begin(Act.Collapse);
		return false;
	}

	private void Begin(Act next) {
		act = next;
		timer = 0;
		NPC.netUpdate = true;
	}

	public override bool PreAI() {
		bool authority = Main.netMode != NetmodeID.MultiplayerClient;
		if (act == Act.Walk) {
			cooldown--;
			if (authority && cooldown <= 0 && NPC.HasValidTarget) {
				Player target = Main.player[NPC.target];
				if (NPC.WithinRange(target.Center, Range) && Collision.CanHitLine(NPC.Center, 1, 1, target.Center, 1, 1)) {
					NPC.direction = target.Center.X < NPC.Center.X ? -1 : 1;
					Begin(Act.Raise);
				}
			}
			return true;
		}
		timer++;
		NPC.velocity.X *= 0.8f;
		NPC.velocity.Y = System.Math.Min(NPC.velocity.Y + 0.3f, 10f);
		if (!authority) return false;
		if (act == Act.Raise && timer >= RaiseTicks) Begin(Act.Throw);
		else if (act == Act.Throw) {
			if (timer == ReleaseAt) Fire();
			if (timer >= ThrowTicks) {
				cooldown = Gap + Main.rand.Next(60);
				Begin(Act.Walk);
			}
		}
		else if (act == Act.Collapse && timer >= CollapseTicks) {
			NPC.life = 0;
			NPC.checkDead();
		}
		return false;
	}

	private void Fire() {
		if (!NPC.HasValidTarget) return;
		Vector2 muzzle = NPC.Center + new Vector2(NPC.direction * 26f, -10f);
		Vector2 aim = (Main.player[NPC.target].Center - muzzle).SafeNormalize(Vector2.UnitX * NPC.direction) * 9f;
		Projectile.NewProjectile(NPC.GetSource_FromAI(), muzzle, aim, ModContent.ProjectileType<QuillBolt>(),
			NPC.GetAttackDamage_ForProjectiles(45f, 36f), 1f, Main.myPlayer);
		if (Main.netMode != NetmodeID.Server) {
			SoundEngine.PlaySound(SoundID.Item8 with { Pitch = 0.4f }, muzzle);
			PixelFx.Pop(muzzle, new Color(190, 240, 255), 0.7f, 6);
		}
	}

	// The art faces right and an NPC's sprite faces left by default, so the flip is the opposite of its direction.
	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = -NPC.direction;
		int frame;
		if (act == Act.Collapse) frame = 30 + System.Math.Min(5, timer * 6 / CollapseTicks);
		else if (act == Act.Raise) frame = 12 + System.Math.Min(5, timer / 8);
		else if (act == Act.Throw) frame = 18 + System.Math.Min(5, timer / 4);
		else {
			NPC.frameCounter++;
			bool walking = System.Math.Abs(NPC.velocity.X) > 0.4f;
			frame = (walking ? 6 : 0) + (int)(NPC.frameCounter / (walking ? 6 : 10)) % 6;
		}
		NPC.frame.Y = frame * frameHeight;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LibrarianPage>(), 3, 1, 2));

	// Only after Plantera, and four times as often in the library where its master sits.
	public override float SpawnChance(NPCSpawnInfo spawnInfo) {
		if (spawnInfo.PlayerSafe || spawnInfo.Water || spawnInfo.Invasion || !NPC.downedPlantBoss || !spawnInfo.Player.ZoneDungeon)
			return 0f;
		return StructureRooms.At(spawnInfo.Player.Center) == RoomKind.Library ? 0.32f : 0.08f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.ArchiveScribe"),
		});
	}
}
