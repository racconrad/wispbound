using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Forest;

public class DecoyLantern : ModProjectile, IMarkSource
{
	private const int FlightTicks = 22;
	private const int PlantedTicks = 360;
	private const float PullRadius = 152f;
	public Mark Mark => Mark.Haunt;
	private bool IsPlanted => Projectile.ai[0] >= FlightTicks;

	public override void SetDefaults() {
		Projectile.width = 22;
		Projectile.height = 26;
		Projectile.friendly = true;
		Projectile.netImportant = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.timeLeft = FlightTicks + PlantedTicks;
	}

	public override bool? CanDamage() => false;
	public override bool? CanCutTiles() => false;

	public override void AI() {
		if (!IsPlanted) {
			Projectile.velocity.Y += 0.25f;
			Projectile.rotation = Projectile.velocity.X * 0.04f;
			if (++Projectile.ai[0] == FlightTicks) Plant();
		}
		else if (Main.netMode != NetmodeID.MultiplayerClient) {
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy(this) || IsBoss(npc) || npc.realLife >= 0) continue;
				Vector2 offset = Projectile.Center - npc.Center;
				if (offset.LengthSquared() > PullRadius * PullRadius || !Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1))
					continue;
				Vector2 pull = offset.SafeNormalize(Vector2.Zero) * MathHelper.Clamp(npc.knockBackResist, 0.2f, 1f) * 0.28f;
				if (!npc.noGravity) pull.Y = 0;
				npc.velocity += pull;
				if (Main.netMode == NetmodeID.Server && (Main.GameUpdateCount + (ulong)npc.whoAmI) % 12 == 0) npc.netUpdate = true;
			}
		}
		if (!Main.dedServ) Lighting.AddLight(Projectile.Center, 0.23f, 0.45f, 0.36f);
	}

	private static bool IsBoss(NPC npc) => npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type];

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Plant();
		return false;
	}

	private void Plant() {
		Projectile.ai[0] = FlightTicks;
		Projectile.velocity = Vector2.Zero;
		Projectile.rotation = 0;
		Projectile.timeLeft = PlantedTicks;
		if (Main.myPlayer == Projectile.owner) Projectile.netUpdate = true;
	}

	public override void SendExtraAI(System.IO.BinaryWriter writer) => writer.Write((short)Projectile.timeLeft);

	public override void ReceiveExtraAI(System.IO.BinaryReader reader) => Projectile.timeLeft = reader.ReadInt16();

	public void TryDetonate(Projectile arrow) {
		if (!Projectile.active || !IsPlanted || Main.myPlayer != Projectile.owner) return;
		float hitPoint = 0f;
		if (!Projectile.Hitbox.Intersects(arrow.Hitbox) &&
			!Collision.CheckAABBvLineCollision(Projectile.position, Projectile.Size, arrow.Center,
				arrow.Center + arrow.velocity, MathHelper.Max(arrow.width, arrow.height), ref hitPoint)) return;
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
			ModContent.ProjectileType<DecoyBurst>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
		Projectile.Kill();
	}
}
