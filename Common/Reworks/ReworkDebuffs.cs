using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Net;

namespace Wispbound.Common.Reworks;

// Buffs, so that whatever holds or drags an enemy also holds when the server runs it.
public abstract class ReworkDebuff : ModBuff
{
	protected abstract int Icon { get; }

	public override string Texture => "Terraria/Images/Buff_" + Icon;

	public override void SetStaticDefaults() => Main.debuff[Type] = true;
}

public class HarpoonedBuff : ReworkDebuff { protected override int Icon => BuffID.Slow; }

public class LaceratedBuff : ReworkDebuff { protected override int Icon => BuffID.Bleeding; }

public class BubbledBuff : ReworkDebuff { protected override int Icon => BuffID.Gills; }

public class HeldBuff : ReworkDebuff { protected override int Icon => BuffID.Webbed; }

public class ReworkNPC : GlobalNPC
{
	private const float Exposed = 1.15f;

	// Who threw the harpoon; the server learns it from that player and passes it on to the clients.
	private int harpooner = -1;

	public override bool InstancePerEntity => true;

	private static bool Light(NPC npc) => !npc.boss && npc.knockBackResist > 0f;

	// Called on the owner's game, right after the buff goes on.
	internal static void Hook(NPC npc) {
		npc.GetGlobalNPC<ReworkNPC>().harpooner = Main.myPlayer;
		for (int i = 0; i < 8; i++)
			Dust.NewDustPerfect(npc.Center, i % 2 == 0 ? DustID.Silver : DustID.Iron, Main.rand.NextVector2Circular(4f, 4f), 0, default, 1.3f).noGravity = true;
		if (Main.netMode != NetmodeID.MultiplayerClient) return;
		ModPacket packet = Packets.Begin(PacketType.Harpooned);
		packet.Write((short)npc.whoAmI);
		packet.Send();
	}

	public static void Read(BinaryReader reader, int whoAmI) {
		int index = reader.ReadInt16();
		if (index < 0 || index >= Main.maxNPCs || !Main.npc[index].active) return;
		Main.npc[index].GetGlobalNPC<ReworkNPC>().harpooner = whoAmI;
		Main.npc[index].netUpdate = true;
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => binaryWriter.Write((sbyte)harpooner);

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => harpooner = binaryReader.ReadSByte();

	private Player Holder => harpooner is >= 0 and < Main.maxPlayers && Main.player[harpooner] is { active: true, dead: false } who ? who : null;

	public override void PostAI(NPC npc) {
		if (npc.HasBuff<HarpoonedBuff>() && Light(npc) && Holder is { } holder) {
			if (npc.Distance(holder.Center) > 80f) npc.velocity = Vector2.Lerp(npc.velocity, npc.DirectionTo(holder.Center) * 7f, 0.15f);
		}
		if (npc.HasBuff<BubbledBuff>() && Light(npc)) {
			npc.velocity = new Vector2(npc.velocity.X * 0.9f, -0.8f);
			if (!Main.dedServ && Main.rand.NextBool(2))
				Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2CircularEdge(npc.width * 0.7f, npc.height * 0.7f), DustID.BubbleBurst_Blue, Vector2.Zero).noGravity = true;
		}
		if (npc.HasBuff<HeldBuff>() && Light(npc)) npc.velocity.X *= 0.6f;
	}

	// The game's harpoon chain, from the wielder to what it hooked.
	public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (!npc.HasBuff<HarpoonedBuff>() || !Light(npc) || Holder is not { } holder) return true;
		Vector2 from = holder.MountedCenter, line = npc.Center - from;
		Texture2D chain = TextureAssets.Chain.Value;
		float length = line.Length(), angle = line.ToRotation() - MathHelper.PiOver2;
		for (float at = chain.Height / 2f; at < length; at += chain.Height) {
			Vector2 link = from + line * (at / length);
			spriteBatch.Draw(chain, link - screenPos, null, Lighting.GetColor(link.ToTileCoordinates()), angle, chain.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}
		return true;
	}

	public override void UpdateLifeRegen(NPC npc, ref int damage) {
		if (!npc.HasBuff<LaceratedBuff>()) return;
		npc.lifeRegen -= 32;
		if (damage < 4) damage = 4;
	}

	public override void DrawEffects(NPC npc, ref Color drawColor) {
		if (npc.HasBuff<LaceratedBuff>() && Main.rand.NextBool(3)) Dust.NewDust(npc.position, npc.width, npc.height, DustID.Blood);
	}

	// A harpooned enemy is open to everything else.
	public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
		if (projectile.type != ProjectileID.Harpoon && npc.HasBuff<HarpoonedBuff>()) modifiers.FinalDamage *= Exposed;
	}

	public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers) {
		if (npc.HasBuff<HarpoonedBuff>()) modifiers.FinalDamage *= Exposed;
	}
}
