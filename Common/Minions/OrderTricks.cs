using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles;
using Wispbound.Content.Projectiles.Abyss;
using Wispbound.Content.Projectiles.Caverns;
using Wispbound.Content.Projectiles.Corruption;
using Wispbound.Content.Projectiles.Crimson;
using Wispbound.Content.Projectiles.Desert;
using Wispbound.Content.Projectiles.Dungeon;
using Wispbound.Content.Projectiles.Guardians;
using Wispbound.Content.Projectiles.Moon;
using Wispbound.Content.Projectiles.Sky;
using Wispbound.Content.Projectiles.Forest;
using Wispbound.Content.Projectiles.Geode;
using Wispbound.Content.Projectiles.Hollow;
using Wispbound.Content.Projectiles.Hallow;
using Wispbound.Content.Projectiles.Jungle;
using Wispbound.Content.Projectiles.Mire;
using Wispbound.Content.Projectiles.Mushroom;
using Wispbound.Content.Projectiles.Ocean;
using Wispbound.Content.Projectiles.Snow;
using Wispbound.Content.Projectiles.Storm;
using Wispbound.Content.Projectiles.Transmuted;
using Wispbound.Content.Projectiles.Underworld;
using Wispbound.Content.Projectiles.Veil;

namespace Wispbound.Common.Minions;

// What each minion does when ordered: the shot, how many, their spread in radians and their speed.
internal readonly record struct Trick(int Shot, int Count, float Spread, float Speed);

public class OrderTricks : ModSystem
{
	private static Dictionary<int, Trick> table;

	internal static Dictionary<int, Trick> Table => table ??= Build();

	public override void Unload() => table = null;

