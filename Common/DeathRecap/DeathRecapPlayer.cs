using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.DeathRecap;

internal readonly record struct Blow(string Who, string With, int Damage, int Head);

// Remembers what struck, to be shown on death with how much was taken in the last seconds.
public class DeathRecapPlayer : ModPlayer
{
	internal const int Seconds = 10;

	private readonly Queue<(uint At, int Damage)> recent = new();
	private Blow last;
	private uint lastAt;

	public override void OnHurt(Player.HurtInfo info) {
		if (Player.whoAmI != Main.myPlayer) return;
		lastAt = Main.GameUpdateCount;
		recent.Enqueue((lastAt, info.Damage));
		last = Describe(info.DamageSource, info.Damage);
	}

	public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource) {
		if (Player.whoAmI != Main.myPlayer) return;
		uint now = Main.GameUpdateCount;
		int total = 0;
		while (recent.Count > 0 && now - recent.Peek().At > Seconds * 60) recent.Dequeue();
		foreach (var hit in recent) total += hit.Damage;
		// Falls, lava ticks and debuffs can kill without a blow of their own.
		Blow blow = last.Who != null && now - lastAt <= 1 ? last : new Blow(Text("World"), Text("NoHit"), 0, -1);
		if (WispboundClientConfig.Now.DeathRecap) DeathRecapPanel.Show(blow, total, DeathJokes.Pick(Player, damageSource));
		recent.Clear();
		last = default;
	}

	private static Blow Describe(PlayerDeathReason reason, int damage) {
		int npc = reason.SourceNPCIndex, shot = reason.SourceProjectileLocalIndex, type = reason.SourceProjectileType;
		if (npc >= 0 && npc < Main.maxNPCs)
			return new Blow(Main.npc[npc].FullName, Text("Contact"), damage, Main.npc[npc].GetBossHeadTextureIndex());
		if (type > 0) {
			string shooter = shot >= 0 && shot < Main.maxProjectiles
				? Main.projectile[shot].GetGlobalProjectile<DeathRecapProjectile>().Shooter : null;
			string name = Lang.GetProjectileName(type).Value;
			return new Blow(shooter ?? name, shooter == null ? "" : name, damage, -1);
		}
		int other = reason.SourcePlayerIndex;
		return new Blow(other >= 0 && other < Main.maxPlayers ? Main.player[other].name : Text("World"), "", damage, -1);
	}

	internal static string Text(string key, params object[] args) => Language.GetTextValue("Mods.Wispbound.Recap." + key, args);
}
