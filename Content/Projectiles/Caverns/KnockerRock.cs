using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Caverns;

public class KnockerRock : ModProjectile, IMarkSource
{
	public const float Gravity = 0.25f;

	public Mark Mark => Mark.Shard;

	public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.timeLeft = 180;
		Projectile.hostile = true;
	}

	public override void AI() {
		Projectile.velocity.Y += Gravity;
		if (!Main.dedServ && Main.rand.NextBool(2))
			Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 0, default, 1.5f).noGravity = true;
		if (++Projectile.frameCounter >= 5) {
			Projectile.frameCounter = 0;
			Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
		}
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ)
			return;
		AudioLayers.Play(CreatureAudio.RockShatter, Projectile.Center);
		for (int i = 0; i < 2; i++)
			Gore.NewGore(Projectile.GetSource_Death(), Projectile.position,
				Main.rand.NextVector2Circular(2f, 2f), Mod.Find<ModGore>($"KnockerRockChunk{i}").Type);
		for (int i = 0; i < 8; i++) {
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, -2f, 0, default, 1.6f);
		}
	}
}
