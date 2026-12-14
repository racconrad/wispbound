using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Armor.Wispite
{
	// With the set on, a melee hit looses a wisp flame at the next enemy, once a second at most.
	public class WispiteSetPlayer : ModPlayer
	{
		private const int Cooldown = 60;
		internal bool SetEquipped;
		private int wait;

		public override void ResetEffects() => SetEquipped = false;

		public override void UpdateDead() => SetEquipped = false;

		public override void PostUpdate() {
			if (wait > 0) wait--;
			if (SetEquipped && !Main.dedServ && !Player.dead && !Player.invis) WispiteSetFx.Idle(Player);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (!SetEquipped || wait > 0 || !hit.DamageType.CountsAsClass(DamageClass.Melee)) return;
			wait = Cooldown;
			SoundEngine.PlaySound(SoundID.Item45 with { Volume = 0.35f, Pitch = 0.3f }, target.Center);
			Projectile.NewProjectile(Player.GetSource_OnHit(target), target.Center, new Vector2(0f, -5f),
				ModContent.ProjectileType<WispiteFlame>(), System.Math.Max(1, damageDone / 2), 1f, Player.whoAmI, target.whoAmI);
		}
	}
}
