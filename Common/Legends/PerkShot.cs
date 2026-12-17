using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Legends;

// A shot that remembers which of PerkRules' weapons fired it. Everything that spawns is the owner's doing.
public class PerkShot : GlobalProjectile
{
	private const int Bolts = 180, Blooms = 120;

	internal int Weapon;
	// A tracer (Megashark) or the bee that bursts (Bee Gun).
	private bool marked;
	// Flower petals burn or freeze; a shot spends its trick once.
	private bool petal, spent;
	private int strike;

	public override bool InstancePerEntity => true;

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out PerkShot from)
			&& from.Weapon is ItemID.Vilethorn or ItemID.NimbusRod
			&& projectile.type is ProjectileID.VilethornBase or ProjectileID.VilethornTip or ProjectileID.RainCloudRaining) {
			Weapon = from.Weapon;
			return;
		}
		if (projectile.ownerHitCheck || source is not EntitySource_ItemUse use || use.Item.ModItem != null
			|| !PerkRules.Is(use.Item.type) || !PerkRules.Shoots(use.Item.type)) return;
		Weapon = use.Item.type;
		LegendPlayer legend = use.Player.GetModPlayer<LegendPlayer>();
		if (Weapon == ItemID.Megashark && legend.Tally(Weapon) % 10 == 0 && projectile.penetrate >= 1) {
			marked = true;
			projectile.penetrate++;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 10;
			projectile.netUpdate = true;
		}
		else if (Weapon == ItemID.BeeGun && legend.Tally(Weapon) % 5 == 0) marked = true;
	}

	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter) =>
		bitWriter.WriteBit(marked && Weapon == ItemID.Megashark);

	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader) {
		if (!bitReader.ReadBit()) return;
		(Weapon, marked) = (ItemID.Megashark, true);
	}

	public override void PostAI(Projectile projectile) {
		if (Weapon == ItemID.Megashark && marked && !Main.dedServ) {
			Lighting.AddLight(projectile.Center, 1f, 0.9f, 0.5f);
			for (int i = 0; i < 2; i++)
				Dust.NewDustPerfect(projectile.Center - projectile.velocity * 0.5f * i, DustID.YellowTorch, Vector2.Zero, 0, default, 1.6f).noGravity = true;
		}
		else if (Weapon == ItemID.NimbusRod && projectile.type == ProjectileID.RainCloudRaining && projectile.owner == Main.myPlayer
			&& ++strike >= Bolts) Strike(projectile);
	}

	// The cloud drops a bolt on the nearest enemy beneath it, and tries again soon when there is none.
	private void Strike(Projectile cloud) {
		strike = Bolts - 10;
		NPC below = null;
		float near = 560f;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = npc.Distance(cloud.Center);
			if (npc.Center.Y > cloud.Center.Y && Math.Abs(npc.Center.X - cloud.Center.X) < 160f && distance < near && npc.CanBeChasedBy(cloud)) (below, near) = (npc, distance);
		}
		if (below == null) return;
		strike = 0;
		PerkEffect.Spawn(cloud.GetSource_FromThis(), Main.player[cloud.owner], PerkEffect.Kind.Bolt, cloud.Center + new Vector2(0f, 14f),
			cloud.DirectionTo(below.Center) * 22f, cloud.damage * 2, cloud.DamageType);
	}

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (projectile.owner != Main.myPlayer) return;
		if (petal) target.AddBuff(projectile.type == ProjectileID.BallofFrost ? BuffID.Frostburn : BuffID.OnFire, 120);
		else if (Weapon == ItemID.BeeGun && marked && !spent) {
			spent = true;
			for (int i = 0; i < 4; i++)
				Projectile.NewProjectile(projectile.GetSource_FromThis(), target.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 6f),
					ProjectileID.Bee, Math.Max(1, projectile.damage / 6), 0f, projectile.owner);
			if (Main.dedServ) return;
			for (int i = 0; i < 12; i++)
				Dust.NewDustPerfect(target.Center, i % 2 == 0 ? DustID.Honey : DustID.YellowTorch, Main.rand.NextVector2Circular(4f, 4f), 60, default, 1.5f).noGravity = true;
		}
	}

	public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
		if (projectile.owner != Main.myPlayer || spent) return true;
		Player owner = Main.player[projectile.owner];
		var source = projectile.GetSource_FromThis();
		Vector2 back = -oldVelocity.SafeNormalize(Vector2.UnitY);
		switch (Weapon) {
			case ItemID.CrystalStorm when !PerkEffect.Crowded(owner):
				spent = true;
				for (int i = 0; i < 2; i++)
					PerkEffect.Spawn(source, owner, PerkEffect.Kind.Bit, projectile.Center, back.RotatedByRandom(1.1f) * Main.rand.NextFloat(4f, 7f),
						projectile.damage * 3 / 10, projectile.DamageType, ProjectileID.CrystalStorm, 2f);
				break;
			case ItemID.RainbowRod when !PerkEffect.Crowded(owner):
				spent = true;
				for (int side = -1; side <= 1; side += 2)
					PerkEffect.Spawn(source, owner, PerkEffect.Kind.Bit, projectile.Center, back.RotatedBy(side * 1f) * 7f,
						projectile.damage * 7 / 20, projectile.DamageType, ProjectileID.RainbowRodBullet);
				break;
			case ItemID.GoldenShower when oldVelocity.Y > 1f && !PerkEffect.PuddleNear(owner, projectile.Center):
				spent = true;
				PerkEffect.Spawn(source, owner, PerkEffect.Kind.Puddle, projectile.Center - new Vector2(0f, 4f), Vector2.Zero,
					projectile.damage * 2 / 5, projectile.DamageType);
				break;
		}
		return true;
	}

	public override void OnKill(Projectile projectile, int timeLeft) {
		if (projectile.owner != Main.myPlayer || spent || Weapon == 0) return;
		Player owner = Main.player[projectile.owner];
		var source = projectile.GetSource_FromThis();
		switch (Weapon) {
			case ItemID.MagicMissile:
				spent = true;
				for (int i = 0; i < 3; i++)
					PerkEffect.Spawn(source, owner, PerkEffect.Kind.Missile, projectile.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * 7f,
						projectile.damage * 3 / 20, projectile.DamageType);
				break;
			case ItemID.FlowerofFire or ItemID.FlowerofFrost:
				spent = true;
				Scatter(projectile);
				break;
			case ItemID.BubbleGun:
				Pop(projectile, owner);
				break;
			case ItemID.Vilethorn:
				Bloom(projectile, owner);
				break;
		}
	}

	private static void Scatter(Projectile ball) {
		for (int i = 0; i < 2; i++) {
			int index = Projectile.NewProjectile(ball.GetSource_FromThis(), ball.Center,
				new Vector2(Main.rand.NextFloat(-3f, 3f), -Main.rand.NextFloat(2f, 5f)), ball.type, Math.Max(1, ball.damage * 3 / 10), 0f, ball.owner);
			if (index >= Main.maxProjectiles) continue;
			Main.projectile[index].GetGlobalProjectile<PerkShot>().petal = true;
			Main.projectile[index].timeLeft = 40;
		}
		if (Main.dedServ) return;
		for (int i = 0; i < 8; i++)
			Dust.NewDustPerfect(ball.Center, ball.type == ProjectileID.BallofFrost ? DustID.IceTorch : DustID.Torch,
				Main.rand.NextVector2Circular(4f, 4f), 60, default, 1.6f).noGravity = true;
	}

	// A bubble that pops takes the ones close to it along, each with a small burst of its own.
	private void Pop(Projectile bubble, Player owner) {
		spent = true;
		foreach (Projectile other in Main.ActiveProjectiles) {
			if (other.owner != bubble.owner || other.whoAmI == bubble.whoAmI || other.Distance(bubble.Center) > 90f
				|| !other.TryGetGlobalProjectile(out PerkShot near) || near.Weapon != ItemID.BubbleGun || near.spent) continue;
			other.netUpdate = true;
			PerkEffect.Spawn(bubble.GetSource_FromThis(), owner, PerkEffect.Kind.Burst, other.Center, Vector2.Zero,
				other.damage * 2 / 5, other.DamageType, PerkEffect.Pop);
			other.Kill();
		}
	}

	// The farthest piece of the thorn is its tip: when the growth ends, side thorns leave from there.
	private static void Bloom(Projectile piece, Player owner) {
		LegendPlayer legend = owner.GetModPlayer<LegendPlayer>();
		if (Main.GameUpdateCount - legend.BloomAt < Blooms || PerkEffect.Crowded(owner)) return;
		Vector2 tip = piece.Center;
		foreach (Projectile other in Main.ActiveProjectiles)
			if (other.owner == piece.owner && other.TryGetGlobalProjectile(out PerkShot p) && p.Weapon == ItemID.Vilethorn
				&& other.Distance(owner.Center) > tip.Distance(owner.Center)) tip = other.Center;
		legend.BloomAt = Main.GameUpdateCount;
		Vector2 along = (tip - owner.Center).SafeNormalize(Vector2.UnitX);
		for (int side = -1; side <= 1; side += 2)
			PerkEffect.Spawn(piece.GetSource_FromThis(), owner, PerkEffect.Kind.Bit, tip, along.RotatedBy(side * 1.3f) * 6f,
				piece.damage * 7 / 20, piece.DamageType, ProjectileID.VilethornBase);
	}
}
