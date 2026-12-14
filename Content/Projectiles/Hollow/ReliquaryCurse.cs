using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Hollow;

public class ReliquaryCurse : ModProjectile, IMarkSource
{
	public const float StoredShare = 0.4f;
	private const int Duration = 180;
	private ref float Stored => ref Projectile.ai[2];
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 28;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Duration;
	}

	private bool Holds(NPC npc) => Projectile.ai[0] == npc.whoAmI && Projectile.ai[1] == npc.netID;

	private static Projectile Find(int owner) {
		int type = ModContent.ProjectileType<ReliquaryCurse>();
		foreach (Projectile shot in Main.ActiveProjectiles) {
			if (shot.type == type && shot.owner == owner)
				return shot;
		}
		return null;
	}

	/// <summary>Owner side. One curse per player: a bolt on the cursed enemy feeds it, a bolt on another enemy only damages.</summary>
	public static void Apply(NPC target, int owner, int damageDone) {
		Projectile curse = Find(owner);
		if (curse == null) {
			if (target.active && target.life > 0 && !target.friendly) {
				Projectile.NewProjectile(Main.player[owner].GetSource_Misc("ReliquaryCurse"), target.Center, Vector2.Zero,
					ModContent.ProjectileType<ReliquaryCurse>(), 0, 0f, owner, target.whoAmI, target.netID, damageDone * StoredShare);
			}
			return;
		}
		Store(target, owner, damageDone);
	}

	public static void Store(NPC target, int owner, int damageDone) {
		Projectile curse = Find(owner);
		if (curse == null || !((ReliquaryCurse)curse.ModProjectile).Holds(target))
			return;

		curse.ai[2] += damageDone * StoredShare;
		curse.netUpdate = true;
	}

	public override bool? CanDamage() => false;

	public override void AI() {
		int index = (int)Projectile.ai[0];
		if (index < 0 || index >= Main.maxNPCs) {
			Projectile.Kill();
			return;
		}
		NPC target = Main.npc[index];
		if (!target.active || target.netID != (int)Projectile.ai[1]) {
			Projectile.Kill();
			return;
		}

		Projectile.Center = target.Top - new Vector2(0f, 22f);
		Projectile.localAI[0] = target.Center.X;
		Projectile.localAI[1] = target.Center.Y;
		if (!Main.dedServ)
			Lighting.AddLight(Projectile.Center, 0.3f, 0.12f, 0.5f);
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D sigil = TextureAssets.Projectile[Type].Value;
		float ripe = 1f - Projectile.timeLeft / (float)Duration;
		Main.EntitySpriteDraw(sigil, Projectile.Center - Main.screenPosition, null, Color.White * (0.55f + 0.45f * ripe), Main.GlobalTimeWrappedHourly * 1.5f, sigil.Size() * 0.5f, 1f, SpriteEffects.None);
		return false;
	}

	public override void OnKill(int timeLeft) {
		if (Main.myPlayer != Projectile.owner || Stored < 1f)
			return;

		Vector2 center = Projectile.localAI[0] != 0f || Projectile.localAI[1] != 0f
			? new(Projectile.localAI[0], Projectile.localAI[1])
			: Projectile.Center;
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), center, Vector2.Zero, ModContent.ProjectileType<ReliquaryBurst>(),
			(int)System.Math.Min(Stored, 300f), 6f, Projectile.owner);
	}
}
