using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Weapons;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Prism;

public class SproutStaff : MinionStaff
{
	public override Mark Mark => Mark.Spore;
	protected override int BuffType => ModContent.BuffType<SproutBuff>();
	protected override int MinionType => ModContent.ProjectileType<SproutMinion>();

	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 48;
		Item.knockBack = 3f;
		Item.rare = ItemRarityID.Lime;
		Item.value = Item.sellPrice(gold: 10);
	}
}

public class SproutBuff : ModBuff
{
	public override string Texture => "Terraria/Images/Buff_" + BuffID.Regeneration;

	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<SproutMinion>()] > 0) player.buffTime[buffIndex] = 18000;
		else {
			player.DelBuff(buffIndex);
			buffIndex--;
		}
	}
}

// Heads grow with kills (up to three) and reset when the plant is gone.
public class SproutPlayer : ModPlayer
{
	public int Heads = 1;

	public override void PostUpdate() {
		if (Player.ownedProjectileCounts[ModContent.ProjectileType<SproutMinion>()] == 0) Heads = 1;
	}
}

public class SproutMinion : ModProjectile
{
	private const float Range = 600f, Inertia = 16f;
	public override string Texture => "Terraria/Images/Item_" + ItemID.Daybloom;

	public override void SetStaticDefaults() {
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
		ProjectileID.Sets.CultistIsResistantTo[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 26;
		Projectile.tileCollide = false;
		Projectile.friendly = true;
		Projectile.minion = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 1f;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 26;
	}

	public override bool? CanCutTiles() => false;

	public override bool MinionContactDamage() => true;

	private SproutPlayer Plant => Main.player[Projectile.owner].GetModPlayer<SproutPlayer>();

	// ai0 carries the head count so other clients draw it too.
	private int Heads => System.Math.Max(1, (int)Projectile.ai[0]);

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!Minions.Keep(Projectile, ModContent.BuffType<SproutBuff>())) return;
		if (Projectile.owner == Main.myPlayer && Projectile.ai[0] != Plant.Heads) {
			Projectile.ai[0] = Plant.Heads;
			Projectile.netUpdate = true;
		}
		NPC target = Minions.Target(Projectile, Projectile.Center, Range, Range * 1.5f, n => n.Distance(owner.Center) < Range * 1.5f);
		Projectile.localAI[0] = target != null ? 1f : 0f;
		Vector2 goal = target?.Center ?? owner.Center + new Vector2(-owner.direction * (44f + 22f * Projectile.minionPos), -52f + System.MathF.Sin(Main.GameUpdateCount * 0.06f) * 6f);
		Vector2 toGoal = goal - Projectile.Center;
		if (toGoal.Length() > 1600f && Projectile.owner == Main.myPlayer) {
			Projectile.Center = owner.Center;
			Projectile.velocity = Vector2.Zero;
			Projectile.netUpdate = true;
		}
		float speed = target != null ? 12f : System.Math.Min(9f, toGoal.Length() * 0.12f);
		Projectile.velocity = (Projectile.velocity * (Inertia - 1f) + toGoal.SafeNormalize(Vector2.Zero) * speed) / Inertia;
		Projectile.rotation = Projectile.velocity.X * 0.05f;
		Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.3f);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 1f + 0.3f * (Plant.Heads - 1);

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (target.life <= 0 && Plant.Heads < 3) Plant.Heads++;
	}

	// Each head is a snatcher on a stalk; the mouths work while there is prey.
	public override bool PreDraw(ref Color lightColor) {
		Main.instance.LoadNPC(NPCID.Snatcher);
		Microsoft.Xna.Framework.Graphics.Texture2D texture = Terraria.GameContent.TextureAssets.Npc[NPCID.Snatcher].Value;
		int frames = System.Math.Max(1, Main.npcFrameCount[NPCID.Snatcher]);
		Microsoft.Xna.Framework.Rectangle frame = texture.Frame(1, frames, 0, Projectile.localAI[0] > 0f ? (int)(Main.GameUpdateCount / 6 % (ulong)frames) : 0);
		Vector2 root = Projectile.Center + new Vector2(0f, 14f) - Main.screenPosition;
		var flip = Projectile.velocity.X < 0f ? Microsoft.Xna.Framework.Graphics.SpriteEffects.FlipHorizontally : Microsoft.Xna.Framework.Graphics.SpriteEffects.None;
		for (int i = 0; i < Heads; i++) {
			Vector2 at = Projectile.Center + new Vector2((i - (Heads - 1) / 2f) * 18f, -System.Math.Abs(i - 1) * 6f) - Main.screenPosition;
			Common.Vfx.PixelFx.Line(Main.spriteBatch, root, at, new Color(40, 120, 50), new Color(90, 190, 70));
			Main.EntitySpriteDraw(texture, at, frame, Color.White, Projectile.rotation, frame.Size() / 2f, 1f, flip);
		}
		return false;
	}
}
