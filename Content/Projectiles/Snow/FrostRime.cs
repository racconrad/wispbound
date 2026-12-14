using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Snow;

/// <summary>Carries the stacks of one enemy (ai: whoAmI, netID, stacks) and draws them as ice pips.</summary>
public class FrostRime : ModProjectile, IMarkSource
{
	private const int FreezeTicks = 60;
	private const int Lifetime = 240;
	private ref float Stacks => ref Projectile.ai[2];
	private ref float Idle => ref Projectile.localAI[0];
	private ref float FrozenFor => ref Projectile.localAI[1];
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
	}

	public override bool? CanDamage() => false;

	public override void AI() {
		int npcIndex = (int)Projectile.ai[0];
		if (npcIndex < 0 || npcIndex >= Main.maxNPCs) {
			Projectile.Kill();
			return;
		}
		NPC target = Main.npc[npcIndex];
		if (!target.active || target.netID != (int)Projectile.ai[1]) {
			Projectile.Kill();
			return;
		}

		Projectile.timeLeft = 2;
		Projectile.Center = target.Center;
		if (Stacks >= FrostStacks.Max && FrozenFor < FreezeTicks) {
			FrozenFor++;
			target.GetGlobalNPC<FrostStacks>().Hold(target);
		}
		if (++Idle > Lifetime && Main.myPlayer == Projectile.owner)
			Projectile.Kill();
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ || Stacks < FrostStacks.Max)
			return;

		SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
		for (int i = 0; i < 18; i++)
			VfxArt.SpawnDust(Projectile.Center, Main.rand.NextVector2Circular(5f, 5f), DustID.TintableDustLighted,
				VfxPalette.For(this), 1.4f, ambient: false);
	}

	public override bool PreDraw(ref Color lightColor) {
		int npcIndex = (int)Projectile.ai[0];
		if (npcIndex < 0 || npcIndex >= Main.maxNPCs)
			return false;
		Texture2D pip = TextureAssets.Projectile[Type].Value;
		NPC target = Main.npc[npcIndex];
		bool brittle = Stacks >= FrostStacks.Max;
		Vector2 start = target.Top - Main.screenPosition - new Vector2((Stacks - 1f) * 5f, 10f);
		for (int i = 0; i < Stacks; i++) {
			Main.EntitySpriteDraw(pip, start + new Vector2(i * 10f, 0f), null, brittle ? Color.White : Color.White * 0.8f,
				0f, pip.Size() * 0.5f, 1f, SpriteEffects.None);
		}
		return false;
	}
}
