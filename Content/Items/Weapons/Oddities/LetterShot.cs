using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.Reworks;

namespace Wispbound.Content.Items.Weapons.Oddities;

// ai0: the letter; ai1: the word the last letter ends (1-5) plus ten times the flight pattern, 0 for the others;
// ai2: the letter's place in the phrase plus 64 times the phrase length.
public class LetterShot : ModProjectile
{
	// Flight by vowel: A volley, E spiral, I rain, O ring, U wave; none types them out one after another.
	internal enum Flight { Sequence, Volley, Spiral, Rain, Ring, Wave }

	private const float Seek = 640f;
	private bool flying;
	private Flight flight;
	private int launched;

	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 900;
		Projectile.ignoreWater = true;
		Projectile.tileCollide = false;
	}

	// The vowel the phrase starts with, else the one it ends with, else none.
	internal static int PatternOf(string phrase) {
		string letters = new(Array.FindAll(phrase.ToCharArray(), char.IsLetter));
		if (letters.Length == 0) return 0;
		int at = "AEIOU".IndexOf(letters[0]);
		if (at < 0) at = "AEIOU".IndexOf(letters[^1]);
		return at + 1;
	}

	private int Word => (int)Projectile.ai[1] % 10;
	private bool Last => Projectile.ai[1] > 0f;
	private int Slot => (int)Projectile.ai[2] % 64;
	private int Length => Math.Max(1, (int)Projectile.ai[2] / 64);
	private Player Owner => Main.player[Projectile.owner];

	private static readonly Color[] Tints = [Color.White, new(255, 220, 90), new(255, 140, 60), new(130, 170, 255), new(120, 240, 150), new(255, 80, 80)];
	private Color Tint => Tints[Word];

	public override void OnSpawn(IEntitySource source) => PixelFx.Pop(Projectile.Center, Tint, Last ? 1.1f : 0.4f, Last ? 10 : 3);

	public override bool? CanHitNPC(NPC target) => flying ? null : false;

	public override void AI() {
		if (!flying) Wait();
		else Fly();
		Projectile.rotation = flying ? Projectile.rotation + 0.15f : 0f;
	}

	// Over the head in the phrase's order, two rows when it is long; the phrase's last letter sends them all.
	private void Wait() {
		int perRow = 22, row = Slot / perRow, inRow = Math.Min(perRow, Length - row * perRow);
		Vector2 home = Owner.Top + new Vector2((Slot % perRow - (inRow - 1) / 2f) * 12f, -26f - row * 16f + MathF.Sin((Main.GameUpdateCount + Slot * 6) * 0.1f) * 2f);
		Projectile.Center = Vector2.Lerp(Projectile.Center, home, 0.35f);
		Projectile.velocity = Vector2.Zero;
		Projectile.timeLeft = Math.Max(Projectile.timeLeft, 240);
		// A phrase left half typed for three seconds goes out as it is.
		Projectile.localAI[0] = Owner.itemAnimation > 0 ? 0f : Projectile.localAI[0] + 1f;
		if (Last) Launch(Projectile.ai[1] >= 10f ? (Flight)((int)Projectile.ai[1] / 10) : Flight.Sequence);
		else if (!Owner.active || Owner.dead || Owner.HeldItem.type != ModContent.ItemType<Typewriter>() || Projectile.localAI[0] > 180f)
			Launch(Flight.Sequence);
	}

	private void Launch(Flight how) {
		foreach (Projectile other in Main.ActiveProjectiles)
			if (other.owner == Projectile.owner && other.ModProjectile is LetterShot letter && !letter.flying) letter.Go(how);
	}

	private void Go(Flight how) {
		(flying, flight, launched) = (true, how, 0);
		Projectile.timeLeft = 150 + Slot * (how == Flight.Sequence ? 3 : 0);
		Vector2 aim = (Target() is NPC npc ? npc.Center - Owner.Center : new Vector2(Owner.direction, -0.3f)).SafeNormalize(Vector2.UnitX);
		float spread = (Slot - (Length - 1) / 2f) / Math.Max(1, Length);
		Projectile.velocity = how switch {
			Flight.Volley => aim.RotatedBy(spread * 0.9f) * 11f,
			Flight.Spiral => aim.RotatedBy(Slot * 0.6f) * 6f,
			Flight.Rain => new Vector2(spread * 4f, -9f - Slot % 3),
			Flight.Ring => (MathHelper.TwoPi * Slot / Length).ToRotationVector2() * 7f,
			Flight.Wave => aim * 9f,
			_ => Vector2.Zero,
		};
	}

	private void Fly() {
		launched++;
		if (flight == Flight.Sequence && launched == Slot * 3 + 1) Projectile.velocity = (Target() is NPC first ? first.Center - Projectile.Center : new Vector2(Owner.direction, 0f)).SafeNormalize(Vector2.UnitX) * 12f;
		if (flight == Flight.Sequence && launched <= Slot * 3) return;
		if (flight == Flight.Spiral && launched < 20) Projectile.velocity = Projectile.velocity.RotatedBy(0.22f) * 1.04f;
		if (flight == Flight.Rain && launched < 18) Projectile.velocity.Y += 0.6f;
		if (flight == Flight.Wave) Projectile.position += Projectile.velocity.RotatedBy(MathHelper.PiOver2).SafeNormalize(Vector2.Zero) * MathF.Sin(launched * 0.35f + Slot) * 3f;
		if (launched > 12 && Target() is NPC npc) {
			Vector2 want = (npc.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 12f;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.09f);
		}
		PixelFx.Trail(Projectile, Tint, Last ? 1.6f : 0.8f);
	}

	private NPC Target() {
		NPC best = null;
		float near = Seek;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy(Projectile) && Projectile.Distance(npc.Center) is float d && d < near) (best, near) = (npc, d);
		return best;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		PixelFx.Pop(target.Center, Tint, Last ? 2.4f : 0.8f, Last ? 16 : 4);
		if (!Last) return;
		Player owner = Owner;
		var source = Projectile.GetSource_FromThis();
		void Blast(EffectTone tone, int damage) => ReworkEffect.Spawn(owner, source, EffectKind.Nova, tone, target.Center, Vector2.Zero, damage, Projectile.DamageType);
		switch (Typewriter.Words[Word - 1]) {
			case "BANG":
				Blast(EffectTone.Peel, Projectile.damage);
				break;
			case "FIRE":
				target.AddBuff(BuffID.OnFire3, 300);
				Blast(EffectTone.Blood, Projectile.damage / 2);
				break;
			case "ZZZ":
				target.AddBuff(BuffID.Slow, 300);
				target.AddBuff(BuffID.Confused, 180);
				break;
			case "UNDO":
				owner.Heal(15);
				Blast(EffectTone.Violet, Projectile.damage / 2);
				break;
			default:
				target.AddBuff(BuffID.Confused, 120);
				Blast(EffectTone.Blood, Projectile.damage * 2);
				break;
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		Utils.DrawBorderString(Main.spriteBatch, ((char)(int)Projectile.ai[0]).ToString(), Projectile.Center - Main.screenPosition,
			Last ? new Color(255, 200, 90) : Color.White, Last ? 2.2f : 1.2f, 0.5f, 0.5f);
		return false;
	}
}
