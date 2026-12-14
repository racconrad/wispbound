using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Geode;

public class ChiselFacets : ModProjectile, IMarkSource
{
	private const int CueDelay = 15;
	private const int CueWindow = 18;
	private const int DecayTicks = 360;
	private ref float Facets => ref Projectile.ai[2];
	private ref float Age => ref Projectile.localAI[0];
	private bool IsOpen => Facets == 4f && Age >= CueDelay && Age < CueDelay + CueWindow;
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.tileCollide = false;
		Projectile.timeLeft = DecayTicks;
	}

	public override bool? CanDamage() => false;
	public bool IsCarving(NPC target) => Projectile.ai[0] == target.whoAmI && Projectile.ai[1] == target.netID;

	public void Carve(int damage) {
		if (Facets < 4f) {
			Facets++;
			Age = 0f;
			Projectile.timeLeft = DecayTicks;
			Projectile.netUpdate = true;
			return;
		}

		if (IsOpen) {
			for (int i = 0; i < 5; i++) {
				Vector2 velocity = (i * MathHelper.TwoPi / 5f - MathHelper.PiOver2).ToRotationVector2() * 8f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + velocity * 0.75f, velocity,
					ModContent.ProjectileType<ChiselShrapnel>(), System.Math.Max(1, (int)(damage * 0.72f)), 1.5f, Projectile.owner);
			}
		}
		Projectile.Kill();
	}

	public override void AI() {
		int index = (int)Projectile.ai[0];
		Player player = Main.player[Projectile.owner];
		if (index < 0 || index >= Main.maxNPCs) {
			Projectile.Kill();
			return;
		}
		NPC target = Main.npc[index];
		if (!target.active || !IsCarving(target) || !player.active || player.dead) {
			Projectile.Kill();
			return;
		}

		Projectile.Center = target.Center;
		if (Facets == 4f && Age < CueDelay + CueWindow) {
			Age++;
			if (!Main.dedServ && Age == CueDelay)
				SoundEngine.PlaySound(SoundID.Item30, target.Center);
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		int index = (int)Projectile.ai[0];
		if (index < 0 || index >= Main.maxNPCs)
			return false;
		Texture2D gem = TextureAssets.Projectile[Type].Value;
		NPC target = Main.npc[index];
		Vector2 origin = target.Top - Main.screenPosition - new Vector2((Facets - 1f) * 6f, 8f);
		for (int i = 0; i < Facets; i++) {
			Main.EntitySpriteDraw(gem, origin + new Vector2(i * 12f, 0f), null, IsOpen ? Color.White : Color.LightSkyBlue * 0.76f,
				0f, gem.Size() * 0.5f, 1f, SpriteEffects.None);
		}
		return false;
	}

	public override void SendExtraAI(BinaryWriter writer) => writer.Write((byte)Age);
	public override void ReceiveExtraAI(BinaryReader reader) => Age = reader.ReadByte();
}
