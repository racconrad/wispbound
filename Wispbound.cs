using System;
using System.IO;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Net;

namespace Wispbound
{
	public class Wispbound : Mod
	{
		public override void HandlePacket(BinaryReader reader, int whoAmI) =>
			Packets.Handle(reader, whoAmI);

		public override object Call(params object[] args) {
			if (args == null || args.Length < 3 || args[0] is not string cmd || !cmd.Equals("RegisterMark", StringComparison.OrdinalIgnoreCase))
				return false;

			Mark mark = args[2] switch {
				Mark m => m,
				string s when Enum.TryParse(s, true, out Mark parsed) => parsed,
				_ => Mark.None
			};
			if (mark is < Mark.Haunt or > Mark.Void) return false;

			bool isProjectile = args.Length >= 4 && args[3] is bool b && b;
			switch (args[1]) {
				case ModItem mi: MarkResolver.RegisterCustomItem(mi.Type, mark); return true;
				case Item item: MarkResolver.RegisterCustomItem(item.type, mark); return true;
				case ModProjectile mp: MarkResolver.RegisterCustomProjectile(mp.Type, mark); return true;
				case Projectile proj: MarkResolver.RegisterCustomProjectile(proj.type, mark); return true;
				case int id when id > 0:
					if (isProjectile) MarkResolver.RegisterCustomProjectile(id, mark);
					else MarkResolver.RegisterCustomItem(id, mark);
					return true;
				default: return false;
			}
		}
	}
}
