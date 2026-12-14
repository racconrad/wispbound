using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Fae.Unseelie;

namespace Wispbound.Content.NPCs.Fae.Unseelie;

public class ShroudFae : UnseelieFaeBase
{
	private const float RevealDist = 240f; // 15 tiles
	private const float FullDist = 192f;   // 12 tiles

	protected override Color GlowColor => new(150, 170, 235);
	protected override int AccessoryDropType => ModContent.ItemType<ShroudVeil>();
	protected override float HoverSpeed => 3.6f;
	protected override float ChargeSpeed => 8.2f;

	// Ambush: as it winds up it slips behind its prey.
	protected override void PostUnseelieAI(Player target) {
		if (NPC.ai[0] != 121f || Main.netMode == NetmodeID.MultiplayerClient) return;
		NPC.Center = target.Center + new Vector2(-target.direction * 170f, -40f);
		NPC.velocity = Vector2.Zero;
		NPC.netUpdate = true;
	}
	protected override bool EmitLightAndDust => Main.netMode != NetmodeID.Server && LocalVisibility() > 0.05f;

	public override void SetDefaults() {
		base.SetDefaults();
		NPC.lifeMax = 95;
		NPC.damage = 36;
		NPC.defense = 10;
		NPC.knockBackResist = 0.4f;
		NPC.noTileCollide = true;
		NPC.value = Item.buyPrice(silver: 3, copper: 20);
	}

	private float LocalVisibility() {
		if (Main.netMode == NetmodeID.Server || Main.LocalPlayer == null)
			return 0f;
		float d = Vector2.Distance(NPC.Center, Main.LocalPlayer.Center);
		if (d >= RevealDist)
			return 0f;
		return d <= FullDist ? 1f : (RevealDist - d) / (RevealDist - FullDist);
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		float vis = LocalVisibility();
		if (vis <= 0.01f)
			return false;
		Texture2D tex = TextureAssets.Npc[Type].Value;
		Vector2 origin = NPC.frame.Size() * 0.5f;
		SpriteEffects fx = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		Color col = Color.Lerp(drawColor, Color.White, 0.55f) * vis;
		spriteBatch.Draw(tex, NPC.Center - screenPos, NPC.frame, col, NPC.rotation, origin, NPC.scale, fx, 0f);
		Texture2D glow = ModContent.Request<Texture2D>(Texture + "_Glow").Value;
		spriteBatch.Draw(glow, NPC.Center - screenPos, NPC.frame, Color.White * vis, NPC.rotation, origin, NPC.scale, fx, 0f);
		return false;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
		spawnInfo.Player.ZoneDungeon && !spawnInfo.PlayerSafe && !spawnInfo.Invasion ? 0.07f : 0f;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
		bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
			BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon,
			new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.ShroudFae"),
		});
	}

	// dark smoke that hides her
	protected override void ElementMote(Vector2 at) =>
		new Common.Vfx.Kit.SmokeParticle(at, new Vector2(0f, -0.4f), new Color(16, 14, 30), 0.4f, 1.2f, 40).Emit();
}