	private static Dictionary<int, Trick> Build() {
		var all = new Dictionary<int, Trick>();
		void Add(int minion, int shot, int count, float spread = 0.5f, float speed = 11f) => all[minion] = new(shot, count, spread, speed);
		void Own<T>(int shot, int count, float spread = 0.5f, float speed = 11f) where T : ModProjectile =>
			Add(ModContent.ProjectileType<T>(), shot, count, spread, speed);

		// Before hardmode.
		Add(ProjectileID.BabyBird, ProjectileID.Leaf, 3);
		Add(ProjectileID.BabySlime, ProjectileID.SpikyBall, 4, 1.4f, 6f);
		Add(ProjectileID.FlinxMinion, ProjectileID.SnowBallFriendly, 4, 0.6f);
		Add(ProjectileID.VampireFrog, ProjectileID.BloodArrow, 1, 0f, 12f);
		Add(ProjectileID.Hornet, ProjectileID.HornetStinger, 5, 0.7f, 12f);
		Add(ProjectileID.FlyingImp, ProjectileID.ImpFireball, 3, 0.3f);
		Add(ProjectileID.AbigailMinion, ProjectileID.BookOfSkullsSkull, 6, MathHelper.TwoPi, 8f);

		// Hardmode.
		foreach (int spider in new[] { ProjectileID.VenomSpider, ProjectileID.JumperSpider, ProjectileID.DangerousSpider })
			Add(spider, ProjectileID.VenomFang, 3);
		foreach (int pirate in new[] { ProjectileID.OneEyedPirate, ProjectileID.SoulscourgePirate, ProjectileID.PirateCaptain })
			Add(pirate, ProjectileID.CannonballFriendly, 1, 0f, 12f);
		foreach (int pygmy in new[] { ProjectileID.Pygmy, ProjectileID.Pygmy2, ProjectileID.Pygmy3, ProjectileID.Pygmy4 })
			Add(pygmy, ProjectileID.PoisonDartBlowgun, 3, 0.4f, 13f);
		foreach (int tiger in new[] { ProjectileID.StormTigerTier1, ProjectileID.StormTigerTier2, ProjectileID.StormTigerTier3 })
			Add(tiger, ProjectileID.CrystalShard, 6, MathHelper.TwoPi, 9f);
		Add(ProjectileID.BatOfLight, ProjectileID.BloodArrow, 3, 0.3f, 14f);
		Add(ProjectileID.Retanimini, ProjectileID.PurpleLaser, 3, 0.2f, 14f);
		Add(ProjectileID.Spazmamini, ProjectileID.CursedFlameFriendly, 3, 0.4f);
		Add(ProjectileID.DeadlySphere, ProjectileID.ChlorophyteBullet, 3, 0.8f, 12f);
		Add(ProjectileID.Raven, ProjectileID.BlackBolt, 2, 0.3f, 12f);
		Add(ProjectileID.UFOMinion, ProjectileID.LaserMachinegunLaser, 4, 0.2f, 15f);
		Add(ProjectileID.Tempest, ProjectileID.MiniSharkron, 3, 0.6f, 12f);
		Add(ProjectileID.StardustCellMinion, ProjectileID.ChlorophyteBullet, 3, 0.5f);
		Add(ProjectileID.StardustDragon1, ProjectileID.ChlorophyteBullet, 4, 0.8f);
		Add(ProjectileID.EmpressBlade, ProjectileID.EnchantedBeam, 5, MathHelper.TwoPi, 8f);

		// Sentries, the game's and the Old One's Army ones included.
		Add(ProjectileID.HoundiusShootius, ProjectileID.BookOfSkullsSkull, 3);
		Add(ProjectileID.SpiderHiver, ProjectileID.VenomFang, 3);
		Add(ProjectileID.FrostHydra, ProjectileID.SnowBallFriendly, 4, 0.5f);
		Add(ProjectileID.RainbowCrystal, ProjectileID.CrystalShard, 6, MathHelper.TwoPi, 9f);
		Add(ProjectileID.MoonlordTurret, ProjectileID.PurpleLaser, 4, 0.3f, 14f);
		foreach (int flame in new[] { ProjectileID.DD2FlameBurstTowerT1, ProjectileID.DD2FlameBurstTowerT2, ProjectileID.DD2FlameBurstTowerT3 })
			Add(flame, ProjectileID.BallofFire, 3);
		foreach (int ballista in new[] { ProjectileID.DD2BallistraTowerT1, ProjectileID.DD2BallistraTowerT2, ProjectileID.DD2BallistraTowerT3 })
			Add(ballista, ProjectileID.JestersArrow, 1, 0f, 14f);
		foreach (int trap in new[] { ProjectileID.DD2ExplosiveTrapT1, ProjectileID.DD2ExplosiveTrapT2, ProjectileID.DD2ExplosiveTrapT3 })
			Add(trap, ProjectileID.SpikyBall, 4, 1.4f, 7f);
		foreach (int aura in new[] { ProjectileID.DD2LightningAuraT1, ProjectileID.DD2LightningAuraT2, ProjectileID.DD2LightningAuraT3 })
			Add(aura, ProjectileID.MagnetSphereBolt, 3);

		// The mod's own.
		Own<MillwheelSentry>(ProjectileID.WaterStream, 4, 0.4f, 12f);
		Own<CasketSentry>(ProjectileID.BookOfSkullsSkull, 3);
		Own<WispMinion>(ProjectileID.BookOfSkullsSkull, 3);
		Own<LanternBearer>(ProjectileID.BallofFire, 3);
		Own<KnockerCrewMiner>(ProjectileID.SpikyBall, 3, 1f, 7f);
		Own<KodamaSprite>(ProjectileID.Leaf, 4, 0.8f);
		Own<LikhoFamiliar>(ProjectileID.CursedFlameFriendly, 3);
		Own<UpirBatling>(ProjectileID.BloodArrow, 3, 0.4f);
		Own<RingSprite>(ProjectileID.SporeCloud, 3, 1.2f, 6f);
		Own<ScarabMinion>(ProjectileID.CrystalShard, 3);
		Own<DrownedSailor>(ProjectileID.WaterStream, 4, 0.4f, 12f);
		Own<SpectralFae>(ProjectileID.SnowBallFriendly, 4, 0.6f);
		Own<StoneflowerPetal>(ProjectileID.CrystalShard, 2);
		Own<StormCloud>(ProjectileID.MagnetSphereBolt, 3);
		Own<ProcessionMarcher>(ProjectileID.BookOfSkullsSkull, 3);
		Own<RaijuMinion>(ProjectileID.MagnetSphereBolt, 4, 0.8f);
		Own<ZharChick>(ProjectileID.BallofFire, 3);
		Own<ZmeyBrood>(ProjectileID.BallofFire, 4, 0.7f);
		Own<GauntletMinion>(ProjectileID.BlackBolt, 3);
		Own<MoonGauntletMinion>(ProjectileID.BlackBolt, 3);
		Own<TrinityWisp>(ProjectileID.BookOfSkullsSkull, 3);
		Own<MoonTrinityWisp>(ProjectileID.BookOfSkullsSkull, 3);
		Own<MarrowHound>(ProjectileID.BookOfSkullsSkull, 3);
		Own<SongbirdDuo>(ProjectileID.Leaf, 4, 0.8f);
		Own<MoonOwlMinion>(ProjectileID.Bat, 4, 0.8f);
		Own<GreatOwlMinion>(ProjectileID.Bat, 4, 0.8f);
		Own<LunarFinchMinion>(ProjectileID.Leaf, 3);
		return all;
	}
}
