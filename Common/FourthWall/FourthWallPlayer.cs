using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Terraria.ModLoader.IO;
using Wispbound.Common.Secrets;

namespace Wispbound.Common.FourthWall;

// Die to the same boss again and again and it notices who is playing.
public class FourthWallPlayer : ModPlayer
{
	private const int Lines = 5;
	private Dictionary<string, int> deaths = new();

	public override void Initialize() => deaths = new();

	internal static string Key(NPC npc) => npc.ModNPC?.FullName ?? npc.type.ToString();

	internal void Beaten(NPC boss) => deaths.Remove(Key(boss));

	public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource) {
		if (Player.whoAmI != Main.myPlayer || Main.dedServ) return;
		NPC boss = Fighting();
		if (boss == null) return;
		int count = deaths.GetValueOrDefault(Key(boss)) + 1;
		deaths[Key(boss)] = count;
		if (WispboundClientConfig.Now.FourthWall && SecretRules.Speaks(count))
			Main.NewText(Language.GetTextValue("Mods.Wispbound.FourthWall.Says", boss.FullName,
				Language.GetTextValue($"Mods.Wispbound.FourthWall.Line{Main.rand.Next(Lines)}", Player.name, count)), new Color(255, 110, 110));
	}

	private static NPC Fighting() {
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.boss || npc.type == NPCID.EaterofWorldsHead) return npc;
		return null;
	}

	public override void SaveData(TagCompound tag) {
		tag["fourthBoss"] = new List<string>(deaths.Keys);
		tag["fourthCount"] = new List<int>(deaths.Values);
	}

	public override void LoadData(TagCompound tag) {
		var keys = tag.GetList<string>("fourthBoss");
		var counts = tag.GetList<int>("fourthCount");
		for (int i = 0; i < keys.Count && i < counts.Count; i++) deaths[keys[i]] = counts[i];
	}
}

public class FourthWallNPC : GlobalNPC
{
	// Runs on every client when the boss falls, unlike OnKill.
	public override void HitEffect(NPC npc, NPC.HitInfo hit) {
		if (!Main.dedServ && npc.life <= 0 && (npc.boss || npc.type == NPCID.EaterofWorldsHead))
			Main.LocalPlayer.GetModPlayer<FourthWallPlayer>().Beaten(npc);
	}
}
