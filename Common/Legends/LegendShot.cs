using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Arsenal;
using Wispbound.Content.Projectiles.Legends;

namespace Wispbound.Common.Legends;

// A shot that remembers which of the twelve fired it. Its trail and light live in LegendShot.Draw.cs.
public partial class LegendShot : GlobalProjectile
{
	internal int Weapon;
	private bool hot, orbiting;
	private int bounces;

	public override bool InstancePerEntity => true;

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		// A swing's arc is the blade itself, not a shot.
		if (projectile.ownerHitCheck || source is not EntitySource_ItemUse use || use.Item.ModItem != null || !LegendRules.Is(use.Item.type)) return;
		Weapon = use.Item.type;
		// A minigun run to full heat fires rounds that glow and go through.
		if (Weapon != ItemID.Minishark || use.Player.GetModPlayer<ArsenalPlayer>().Heat < ArsenalRules.Heat / 2 || projectile.penetrate < 1) return;
		hot = true;
		projectile.penetrate += 2;
		projectile.usesLocalNPCImmunity = true;
		projectile.localNPCHitCooldown = 12;
	}

	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter) {
		bitWriter.WriteBit(Weapon != 0);
		bitWriter.WriteBit(hot);
		if (Weapon != 0) binaryWriter.Write((short)Weapon);
	}

	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader) {
		bool tagged = bitReader.ReadBit();
		hot = bitReader.ReadBit();
		if (tagged) Weapon = binaryReader.ReadInt16();
	}

	// Each bounce of a water bolt makes it hit harder.
	public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
		if (Weapon == ItemID.WaterBolt && bounces < 3) {
			bounces++;
			projectile.damage = (int)(projectile.damage * 1.2f);
			projectile.netUpdate = true;
		}
		return true;
	}

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (Weapon == 0) return;
		Player player = Main.player[projectile.owner];
		LegendPlayer legend = player.GetModPlayer<LegendPlayer>();
		legend.Hit(target);
		var source = projectile.GetSource_FromThis();
		switch (Weapon) {
			case ItemID.Starfury:
				legend.Marked = target.whoAmI;
				break;
			case ItemID.BladeofGrass when legend.Third(target):
				Projectile.NewProjectile(source, target.Center, Vector2.Zero, ProjectileID.SporeCloud, damageDone / 2, 0f, player.whoAmI);
				break;
			case ItemID.DemonScythe when !orbiting:
				orbiting = true;
				LegendEffect.Spawn(source, player, LegendEffect.Kind.Scythe, target.Center, Vector2.Zero, damageDone / 3, target.whoAmI);
				break;
			case ItemID.SpaceGun when projectile.ai[2] == 0f && legend.Third(target):
				Chain(source, player, target, damageDone);
				break;
		}
	}

	// The beam leaps from the enemy just burned to the nearest other one.
	private static void Chain(IEntitySource source, Player player, NPC from, int damage) {
		NPC next = null;
		float near = 320f;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = npc.Distance(from.Center);
			if (npc.whoAmI == from.whoAmI || distance >= near || !npc.CanBeChasedBy()) continue;
			(next, near) = (npc, distance);
		}
		if (next == null) return;
		int index = Projectile.NewProjectile(source, from.Center, (next.Center - from.Center).SafeNormalize(Vector2.UnitX) * 14f,
			ProjectileID.GreenLaser, damage, 0f, player.whoAmI, 0f, 0f, 1f);
		if (index >= Main.maxProjectiles) return;
		Projectile beam = Main.projectile[index];
		beam.GetGlobalProjectile<LegendShot>().Weapon = ItemID.SpaceGun;
		beam.netUpdate = true;
		beam.usesLocalNPCImmunity = true;
		beam.localNPCHitCooldown = -1;
		beam.localNPCImmunity[from.whoAmI] = -1;
	}
}
