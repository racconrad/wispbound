using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Weapons.Guardians.Blessed;
using Wispbound.Content.NPCs.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Common.Vfx.Blessed;

// Marks everything a blessed weapon throws, so it trails gold and bursts on a hit.
public class BlessedProjectile : GlobalProjectile
{
	private const int BurstRest = 20;
	private BlessedStyle style;
	private uint lastBurst;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
		lateInstantiation && entity.ModProjectile?.Mod is Wispbound;

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (source is EntitySource_ItemUse { Item.ModItem: IBlessed blessed }) style = blessed.Style;
		else if (source is EntitySource_Parent { Entity: Projectile parent }
			&& parent.TryGetGlobalProjectile(out BlessedProjectile from)) style = from.style;
	}

	public override void PostAI(Projectile projectile) {
		if (style == BlessedStyle.None || Main.dedServ || (Main.GameUpdateCount + (ulong)projectile.whoAmI) % 5 != 0
			|| !VfxArt.Visible(projectile.Center, 120f)) return;
		new GlowParticle(projectile.Center + Main.rand.NextVector2Circular(8f, 8f), -projectile.velocity * 0.06f,
			Main.rand.NextBool(3) ? BlessedBurst.Tint(style) : BlessedBurst.Light, 0.35f, 20).Emit();
	}

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (style == BlessedStyle.None || Main.GameUpdateCount - lastBurst < BurstRest) return;
		lastBurst = (uint)Main.GameUpdateCount;
		BlessedBurst.At(target, style);
	}

	// The thrown shots become painted comets of their element instead of the plain flares of the unblessed ones.
	public override bool PreDraw(Projectile projectile, ref Color lightColor) {
		if (style == BlessedStyle.None || projectile.ModProjectile is not (LeafDart or SeekingEmber or ThornSeed)) return true;
		float angle = projectile.velocity.ToRotation();
		BlessedBurst.Element(style).Fx.DrawFlight(Main.spriteBatch, (int)(Main.GameUpdateCount / 4) + projectile.identity, projectile.Center, angle);
		return false;
	}

	// Two feathers of light circle every blessed shot.
	public override void PostDraw(Projectile projectile, Color lightColor) {
		if (style == BlessedStyle.None || projectile.ModProjectile is not (LeafDart or SeekingEmber or ThornSeed or TideBubble)) return;
		for (int i = 0; i < 2; i++) {
			float angle = Main.GameUpdateCount * 0.22f + projectile.identity + i * MathHelper.Pi;
			GuardianElement.Holy.Pieces.Draw(Main.spriteBatch, i, projectile.Center + angle.ToRotationVector2() * 22f,
				Color.White * 0.85f, angle + MathHelper.PiOver2);
		}
	}

	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter) =>
		binaryWriter.Write((byte)style);

	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader) =>
		style = (BlessedStyle)binaryReader.ReadByte();
}

// The blade also strikes with the swing itself.
public class BlessedPlayer : ModPlayer
{
	public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
		if (item.ModItem is IBlessed blessed) BlessedBurst.At(target, blessed.Style);
	}
}

// Motes of light drift off a blessed weapon while it is held: the blessing shows as particles, not paint.
public class BlessedHeld : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.ModItem is IBlessed;

	public override void HoldItem(Item item, Player player) {
		if (Main.dedServ || player.whoAmI != Main.myPlayer && !VfxArt.Visible(player.Center, 200f)
			|| (Main.GameUpdateCount + (ulong)player.whoAmI) % 5 != 0) return;
		BlessedStyle style = ((IBlessed)item.ModItem).Style;
		Vector2 at = player.itemAnimation > 0
			? player.itemLocation + Main.rand.NextVector2Circular(item.width * 0.6f, item.height * 0.6f)
			: player.MountedCenter + new Vector2(player.direction * 12f, -6f) + Main.rand.NextVector2Circular(16f, 18f);
		new GlowParticle(at, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.4f, 1f)),
			Main.rand.NextBool(3) ? BlessedBurst.Tint(style) : BlessedBurst.Light, Main.rand.NextFloat(0.3f, 0.5f), 34).Emit();
		if (Main.rand.NextBool(4))
			new SparkParticle(at, Main.rand.NextVector2Circular(1.2f, 1.2f), BlessedBurst.Light, 0.5f, 18).Emit();
	}
}
