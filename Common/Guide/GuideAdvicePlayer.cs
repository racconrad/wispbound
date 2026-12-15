using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Guide;

public class GuideAdvicePlayer : ModPlayer
{
	// What the Guide last began to explain to this character; a different subject makes him call for attention.
	public string heard = "";
	public int cursor, tip;

	public bool HasNews => GuideAdvice.Subject(Player) is { } subject && subject != heard;

	public override void SaveData(TagCompound tag) {
		if (heard != "") tag["guideHeard"] = heard;
	}

	public override void LoadData(TagCompound tag) => heard = tag.GetString("guideHeard");
}
