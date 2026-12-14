using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Weapons.Desert;

namespace Wispbound.Content.Projectiles.Desert;

// Arrows of the Mirage Bow: the real one glints turquoise, the mirage ones are wavering sand.
public sealed class MirageArrows : GlobalProjectile
{
	private static readonly Color Sand = new(232, 192, 128);
	private static readonly Color Glint = new(48, 253, 255);
	public override bool InstancePerEntity => true;
	internal bool Mirage;
	private bool fromBow;
	private bool born;

	public override void OnSpawn(Projectile projectile, IEntitySource source) =>
		fromBow = source is EntitySource_ItemUse { Item.ModItem: MirageBow };

	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter) {
		bitWriter.WriteBit(fromBow);
		bitWriter.WriteBit(Mirage);
	}

	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader) {
		fromBow = bitReader.ReadBit();
		Mirage = bitReader.ReadBit();
	}

	public override void PostAI(Projectile projectile) {
		if (!fromBow || Main.dedServ) return;
		if (!born) {
			born = true;
			new RingParticle(projectile.Center, Mirage ? Sand : Glint, 3f, Mirage ? 26f : 16f, 14, aspect: new Vector2(0.45f, 1.3f),
				rotation: projectile.velocity.ToRotation()).Emit();
			if (Mirage) FlakeParticle.Spray(Flake.Grain, projectile.Center, Sand, 10, 2.5f, -0.08f);
		}
		if (Main.rand.NextBool(3))
			FlakeParticle.Spawn(Flake.Grain, projectile.Center, projectile.velocity * 0.05f, Mirage ? Sand : Glint, 18,
				Mirage ? 0.06f : 0f);
	}

	public override Color? GetAlpha(Projectile projectile, Color lightColor) =>
		fromBow && Mirage ? new Color(255, 225, 160) * 0.55f : null;

	public override bool PreDraw(Projectile projectile, ref Color lightColor) {
		if (!fromBow) return true;
		Vector2 back = -projectile.velocity.SafeNormalize(Vector2.UnitX);
		Vector2 side = back.RotatedBy(MathHelper.PiOver2);
		Vector2 from = projectile.Center;
		for (int i = 1; i <= 6; i++) {
			float wave = Mirage ? MathF.Sin(Main.GameUpdateCount * 0.4f + i * 1.3f) * 3f : 0f;
			Vector2 to = projectile.Center + back * (i * 7f) + side * wave;
			PixelShapes.Line(Main.spriteBatch, from, to, (Mirage ? Sand : Glint) * (0.7f * (1f - i / 7f)));
			from = to;
		}
		return true;
	}

	public override void OnKill(Projectile projectile, int timeLeft) {
		if (fromBow && !Main.dedServ)
			FlakeParticle.Spray(Flake.Grain, projectile.Center, Sand, Mirage ? 10 : 5, 3f, 0.18f);
	}
}
