using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Marble.Innocent;

namespace Wispbound.Content.Items.Marble;

// Athena's veil: a steady stream of piercing gold threads at the cursor; every fifth cast it lets loose two spectral
// snakes that hunt foes for a while, slowing them or turning them to stone for a moment.
public class AthenaVeil : ModItem
{
	private const int SnakeEvery = 5;
	private int casts;

	public override void SetDefaults() {
		Item.width = 48;
		Item.height = 64;
		Item.damage = 26;
		Item.DamageType = DamageClass.Magic;
		Item.mana = 5;
		Item.useTime = Item.useAnimation = 9;
		Item.autoReuse = true;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.noUseGraphic = true;
		Item.noMelee = true;
		Item.knockBack = 2f;
		Item.shoot = ModContent.ProjectileType<AthenaThread>();
		Item.shootSpeed = 15f;
		Item.UseSound = SoundID.Item8 with { Pitch = 0.4f, Volume = 0.6f };
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 5);
	}

	public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		// The veil itself is drawn in the hand while casting (AthenaVeilHeld), shaken with every cast.
		if (player.ownedProjectileCounts[ModContent.ProjectileType<AthenaVeilHeld>()] == 0)
			Projectile.NewProjectile(source, player.Center, Vector2.Zero, ModContent.ProjectileType<AthenaVeilHeld>(), 0, 0f, player.whoAmI);
		Vector2 from = player.Center + velocity.SafeNormalize(Vector2.UnitX) * 30f;
		Projectile.NewProjectile(source, from, velocity.RotatedByRandom(0.05f), type, damage, knockback, player.whoAmI);
		if (++casts % SnakeEvery == 0)
			for (int side = -1; side <= 1; side += 2)
				Projectile.NewProjectile(source, from, velocity.RotatedBy(side * 0.9f) * 0.5f, ModContent.ProjectileType<AthenaSnake>(), damage * 2, knockback, player.whoAmI);
		return false;
	}
}

// The veil in the caster's hand: held out toward the cursor and shaken hard on each cast, scattering gold motes.
public class AthenaVeilHeld : ModProjectile
{
	public override string Texture => "Wispbound/Content/Items/Marble/AthenaVeil";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.friendly = false;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = 2;
	}

	public override bool? CanDamage() => false;

	public override void AI() {
		Player player = Main.player[Projectile.owner];
		if (!player.active || player.dead || player.itemAnimation <= 0 || player.HeldItem.type != ModContent.ItemType<AthenaVeil>()) {
			Projectile.Kill();
			return;
		}
		Projectile.timeLeft = 2;
		player.heldProj = Projectile.whoAmI;
		float aim = player.whoAmI == Main.myPlayer ? (Main.MouseWorld - player.MountedCenter).ToRotation() : (player.direction > 0 ? 0f : MathHelper.Pi);
		if (player.whoAmI == Main.myPlayer && Projectile.localAI[1] != aim) { Projectile.localAI[1] = aim; Projectile.netUpdate = true; }
		aim = Projectile.localAI[1];
		player.ChangeDir(System.Math.Cos(aim) >= 0 ? 1 : -1);
		// The shake: a quick snap each time a cast leaves (once per use cycle), easing out before the next.
		float cycle = player.itemAnimation / (float)player.itemAnimationMax;
		float shake = System.MathF.Sin(cycle * MathHelper.TwoPi * 2f) * 0.45f * cycle;
		float arm = aim - MathHelper.PiOver2 + shake * 0.5f;
		player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, arm);
		Projectile.Center = player.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, arm);
		Projectile.rotation = shake;
		Projectile.spriteDirection = player.direction;
		if (!Main.dedServ && player.itemAnimation == player.itemAnimationMax - 1)
			for (int i = 0; i < 3; i++)
				new WispOrbParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(-14f, 14f), Main.rand.NextFloat(4f, 40f)),
					new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 0.5f)), LastInnocent.GoldLight, 2.5f, 18).Emit();
	}

	// Hung from the hand by its clasp (the top of the art), so it swings from there.
	public override bool PreDraw(ref Color lightColor) {
		Microsoft.Xna.Framework.Graphics.Texture2D tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
		Vector2 at = Projectile.Center - Main.screenPosition;
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		Main.spriteBatch.Draw(tex, at, null, Color.Lerp(lightColor, Color.White, 0.4f), Projectile.rotation, new Vector2(tex.Width * 0.5f, 4f), 1f,
			Projectile.spriteDirection < 0 ? Microsoft.Xna.Framework.Graphics.SpriteEffects.FlipHorizontally : Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0f);
		return false;
	}
}

