using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Reworks;

/// <summary>Remembers which reworked weapon a shot came from, so it can behave as that weapon's.</summary>
public partial class ReworkShot : GlobalProjectile
{
	private const int Bounces = 3, Turn = 45;

	internal int Weapon;
	private int age, bounces;

	public override bool InstancePerEntity => true;

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (projectile.owner != Main.myPlayer || source is not EntitySource_ItemUse use || !ReworkRules.Reworked(use.Item) || !ReworkRules.On(use.Item.type)) return;
		Weapon = ReworkRules.IsShortsword(use.Item) ? use.Item.type | Short : ReworkRules.Twin(use.Item);
		Launch(projectile, use.Player);
	}

	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter) {
		bitWriter.WriteBit(Weapon != 0);
		if (Weapon != 0) binaryWriter.Write(Weapon);
	}

	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader) {
		if (bitReader.ReadBit()) Weapon = binaryReader.ReadInt32();
	}

	// From the time the shot has flown, which every client counts alike.
	private static float Grown(Projectile projectile) =>
		Math.Min(2f, 1f + 0.02f * (ContentSamples.ProjectilesByType[projectile.type].timeLeft - projectile.timeLeft));

	public override void PostAI(Projectile projectile) {
		if (Weapon == 0) return;
		age++;
		if (Weapon is ItemID.SnowballCannon) projectile.scale = Grown(projectile);
		// The planes come back for a second pass.
		if (Weapon is ItemID.PaperAirplaneA or ItemID.PaperAirplaneB && age == Turn) {
			projectile.velocity.X = -projectile.velocity.X;
			projectile.velocity.Y = -2f;
			projectile.direction = -projectile.direction;
		}
		if (!Main.dedServ) Trail(projectile);
	}

	// A red ryder pellet ricochets, and each bounce makes it likelier to sting.
	public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
		if (Weapon != ItemID.RedRyder || bounces >= Bounces) return true;
		bounces++;
		if (projectile.velocity.X != oldVelocity.X) projectile.velocity.X = -oldVelocity.X;
		if (projectile.velocity.Y != oldVelocity.Y) projectile.velocity.Y = -oldVelocity.Y;
		for (int i = 0; i < 6; i++) Dust.NewDust(projectile.position, projectile.width, projectile.height, DustID.Copper);
		return false;
	}

	// The sandgun no longer leaves a block where it lands.
	public override bool PreKill(Projectile projectile, int timeLeft) {
		if (Weapon != ItemID.Sandgun) return true;
		for (int i = 0; i < 18; i++)
			Dust.NewDustPerfect(projectile.Center, DustID.Sand, Main.rand.NextVector2Circular(5f, 5f), 60, default, 1.3f).noGravity = true;
		return false;
	}
}
