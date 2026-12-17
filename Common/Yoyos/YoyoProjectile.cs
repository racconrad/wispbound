using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Net;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles;

namespace Wispbound.Common.Yoyos;

// Every yoyo, the game's and the mod's: swats small enemy shots away and cashes the loops in on a hit.
public class YoyoProjectile : GlobalProjectile
{
	private static readonly Color Spark = new(120, 255, 200);

	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
		lateInstantiation && YoyoRules.IsYoyo(entity);

	public override void PostAI(Projectile projectile) {
		if (projectile.owner != Main.myPlayer || !WispboundWorldConfig.Now.YoyoGuard) return;
		YoyoPlayer loops = Main.player[projectile.owner].GetModPlayer<YoyoPlayer>();
		foreach (Projectile shot in Main.ActiveProjectiles) {
			if (!YoyoRules.Deflectable(shot) || !projectile.Hitbox.Intersects(shot.Hitbox)) continue;
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				ModPacket packet = Packets.Begin(PacketType.Deflect);
				packet.Write((short)shot.identity);
				packet.Write((byte)shot.owner);
				packet.Send();
			}
			shot.active = false;
			if (!loops.Full) loops.Loops++;
			SoundEngine.PlaySound(SoundID.Tink, shot.Center);
			VfxArt.DustBurst(shot.Center, Spark, 6, 8f, 3f, 1f);
		}
		if (loops.Full && Main.GameUpdateCount % 4 == 0) {
			VfxArt.SpawnDust(projectile.Center + Main.rand.NextVector2Circular(10f, 10f), Vector2.Zero, DustID.TintableDustLighted, Spark, 1f);
			Lighting.AddLight(projectile.Center, 0.3f, 0.9f, 0.6f);
		}
	}

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (projectile.owner != Main.myPlayer || !WispboundWorldConfig.Now.YoyoGuard) return;
		YoyoPlayer loops = Main.player[projectile.owner].GetModPlayer<YoyoPlayer>();
		if (!loops.Full) return;
		loops.Loops = 0;
		Projectile.NewProjectile(projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<AreaBlast>(),
			(int)(projectile.damage * YoyoRules.BurstDamage), 3f, projectile.owner);
		SoundEngine.PlaySound(SoundID.Item27, target.Center);
		VfxArt.DustBurst(target.Center, Spark, 24, 40f, 7f, 1.3f);
	}
}