// A thread of the veil's gold light: fast, stops at the first foe, leaves a short streak.
public class AthenaThread : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_14";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 60;
		Projectile.extraUpdates = 1;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Lighting.AddLight(Projectile.Center, 0.5f, 0.42f, 0.2f);
		if (!Main.dedServ && Projectile.timeLeft % 3 == 0)
			new WispOrbParticle(Projectile.Center, -Projectile.velocity * 0.05f, LastInnocent.GoldLight, 2f, 10).Emit();
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ) return;
		for (int i = 0; i < 3; i++)
			new SparkParticle(Projectile.Center, Main.rand.NextVector2Circular(3f, 3f), LastInnocent.GoldLight, 0.5f, 12).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		Vector2 tail = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.UnitX) * 22f;
		PixelShapes.Line(Main.spriteBatch, tail, Projectile.Center, LastInnocent.GoldLight with { A = 0 } * 0.8f);
		PixelShapes.Disc(Main.spriteBatch, Projectile.Center, 3f, Color.White with { A = 0 });
		return false;
	}
}

// A spectral marble snake: it hunts the nearest foe for a few seconds; a bite slows it, or petrifies an ordinary foe.
public class AthenaSnake : ModProjectile
{
	public override string Texture => LastInnocent.Art + "InnocentSnake";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 30;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 180;
	}

	public override void AI() {
		NPC best = null;
		float bestDist = 700f * 700f;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (!npc.CanBeChasedBy()) continue;
			float d = npc.DistanceSQ(Projectile.Center);
			if (d < bestDist) { bestDist = d; best = npc; }
		}
		Vector2 want = best != null ? Projectile.DirectionTo(best.Center) * 11f : Projectile.velocity.SafeNormalize(Vector2.UnitX) * 8f;
		// A slithering line: the wanted heading wavers side to side.
		want = want.RotatedBy(System.MathF.Sin(Projectile.timeLeft * 0.25f) * 0.35f);
		Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.08f);
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		Lighting.AddLight(Projectile.Center, 0.45f, 0.4f, 0.25f);
		if (!Main.dedServ && Projectile.timeLeft % 2 == 0)
			new WispOrbParticle(Projectile.Center, -Projectile.velocity * 0.05f, LastInnocent.GoldLight, 2.5f, 16).Emit();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (!target.boss && Main.rand.NextBool(3)) target.AddBuff(ModContent.BuffType<Petrified>(), 45);
		else target.AddBuff(BuffID.Slow, 180);
		if (!Main.dedServ) new RingParticle(target.Center, LastInnocent.GoldLight, 8f, 50f, 12).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		Microsoft.Xna.Framework.Graphics.Texture2D tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
		int h = tex.Height / 4;
		Rectangle source = new(0, 0, tex.Width, h);
		Vector2 at = Projectile.Center - Main.screenPosition;
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		float alpha = System.Math.Min(1f, Projectile.timeLeft / 20f);
		// Spectral: a gold glow copy behind a pale see-through body.
		Main.spriteBatch.Draw(tex, at, source, LastInnocent.GoldLight with { A = 0 } * (0.6f * alpha), Projectile.rotation, source.Size() * 0.5f, 1f,
			Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0f);
		Main.spriteBatch.Draw(tex, at, source, Color.White * (0.55f * alpha), Projectile.rotation, source.Size() * 0.5f, 1f,
			Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0f);
		return false;
	}
}

// A phantom of the Innocent's spear: shows its lane for a moment, then drops point first onto the spot marked by ai[0]
// (the cursor's height when cast) and bursts there. Pierces everything in its path.
public class AthenaSpear : ModProjectile
{
	private const int Tell = 14;
	public override string Texture => LastInnocent.Art + "InnocentSpear";
	private float Age => Projectile.localAI[0];

	public override void SetDefaults() {
		Projectile.width = 24;
		Projectile.height = 90;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 60;
	}

	public override bool? CanDamage() => Age >= Tell ? null : false;

	public override void AI() {
		Projectile.localAI[0]++;
		Projectile.velocity = Age >= Tell ? new Vector2(0f, 30f) : Vector2.Zero;
		if (Age >= Tell && Projectile.Center.Y >= Projectile.ai[0]) Projectile.Kill();
		if (!Main.dedServ && Age >= Tell) new WispOrbParticle(Projectile.Center, Vector2.Zero, LastInnocent.GoldLight, 3f, 12).Emit();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (!target.boss) target.AddBuff(ModContent.BuffType<Petrified>(), 40);
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Item70 with { Pitch = 0.3f, Volume = 0.7f }, Projectile.Center);
		new RingParticle(Projectile.Center, LastInnocent.GoldLight, 10f, 90f, 16).Emit();
		for (int i = 0; i < 8; i++)
			new SparkParticle(Projectile.Center, Main.rand.NextVector2Circular(5f, 5f), LastInnocent.GoldLight, 0.7f, 18).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Age < Tell)
			Common.Vfx.WarnLine.Draw(Main.spriteBatch, Projectile.Center - Main.screenPosition, new Vector2(Projectile.Center.X, Projectile.ai[0]) - Main.screenPosition,
				LastInnocent.GoldLight, Age / Tell, Common.Vfx.WarnStyle.Lane);
		Microsoft.Xna.Framework.Graphics.Texture2D tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
		Vector2 at = Projectile.Center - Main.screenPosition;
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		float alpha = System.Math.Min(1f, Age / 6f) * 0.85f;
		Main.spriteBatch.Draw(tex, at, null, Color.White * alpha, MathHelper.Pi, tex.Size() * 0.5f, 1f, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0f);
		return false;
	}
}
