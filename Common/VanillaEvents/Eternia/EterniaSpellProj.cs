using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.VanillaEvents.Eternia;

// One spell landing on one creature. ai[0]: its index, ai[1]: the spell. Damage is dealt as it lands.
public class EterniaSpellProj : ModProjectile
{
	private const int Fall = 24, Height = 480;

	private NPC Target => Main.npc[(int)Projectile.ai[0]];
	private EventRequest Spell => (EventRequest)(int)Projectile.ai[1];
	private bool Strikes => Spell is EventRequest.Stars or EventRequest.Purge;
	private Color Tint => EterniaSpells.All[Spell - EventRequest.Stars].Tint;
	private bool Flare => Projectile.ai[2] > 0f;
	private int Age => Fall - Projectile.timeLeft;

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Fall;
	}

	public override bool ShouldUpdatePosition() => false;

	public override bool PreDraw(ref Color lightColor) {
		if (Flare || Spell != EventRequest.Stars) return false;
		Main.instance.LoadProjectile(ProjectileID.FallingStar);
		Texture2D star = TextureAssets.Projectile[ProjectileID.FallingStar].Value;
		Main.EntitySpriteDraw(star, EterniaSpellFx.Fall(Projectile.Center, Age, Fall) - Main.screenPosition, null, Color.White,
			Age * 0.4f, star.Size() / 2f, 1.3f, SpriteEffects.None);
		return false;
	}

	public override void AI() {
		if (Target.active) Projectile.Center = Target.Center;
		if (Main.dedServ) return;
		if (!Flare) EterniaSpellFx.Travel(Spell, Projectile.Center, Age, Fall, Tint);
		else if (Projectile.localAI[0]++ == 0f) {
			EterniaSpellFx.Flare(Projectile.Center, Tint);
			SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.7f }, Projectile.Center);
		}
	}

	public override void OnKill(int timeLeft) {
		if (Flare) return;
		NPC target = Target;
		if (!Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item25 with { Volume = 0.6f, MaxInstances = 3 }, Projectile.Center);
			EterniaSpellFx.Land(Spell, Projectile.Center, Tint);
		}
		if (!Strikes || Main.netMode == NetmodeID.MultiplayerClient || !EterniaSpells.Enemy(target)) return;
		if (Spell == EventRequest.Stars) target.SimpleStrikeNPC(EterniaLevel.StarDamage, 0);
		// The bosses only take a blow; the rest are swept away without counting, so the round does not move on.
		else if (EterniaSpells.Boss(target)) target.SimpleStrikeNPC(EterniaLevel.PurgeBossDamage + target.defense / 2, 0);
		else Vanish(target);
	}

	private static void Vanish(NPC npc) {
		npc.active = false;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
	}
}
