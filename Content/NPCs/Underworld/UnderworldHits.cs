using System.Collections.Generic;
using System.Numerics;
using Vector2 = Microsoft.Xna.Framework.Vector2;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Weapons.Underworld;
using Wispbound.Content.Projectiles.Underworld;

namespace Wispbound.Content.NPCs.Underworld;

public class UnderworldHits : GlobalNPC
{
	public override bool InstancePerEntity => true;
	internal ulong CauterizeThrough;
	private ulong streamTick;
	private Dictionary<int, int> streamMasks;
	private int fireTime;
	private int hellfireTime;

	public override bool? CanBeHitByItem(NPC npc, Player player, Item item) {
		if (player.whoAmI == Main.myPlayer) (fireTime, hellfireTime) = RemainingFire(npc);
		return null;
	}

	public override void UpdateLifeRegen(NPC npc, ref int damage) {
		if (CauterizeThrough != 0 && Main.GameUpdateCount <= CauterizeThrough && npc.lifeRegen > 0)
			npc.lifeRegen = 0;
	}

	private int StreamMask(Projectile projectile) => streamTick == Main.GameUpdateCount && streamMasks != null
		? streamMasks.GetValueOrDefault(projectile.owner) : 0;

	internal float OverlapMultiplier(Projectile projectile) => 1f + 0.25f * BitOperations.PopCount(
		(uint)(StreamMask(projectile) & ~(1 << (int)projectile.ai[0])));

	internal void RegisterStream(Projectile projectile) {
		streamMasks ??= new Dictionary<int, int>();
		if (streamTick != Main.GameUpdateCount) {
			streamTick = Main.GameUpdateCount;
			streamMasks.Clear();
		}
		streamMasks[projectile.owner] = StreamMask(projectile) | (1 << (int)projectile.ai[0]);
	}

	public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers) =>
		BoostCauterized(npc, player.whoAmI, ref modifiers);

	public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
		if (projectile.owner == Main.myPlayer && !Main.dedServ) (fireTime, hellfireTime) = RemainingFire(npc);
		if (!IsShard(projectile)) BoostCauterized(npc, projectile.owner, ref modifiers);
	}

	private static bool IsShard(Projectile projectile) => projectile.type == ModContent.ProjectileType<MeteorShard>();

	public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) {
		if (player.whoAmI != Main.myPlayer || Main.dedServ) return;
		ConsumeCauterized(npc, player.whoAmI);
		CheckFireHit(npc, player.whoAmI);
	}

	public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
		if (projectile.owner != Main.myPlayer || Main.dedServ) return;
		// The blade's shards neither spend the seal nor set it.
		if (!IsShard(projectile) && !ConsumeCauterized(npc, projectile.owner)
			&& projectile.type == ModContent.ProjectileType<CauterSwing>() && npc.life > 0)
			Projectile.NewProjectile(projectile.GetSource_OnHit(npc), npc.Top, Vector2.Zero,
				ModContent.ProjectileType<Cauterized>(), 0, 0f, projectile.owner, npc.whoAmI);
		CheckFireHit(npc, projectile.owner);
	}

	private void CheckFireHit(NPC npc, int owner) {
		var (fire, hellfire) = RemainingFire(npc);
		if (fire > fireTime || hellfire > hellfireTime) AshMote.IgniteTouching(npc.Hitbox, owner);
	}

	private static (int fire, int hellfire) RemainingFire(NPC npc) {
		int fire = 0, hellfire = 0;
		for (int i = 0; i < NPC.maxBuffs; i++) {
			if (npc.buffType[i] == BuffID.OnFire) fire = npc.buffTime[i];
			if (npc.buffType[i] == BuffID.OnFire3) hellfire = npc.buffTime[i];
		}
		return (fire, hellfire);
	}

	private static void BoostCauterized(NPC npc, int owner, ref NPC.HitModifiers modifiers) {
		if (owner == Main.myPlayer && !Main.dedServ && FindSeal(npc, owner) != null) modifiers.FinalDamage *= 1.6f;
	}

	private static bool ConsumeCauterized(NPC npc, int owner) {
		Projectile seal = FindSeal(npc, owner);
		if (seal == null) return false;
		seal.Kill();
		return true;
	}

	private static Projectile FindSeal(NPC npc, int owner) {
		int type = ModContent.ProjectileType<Cauterized>();
		foreach (Projectile seal in Main.ActiveProjectiles)
			if (seal.type == type && seal.owner == owner && (int)seal.ai[0] == npc.whoAmI) return seal;
		return null;
	}
}
