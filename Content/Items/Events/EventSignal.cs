using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Content.Items.Events;

/// <summary>Carries a summon request to the server through vanilla projectile sync; ai[0] is the EventId.</summary>
public class EventSignal : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowFriendly;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 2;
		Projectile.tileCollide = false;
		Projectile.hide = true;
		Projectile.timeLeft = 60;
		Projectile.aiStyle = -1;
	}

	public override void AI() {
		if (Main.netMode == NetmodeID.MultiplayerClient)
			return;

		Player owner = Main.player[Projectile.owner];
		var id = (EventId)(int)Projectile.ai[0];
		if (EventSystem.CanSummon(id, owner))
			EventSystem.Start(id, owner.Bottom);
		Projectile.Kill();
	}
}
