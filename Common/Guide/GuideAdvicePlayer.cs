using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Guide;

public class GuideAdvicePlayer : ModPlayer
{
	// The goal the Guide last explained to this character; a different one raises the mark over his head.
	public string heardGoal = "";
	public int cursor;

	public bool HasNews => GuideAdvice.CurrentGoal() is { } goal && goal != heardGoal;

	public override void SaveData(TagCompound tag) {
		if (heardGoal != "") tag["guideHeard"] = heardGoal;
	}

	public override void LoadData(TagCompound tag) => heardGoal = tag.GetString("guideHeard");
}
