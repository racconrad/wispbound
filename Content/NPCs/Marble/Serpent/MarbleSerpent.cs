using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Marble;

namespace Wispbound.Content.NPCs.Marble.Serpent;

// A carved serpent that burrows through the marble. It rattles before striking: either a straight lunge or a spray of chips.
public class MarbleSerpentHead : WormHead
{
	private const int Prowling = 0, Lunging = 1, Spitting = 2;
	private const int ProwlTicks = 210, WarnTicks = 40, DashTicks = 34;

	private ref float State => ref NPC.ai[2];
	private ref float Timer => ref NPC.ai[3];

	public override int BodyType => ModContent.NPCType<MarbleSerpentBody>();

	public override int TailType => ModContent.NPCType<MarbleSerpentTail>();

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 2;

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.DiggerHead);
		NPC.aiStyle = -1;
		NPC.width = NPC.height = 26;
		NPC.damage = 60;
		NPC.defense = 16;
		NPC.lifeMax = 500;
		NPC.value = Item.buyPrice(silver: 15);
		NPC.HitSound = SoundID.Tink;
		NPC.DeathSound = SoundID.Shatter;
	}

	public override void Init() {
		MinSegmentLength = 10;
		MaxSegmentLength = 14;
		CanFly = false;
		Shape(this);
	}

	internal static void Shape(Worm worm) {
		worm.MoveSpeed = 8f;
		worm.Acceleration = 0.1f;
	}

	public override void AI() {
		if (!NPC.HasValidTarget) return;
		Player target = Main.player[NPC.target];
		Timer++;
		Vector2 aim = NPC.DirectionTo(target.Center);
		if (State == Prowling) {
			if (Timer < ProwlTicks || Main.netMode == NetmodeID.MultiplayerClient || NPC.Distance(target.Center) > 560f
				|| !Collision.CanHitLine(NPC.Center, 1, 1, target.Center, 1, 1)) return;
			State = Main.rand.NextBool() ? Lunging : Spitting;
			Timer = 0;
			NPC.netUpdate = true;
			return;
		}
		if (Timer == 1) SoundEngine.PlaySound(SoundID.Item69 with { Pitch = 0.7f }, NPC.Center);
		if (Timer <= WarnTicks) {
			// It rears back toward its prey, shaking.
			NPC.velocity = Vector2.Lerp(NPC.velocity, -aim * 1.5f, 0.15f) + Main.rand.NextVector2Circular(0.6f, 0.6f);
			NPC.rotation = aim.ToRotation() + MathHelper.PiOver2;
			Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.GoldFlame, 0f, 0f, 100).noGravity = true;
			return;
		}
		if (State == Lunging) Lunge(aim);
		else Spit(aim);
	}

	private void Lunge(Vector2 aim) {
		if (Timer == WarnTicks + 1) {
			NPC.velocity = aim * 15f;
			SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.8f, Volume = 0.5f }, NPC.Center);
		}
		else NPC.velocity *= 0.985f;
		NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
		Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Marble).velocity *= 0.3f;
		if (Timer >= WarnTicks + DashTicks) Rest();
	}

	private void Spit(Vector2 aim) {
		NPC.velocity *= 0.92f;
		NPC.rotation = aim.ToRotation() + MathHelper.PiOver2;
		int since = (int)Timer - WarnTicks - 1;
		if (since % 14 == 0) {
			SoundEngine.PlaySound(SoundID.Item17 with { Pitch = -0.2f }, NPC.Center);
			if (Main.netMode != NetmodeID.MultiplayerClient)
				for (int i = -1; i <= 1; i++)
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + aim * 20f, aim.RotatedBy(i * 0.22f) * 8f,
						ModContent.ProjectileType<MarbleShard>(), NPC.GetAttackDamage_ForProjectiles(24f, 19f), 1f, Main.myPlayer, -1f);
		}
		if (since >= 28) Rest();
	}

	private void Rest() {
		State = Prowling;
		Timer = 0;
		NPC.netUpdate = true;
	}

	// The jaws open when it strikes or the prey is within reach.
	public override void FindFrame(int frameHeight) {
		bool biting = !NPC.IsABestiaryIconDummy && (State != Prowling
			|| NPC.HasValidTarget && NPC.Distance(Main.player[NPC.target].Center) < 160f);
		NPC.frame.Y = biting ? frameHeight : 0;
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
		SerpentArt.Draw(NPC, spriteBatch, screenPos, drawColor, 20f);

	public override void HitEffect(NPC.HitInfo info) => SerpentArt.Crumble(NPC);

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) => bestiaryEntry.Info.AddRange([
		BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Marble,
		new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.MarbleSerpentHead"),
	]);

	public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
		Main.hardMode && spawnInfo.Marble && !spawnInfo.PlayerInTown && !spawnInfo.Invasion && !NPC.AnyNPCs(Type) ? 0.08f : 0f;

	public override void ModifyNPCLoot(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(ItemID.MarbleBlock, 1, 15, 30));
}
