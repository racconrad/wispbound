using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles
{
	// ai[0]: mark (selects the form), ai[1]: target NPC, ai[2]: set when planted crystals shatter.
	public partial class FormStrike : ModProjectile, IMarkSource
	{
		private const int HauntDelay = 12;

		public Mark Mark => (Mark)(int)Projectile.ai[0];
		private int Age => (int)Projectile.localAI[0];

		public override string Texture => "Terraria/Images/Extra_98";

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 32;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
			Projectile.timeLeft = 240;
		}

		public override bool ShouldUpdatePosition() => Mark == Mark.Haunt && Age > HauntDelay;

		public override bool? CanHitNPC(NPC target) {
			bool armed = Mark switch {
				Mark.Haunt => Age > HauntDelay,
				Mark.Spore => Projectile.timeLeft <= 8,
				Mark.Shard => Projectile.ai[2] == 1f && target.whoAmI == (int)Projectile.ai[1],
				Mark.Static => target.whoAmI == (int)Projectile.ai[1],
				Mark.Void => Projectile.timeLeft <= 10,
				_ => false
			};
			return armed ? null : false;
		}

		public override void AI() {
			int age = (int)++Projectile.localAI[0];
			NPC target = Main.npc[Utils.Clamp((int)Projectile.ai[1], 0, Main.maxNPCs - 1)];
			switch (Mark) {
				case Mark.Haunt:
					if (age == 1) Projectile.timeLeft = 36;
					break;
				case Mark.Spore:
					if (age == 1) Projectile.timeLeft = 60;
					// A pod whose host dies stays behind as a trap.
					if (target.active && Projectile.timeLeft > 8) Projectile.Center = target.Center + Projectile.velocity;
					if (Projectile.timeLeft == 8) Projectile.Resize(112, 112);
					break;
				case Mark.Shard:
					if (!target.active) {
						Projectile.Kill();
						return;
					}
					if (Projectile.ai[2] == 1f && Projectile.timeLeft > 8) Projectile.timeLeft = 8;
					Projectile.Center = target.Center + Projectile.velocity;
					break;
				case Mark.Static:
					if (age == 1) Projectile.timeLeft = 8;
					break;
				case Mark.Void:
					if (age == 1) Projectile.timeLeft = 34;
					if (Projectile.timeLeft > 10) Pull();
					else if (Projectile.timeLeft == 10) Projectile.Resize(160, 160);
					break;
			}
			Lighting.AddLight(Projectile.Center, Common.Resonance.Resonance.ColorFor(Mark).ToVector3() * 0.35f);
		}

		private void Pull() {
			if (Main.netMode == NetmodeID.MultiplayerClient) return;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy() || npc.boss || npc.knockBackResist <= 0f
					|| Vector2.DistanceSquared(npc.Center, Projectile.Center) > 200f * 200f) continue;
				npc.velocity += (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * 0.6f * npc.knockBackResist;
				if (Projectile.timeLeft % 8 == 0) npc.netUpdate = true;
			}
		}
	}
}
