using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.VanillaEvents.Eternia;

// The crystal gathering a spell for a second before it lets it go. ai[0]: the spell, ai[1]: the crystal.
public class EterniaCastProj : ModProjectile
{
	private const int Charge = 60;

	private EventRequest Spell => (EventRequest)(int)Projectile.ai[0];
	private EterniaSpell Data => EterniaSpells.All[Spell - EventRequest.Stars];
	private float Progress => 1f - Projectile.timeLeft / (float)Charge;

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Charge;
	}

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		NPC crystal = Main.npc[(int)Projectile.ai[1]];
		if (crystal.active) Projectile.Center = crystal.Center;
		if (Main.dedServ) return;
		if (Projectile.localAI[0]++ == 0f) SoundEngine.PlaySound(SoundID.Item15, Projectile.Center);
		float radius = 110f * (1f - Progress) + 20f;
		for (int i = 0; i < 2; i++) {
			Vector2 from = Main.rand.NextVector2CircularEdge(radius, radius);
			new SparkParticle(Projectile.Center + from, -from * 0.07f, Data.Tint, 1.1f, 16, 0.97f).Emit();
		}
		Lighting.AddLight(Projectile.Center, Data.Tint.ToVector3() * Progress);
	}

	public override bool PreDraw(ref Color lightColor) {
		Main.instance.LoadItem(Data.Icon);
		Texture2D icon = TextureAssets.Item[Data.Icon].Value;
		Rectangle frame = Main.itemAnimations[Data.Icon]?.GetFrame(icon) ?? icon.Frame();
		Vector2 at = Projectile.Center - new Vector2(0f, 60f + 10f * Progress) - Main.screenPosition;
		Main.EntitySpriteDraw(icon, at, frame, Color.White * (0.4f + 0.6f * Progress), 0f, frame.Size() / 2f, 1f, SpriteEffects.None);
		return false;
	}

	public override void OnKill(int timeLeft) {
		if (!DD2Event.Ongoing) return;
		// A streak leaves the crystal for everything the spell reaches; Release adds the flare.
		if (!Main.dedServ && Spell is EventRequest.Stars or EventRequest.Sweep or EventRequest.Laser or EventRequest.Stasis or EventRequest.Purge)
			foreach (NPC npc in Main.ActiveNPCs)
				if (EterniaSpells.Enemy(npc)) Streak(npc.Center);
		if (Main.netMode != NetmodeID.MultiplayerClient) EterniaSpells.Release(Spell);
	}

	private void Streak(Vector2 to) {
		Vector2 way = to - Projectile.Center;
		for (int i = 1; i <= 16; i++)
			new SparkParticle(Projectile.Center + way * (i / 16f), way * 0.004f, Data.Tint, 1f, 12 + i, 0.95f).Emit();
	}
}
