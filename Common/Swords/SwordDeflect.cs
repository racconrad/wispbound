using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Net;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Swords;

// A blade can only knock down small shots in flight: rays, seals and anything standing still are beyond it.
internal static class SwordDeflect
{
	private static bool Small(Projectile p) =>
		p.active && p.hostile && !p.friendly && p.damage > 0 && p.width <= 32 && p.height <= 32 && p.velocity.LengthSquared() > 1.5f;

	// Runs on the swinging player's own game.
	public static void Sweep(Rectangle blade) {
		foreach (Projectile p in Main.ActiveProjectiles) {
			if (!Small(p) || !blade.Intersects(p.Hitbox)) continue;
			SoundEngine.PlaySound(SoundID.Item150 with { Volume = 0.5f, Pitch = 0.4f }, p.Center);
			new RingParticle(p.Center, Color.White, 4f, 30f, 10).Emit();
			for (int i = 0; i < 8; i++)
				new SparkParticle(p.Center, Main.rand.NextVector2Circular(5f, 5f), new Color(255, 230, 150), 0.9f, 16, 0.9f).Emit();
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				ModPacket packet = Packets.Begin(PacketType.Deflect);
				packet.Write((short)p.identity);
				packet.Write((byte)p.owner);
				packet.Send();
			}
			// Not Kill(): a deflected shot must not do what it does when it lands.
			p.active = false;
		}
	}

	// The server trusts nothing but which shot: it must still be a small one, close to whoever asks.
	public static void Read(BinaryReader reader, int whoAmI) {
		int identity = reader.ReadInt16(), owner = reader.ReadByte();
		foreach (Projectile p in Main.ActiveProjectiles) {
			if (p.identity != identity || p.owner != owner || !Small(p) || p.Distance(Main.player[whoAmI].Center) > 400f) continue;
			p.active = false;
			NetMessage.SendData(MessageID.KillProjectile, -1, -1, null, identity, owner);
			return;
		}
	}
}
